using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CommTool.Controls;

namespace VisionClosed
{
    public partial class MainForm : Form
    {
        private const int UiIntervalMs = 100;

        private static readonly string[] ModeNames =
        {
            "散点图", "CPK", "距离趋势", "分量柱状", "I-MR 控制图", "分布热力"
        };

        //大图顶部的一行简介：图表名 + XY 轴含义 + 怎么看
        private static readonly string[] ModeBrief =
        {
            "散点图  |  X:Y 分量落点，圆内 OK / 圆外 NG，看分布是否居中",
            "CPK  |  X:偏移距离  Y:样本频数，柱高之和 = n，Cpk≥1.33 合格",
            "距离趋势  |  X:帧号  Y:偏移距离，看漂移、突变与超差",
            "分量柱状  |  X:帧号  Y:分量偏移，左 X 右 Y 两根柱看正负 bias",
            "I-MR 控制图  |  X:帧号  Y:上=偏移距离 下=移动极差，出界即过程不稳",
            "分布热力  |  X/Y:分量偏移网格，颜色越深落点越密"
        };

        private readonly OffsetFilter _filter = new OffsetFilter();
        private readonly OffsetData _data = new OffsetData();
        private readonly OffsetChart[] _previews = new OffsetChart[ModeNames.Length];

        private int _samples = 5;
        private double _tolerance = 10;
        private double _range = 100;
        private ChartMode _mode = ChartMode.Scatter;

        private static readonly char[] LineSeps = { '\r', '\n' };

        private int _lastUiTick;
        private Timer _demoTimer;
        private CommTool.MainForm _commForm;
        private Action<Point2Df> _feedOffsetCached;
        private Action<Point2Df[]> _feedBatchCached;
        private Action _statusRefreshCached;
        private Action _sourceRefreshCached;

        private bool _loading = true;
        private bool _demoOn = true;
        private int _rxFrames;
        private int _rxPackets;
        private volatile int _rxLastPoints;
        private int _sendFails;
        private int _okCount;
        private int _ngCount;
        private int _totalCount;
        private readonly CsvLogger _csvLogger = new CsvLogger();
        private readonly ParseFormat _parse = new ParseFormat();

        public MainForm()
        {
            InitializeComponent();
            InitCompMethodCombo();
            UpdateParamVisibility();
            BuildPreviews();
            WireSettings();
            InitParseUi();
            WireCommReceiver();
            WireCommStatus();
            WireButtons();

            toggleSwitch1.CheckedChanged += ToggleSwitch1_CheckedChanged;
            toggleSwitch1.Checked = true;

            LoadParams();
            ApplySettings();
            InitCsvLogger();
            SetDemo(toggleSwitch1.Checked);
            _loading = false;
        }

        private void WireButtons()
        {
            button1.Click += Button1_Click;
            button2.Click += Button2_Click;
            button3.Click += Button3_Click;
            checkBox1.CheckedChanged += ChkSendComp_CheckedChanged;
        }

        private void WireCommStatus()
        {
            CommTool.Services.CommRegistry.OnSenderChanged -= OnSenderChanged;
            CommTool.Services.CommRegistry.OnSenderChanged += OnSenderChanged;
            CommTool.Services.CommRegistry.OnStatusChanged -= RefreshCommStatus;
            CommTool.Services.CommRegistry.OnStatusChanged += RefreshCommStatus;
            UpdateCommStatusLabels();
        }

        private void OnSenderChanged(string name, bool registered) => RefreshCommStatus();

        private void RefreshCommStatus()
        {
            if (InvokeRequired)
            {
                if (IsDisposed || !IsHandleCreated) return;
                if (_statusRefreshCached == null) _statusRefreshCached = UpdateCommStatusLabels;
                BeginInvoke(_statusRefreshCached);
                return;
            }
            UpdateCommStatusLabels();
        }

        private static StatusNavList.CommStatus ToNavStatus(CommTool.Services.CommState s) => s switch
        {
            CommTool.Services.CommState.Running   => StatusNavList.CommStatus.Running,
            CommTool.Services.CommState.Connected => StatusNavList.CommStatus.Connected,
            CommTool.Services.CommState.Error     => StatusNavList.CommStatus.Error,
            _                                     => StatusNavList.CommStatus.Stopped
        };

        private void UpdateCommStatusLabels()
        {
            var states = CommTool.Services.CommRegistry.Statuses;
            var tcp = StatusNavList.CommStatus.Stopped;
            var modbus = StatusNavList.CommStatus.Stopped;
            for (int i = 0; i < states.Length; i++)
            {
                string name = states[i].Key;
                var s = ToNavStatus(states[i].Value);
                if (name.StartsWith("Tcp", StringComparison.Ordinal)) tcp = MergeStatus(tcp, s);
                else if (name.StartsWith("Modbus", StringComparison.Ordinal)) modbus = MergeStatus(modbus, s);
            }
            SetStatusColor(label1, tcp);
            SetStatusColor(label2, modbus);
        }

        private static StatusNavList.CommStatus MergeStatus(StatusNavList.CommStatus a, StatusNavList.CommStatus b)
        {
            if (a == StatusNavList.CommStatus.Error || b == StatusNavList.CommStatus.Error) return StatusNavList.CommStatus.Error;
            if (a == StatusNavList.CommStatus.Running || b == StatusNavList.CommStatus.Running) return StatusNavList.CommStatus.Running;
            if (a == StatusNavList.CommStatus.Connected || b == StatusNavList.CommStatus.Connected) return StatusNavList.CommStatus.Connected;
            return StatusNavList.CommStatus.Stopped;
        }

        private static void SetStatusColor(Label lbl, StatusNavList.CommStatus status)
        {
            Color c = StatusNavList.StatusColor(status);
            if (lbl.BackColor.ToArgb() != c.ToArgb()) lbl.BackColor = c;
            Color fg = (c.R * 299 + c.G * 587 + c.B * 114) / 1000 > 150
                ? Color.FromArgb(40, 40, 40) : Color.White;
            if (lbl.ForeColor.ToArgb() != fg.ToArgb()) lbl.ForeColor = fg;
        }

        private void ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
        {
            SetDemo(toggleSwitch1.Checked);
        }

        private void SetDemo(bool on)
        {
            _demoOn = on;
            _filter.Reset();

            if (on) StartDemo();
            else StopDemo();

            if (!on)
            {
                lblResult.Text = "等待";
                lblResult.BackColor = Color.Gainsboro;
            }
            UpdateSourceState();
        }

        private void InitCompMethodCombo()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("一阶滞后滤波");
            comboBox1.Items.Add("限幅平均滤波");
            comboBox1.Items.Add("中位值平均滤波");
            comboBox1.Items.Add("递推平均滤波");
            comboBox1.SelectedIndex = 0;
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
        }

        private void InitParseUi()
        {
            textBox1.Text = "";  // X前缀
            textBox2.Text = ",";  // 分隔符（默认逗号，匹配常见 X,Y 格式）
            textBox3.Text = "\\r\\n";  // 后缀

            textBox1.TextChanged += ParseFormat_Changed;
            textBox2.TextChanged += ParseFormat_Changed;
            textBox2.SelectedIndexChanged += ParseFormat_Changed;
            textBox3.TextChanged += ParseFormat_Changed;
            textBox3.SelectedIndexChanged += ParseFormat_Changed;
        }

        private void ParseFormat_Changed(object sender, EventArgs e) => ApplyParseFormat();

        private void ApplyParseFormat()
        {
            // UI 只有三个框：X前缀 / 分隔符 / 行尾结束符。
            // YPrefix 没有对应控件，保持空（不要再把别的框接到它上面）。
            _parse.XPrefix = textBox1.Text;
            _parse.Sep = ParseValue(textBox2.Text);
            _parse.YPrefix = "";
            _parse.Suffix = ParseValue(textBox3.Text);
        }

        private static string ParseValue(string text)
        {
            if (text == "（无）") return "";
            if (text == "（空格）") return " ";
            if (text == "（Tab）") return "\t";
            if (text == "\\r\\n") return "\r\n";
            if (text == "\\n") return "\n";
            if (text == "\\r") return "\r";
            if (text == "\\t") return "\t";
            return text;
        }

        private void InitCsvLogger()
        {
            try
            {
                string logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "log");
                if (!Directory.Exists(logDir))
                    Directory.CreateDirectory(logDir);

                string fileName = string.Format("offset_log_{0:yyyyMMdd}.csv", DateTime.Now);
                string filePath = Path.Combine(logDir, fileName);

                _csvLogger.Start(filePath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("CSV日志初始化失败: " + ex.Message);
            }
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            _filter.Method = (CompMethod)comboBox1.SelectedIndex;
            _filter.Reset();
            UpdateParamVisibility();
        }

        private static readonly string[] CompMethodDescriptions =
        {
            "一阶滞后滤波：对当前值与历史值加权平均，平滑系数越大越跟手",
            "限幅平均滤波：剔除超出限幅半径的异常点后求平均",
            "中位值平均滤波：取中位值与平均值加权，抗突变能力强",
            "递推平均滤波：滑动窗口内多点平均，平滑稳定"
        };

        private void UpdateParamVisibility()
        {
            int idx = comboBox1.SelectedIndex;
            if (idx < 0 || idx >= CompMethodDescriptions.Length) return;
            
            // 一阶滞后→平滑系数，限幅平均→限幅半径，其余两种无参数。
            // 两组参数共用同一行（互斥显示），无参数时显示提示，不留空行。
            bool showAlpha = idx == 0;
            bool showRadius = idx == 1;
            bool noParam = !showAlpha && !showRadius;

            tlpFilterParams.SetColumnSpan(lblSmoothAlpha, noParam ? 2 : 1);
            lblSmoothAlpha.Visible = showAlpha || noParam;
            lblSmoothAlpha.Text = noParam ? "该方法无需额外参数" : "平滑系数 (0.1-1.0)";
            txtSmoothAlpha.Visible = showAlpha;
            lblLimitRadius.Visible = showRadius;
            txtLimitRadius.Visible = showRadius;

            lblMethodDesc.Visible = true;
            lblMethodDesc.Text = CompMethodDescriptions[idx];
        }

        private void ChkSendComp_CheckedChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            if (checkBox1.Checked)
            {
                var senderInfo = CommTool.Services.CommRegistry.GetActiveSender();
                if (senderInfo == null)
                {
                    MessageBox.Show("请先在通讯设置中建立连接", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    checkBox1.Checked = false;
                    return;
                }
            }
        }

        private void WireCommReceiver()
        {
            CommTool.Services.CommRegistry.OnReceived -= OnCommData;
            CommTool.Services.CommRegistry.OnReceived += OnCommData;
        }

        private void OnCommData(byte[] data)
        {
            if (data == null || data.Length == 0) return;

            string text;
            try { text = System.Text.Encoding.UTF8.GetString(data); }
            catch { return; }

            // 显示通讯日志：不可打印字符转成可见转义，避免显示成小箭头/菱形
            string display = ToVisible(text);
            if (txtLog != null && IsHandleCreated)
                txtLog.LogMsg($"收到 {data.Length} 字节: {display}", System.Drawing.Color.LightGray, false);

            var points = new List<Point2Df>();
            string[] lines = text.Split(LineSeps, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++) ParseLine(lines[i], points);

            _rxPackets++;
            _rxLastPoints = points.Count;

            if (points.Count == 0)
            {
                if (txtLog != null && IsHandleCreated)
                    txtLog.LogMsg("解析失败: 0 个点，分隔符=[" + _parse.Sep + "] 原始=[" + display + "]",
                                  System.Drawing.Color.Red, false);
                return;
            }

            Point2Df[] batch = points.ToArray();
            if (InvokeRequired)
            {
                if (IsDisposed || !IsHandleCreated) return;
                if (_feedBatchCached == null) _feedBatchCached = FeedOffsetBatch;
                BeginInvoke(_feedBatchCached, batch);
                return;
            }
            FeedOffsetBatch(batch);
        }

        private static string Normalize(string line)
            => line.Replace('，', ',').Replace('；', ';').Replace('：', ':')
                   .Replace('＝', '=').Replace('（', '(').Replace('）', ')');

        /// <summary>把控制字符转成可见转义，日志里一眼能看出帧尾到底是什么</summary>
        private static string ToVisible(string s)
        {
            var sb = new System.Text.StringBuilder(s.Length + 8);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '\r') sb.Append("\\r");
                else if (c == '\n') sb.Append("\\n");
                else if (c == '\t') sb.Append("\\t");
                else if (c < 32 || c == 127) sb.Append("<0x").Append(((int)c).ToString("X2")).Append('>');
                else sb.Append(c);
            }
            return sb.ToString();
        }

        private static readonly System.Text.RegularExpressions.Regex NumRx =
            new System.Text.RegularExpressions.Regex(@"[-+]?\d*\.?\d+",
                System.Text.RegularExpressions.RegexOptions.Compiled);

        private void ParseLine(string line, List<Point2Df> points)
        {
            if (string.IsNullOrEmpty(line)) return;
            string s = Normalize(line);

            int before = points.Count;
            AddPoints(_parse.Tokens(s), points);            // 按界面配置切
            if (points.Count == before) AddPoints(_parse.AutoTokens(s), points);  // 配置切不动 → 自动识别
            if (points.Count == before) AddPoints(Numbers(s), points);            // 还不行 → 直接提数字
        }

        private static void AddPoints(string[] parts, List<Point2Df> points)
        {
            int n = parts == null ? 0 : parts.Length;
            if (n < 2) return;
            parts[n - 1] = parts[n - 1].TrimEnd('.', ',', ';');

            for (int i = 0; i + 1 < n; i += 2)
            {
                float x, y;
                if (!TryParseNum(parts[i], out x)) break;
                if (!TryParseNum(parts[i + 1], out y)) break;
                points.Add(new Point2Df(x, y));
            }
        }

        private static string[] Numbers(string s)
        {
            var mc = NumRx.Matches(s);
            var arr = new string[mc.Count];
            for (int i = 0; i < mc.Count; i++) arr[i] = mc[i].Value;
            return arr;
        }

        private static bool TryParseNum(string s, out float v)
        {
            return float.TryParse(s.Trim(), System.Globalization.NumberStyles.Float,
                                  System.Globalization.CultureInfo.InvariantCulture, out v)
                   && !float.IsNaN(v) && !float.IsInfinity(v);
        }

        private void BuildPreviews()
        {
            offsetChart.DataSource = _data;

            tlpPreviews.SuspendLayout();
            for (int i = 0; i < _previews.Length; i++)
            {
                OffsetChart c = new OffsetChart();
                c.Compact = true;
                c.Mode = (ChartMode)i;
                c.Caption = ModeNames[i];
                c.Tag = i;
                c.Cursor = Cursors.Hand;
                c.Margin = new Padding(3);
                c.Dock = DockStyle.Fill;
                c.DataSource = _data;
                c.Tolerance = _tolerance;
                c.DisplayRange = _range;
                c.Click += Preview_Click;
                _previews[i] = c;
                tlpPreviews.Controls.Add(c, 0, i);
            }
            tlpPreviews.ResumeLayout();

            SetChartMode(_mode);
        }

        private void Preview_Click(object sender, EventArgs e)
        {
            Control c = sender as Control;
            if (c == null) return;
            object tag = c.Tag;
            if (!(tag is int)) return;
            SetChartMode((ChartMode)(int)tag);
        }

        public void SetChartMode(ChartMode mode)
        {
            int i = (int)mode;
            if (i < 0 || i >= _previews.Length) return;

            _mode = mode;
            offsetChart.Mode = mode;
            offsetChart.HintText = ModeBrief[i];

            for (int k = 0; k < _previews.Length; k++)
            {
                if (_previews[k] != null) _previews[k].Picked = (k == i);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ActiveControl = null;
            CommTool.MainForm.EnsureAutoStarted();
        }

        private void WireSettings()
        {
            TextBox[] boxes = { textBox4, textBox5, textBox6, txtSmoothAlpha, txtLimitRadius };
            for (int i = 0; i < boxes.Length; i++)
            {
                boxes[i].Leave += SettingBox_Leave;
                boxes[i].KeyDown += SettingBox_KeyDown;
            }
        }

        private void SettingBox_Leave(object sender, EventArgs e)
        {
            ApplySettings();
        }

        private void SettingBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            ApplySettings();
        }

        private void ApplySettings()
        {
            double d;
            int n;

            if (TryNum(textBox4, out d)) SetTolerance(d);
            if (TryNum(textBox5, out d)) SetDisplayRange(d);
            if (int.TryParse(textBox6.Text.Trim(), out n)) SetSamples(n);
            if (TryNum(txtSmoothAlpha, out d)) SetSmoothAlpha(d);
            if (TryNum(txtLimitRadius, out d)) SetLimitRadius(d);
        }

        private void SetSmoothAlpha(double v)
        {
            if (v < 0.1) v = 0.1;
            if (v > 1.0) v = 1.0;
            _filter.SmoothAlpha = v;
        }

        private void SetLimitRadius(double v)
        {
            if (v < 1) v = 1;
            if (v > 10000) v = 10000;
            _filter.LimitRadius = v;
        }

        private void LoadParams()
        {
            var kv = ParamFile.Load();
            if (kv.Count == 0) return;

            FillBox(textBox4, kv, "判定半径");
            FillBox(textBox5, kv, "显示范围");
            FillBox(textBox6, kv, "采样数量");
            FillBox(txtSmoothAlpha, kv, "平滑系数");
            FillBox(txtLimitRadius, kv, "限幅半径");

            string mv;
            if (kv.TryGetValue("图表形式", out mv))
            {
                int mi;
                if (int.TryParse(mv, out mi) && mi >= 0 && mi < _previews.Length)
                    SetChartMode((ChartMode)mi);
            }
            if (kv.TryGetValue("补偿方法", out mv))
            {
                int mi;
                if (int.TryParse(mv, out mi) && mi >= 0 && mi < comboBox1.Items.Count)
                    comboBox1.SelectedIndex = mi;
            }
            if (kv.TryGetValue("发送补偿", out mv))
            {
                checkBox1.Checked = mv == "1";
            }
            if (kv.TryGetValue("演示模式", out mv))
            {
                toggleSwitch1.Checked = mv != "0";
            }
            
            if (kv.TryGetValue("OK计数", out mv))
            {
                int count;
                if (int.TryParse(mv, out count))
                {
                    _okCount = count;
                    lblOkCount.Text = "OK: " + _okCount;
                }
            }
            if (kv.TryGetValue("NG计数", out mv))
            {
                int count;
                if (int.TryParse(mv, out count))
                {
                    _ngCount = count;
                    lblNgCount.Text = "NG: " + _ngCount;
                }
            }
            if (kv.TryGetValue("总计数", out mv))
            {
                int count;
                if (int.TryParse(mv, out count))
                {
                    _totalCount = count;
                    lblTotalCount.Text = "总数: " + _totalCount;
                }
            }

            if (kv.TryGetValue("解析X前缀", out mv)) textBox1.Text = mv;
            if (kv.TryGetValue("解析分隔符", out mv))
            {
                // 旧配置"（无）"会把分隔符清空导致解析失败，回落到默认逗号
                textBox2.Text = (mv == "（无）" || mv.Length == 0) ? "," : mv;
            }
            if (kv.TryGetValue("解析后缀", out mv)) textBox3.Text = mv;
            ApplyParseFormat();
        }

        private static void FillBox(TextBox box, Dictionary<string, string> kv, string key)
        {
            string v;
            if (box != null && kv.TryGetValue(key, out v) && !string.IsNullOrEmpty(v)) box.Text = v;
        }

        private static void FillBox(ComboBox box, Dictionary<string, string> kv, string key)
        {
            string v;
            if (box != null && kv.TryGetValue(key, out v) && !string.IsNullOrEmpty(v)) box.Text = v;
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            ApplySettings();
            FillBoxesFromState();

            if (SaveParams())
            {
                MessageBox.Show("参数已保存", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("保存失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool SaveParams()
        {
            var kv = new Dictionary<string, string>();
            kv["判定半径"] = _tolerance.ToString("0.###");
            kv["显示范围"] = _range.ToString("0.###");
            kv["采样数量"] = _samples.ToString();
            kv["平滑系数"] = _filter.SmoothAlpha.ToString("0.##");
            kv["限幅半径"] = _filter.LimitRadius.ToString("0.###");
            kv["图表形式"] = ((int)_mode).ToString();
            kv["补偿方法"] = ((int)_filter.Method).ToString();
            kv["发送补偿"] = checkBox1.Checked ? "1" : "0";
            kv["演示模式"] = toggleSwitch1.Checked ? "1" : "0";
            kv["解析X前缀"] = _parse.XPrefix;
            kv["解析分隔符"] = ToText(_parse.Sep);
            kv["解析后缀"] = ToText(_parse.Suffix);
            kv["OK计数"] = _okCount.ToString();
            kv["NG计数"] = _ngCount.ToString();
            kv["总计数"] = _totalCount.ToString();
            return ParamFile.Save(kv);
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            _data.Clear();
            _filter.Reset();
            _rxFrames = 0;
            _sendFails = 0;

            lblX.Text = "X: -";
            lblY.Text = "Y: -";
            lblAvg.Text = "补偿: 采集中 0/" + _samples;

            lblResult.Text = "等待";
            lblResult.BackColor = Color.Gainsboro;
            lblResult.ForeColor = Color.White;

            UpdateSourceState();
        }

        private void btnResetStats_Click(object sender, EventArgs e)
        {
            _okCount = 0;
            _ngCount = 0;
            _totalCount = 0;

            lblOkCount.Text = "OK: 0";
            lblNgCount.Text = "NG: 0";
            lblTotalCount.Text = "总数: 0";
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (_commForm == null || _commForm.IsDisposed)
                _commForm = CommTool.MainForm.GetShared();

            if (_commForm.Visible)
            {
                if (_commForm.WindowState == FormWindowState.Minimized)
                    _commForm.WindowState = FormWindowState.Normal;
                _commForm.Activate();
            }
            else
            {
                _commForm.Show(this);
            }
        }

        private void FillBoxesFromState()
        {
            textBox4.Text = _tolerance.ToString("0.###");
            textBox5.Text = _range.ToString("0.###");
            textBox6.Text = _samples.ToString();
            txtSmoothAlpha.Text = _filter.SmoothAlpha.ToString("0.##");
            txtLimitRadius.Text = _filter.LimitRadius.ToString("0.###");
        }

        private static bool TryNum(TextBox box, out double v)
        {
            v = 0;
            if (box == null) return false;
            return double.TryParse(box.Text.Trim(), out v)
                   && !double.IsNaN(v) && !double.IsInfinity(v);
        }

        public void SetSamples(int n)
        {
            n = n < 2 ? 2 : n;
            if (n == _samples) return;
            _samples = n;
            _filter.Reset();
        }

        public void SetTolerance(double r)
        {
            double v = r <= 0 ? 10 : r;
            if (v == _tolerance) return;
            _tolerance = v;
            offsetChart.Tolerance = _tolerance;
            for (int i = 0; i < _previews.Length; i++)
                if (_previews[i] != null) _previews[i].Tolerance = _tolerance;
        }

        public void SetDisplayRange(double range)
        {
            if (range < 10) range = 10;
            if (range > 10000) range = 10000;
            if (range == _range) return;
            _range = range;
            offsetChart.DisplayRange = _range;
            for (int i = 0; i < _previews.Length; i++)
                if (_previews[i] != null) _previews[i].DisplayRange = _range;
        }

        public void FeedOffset(Point2Df offset)
        {
            if (InvokeRequired)
            {
                if (IsDisposed || !IsHandleCreated) return;
                if (_feedOffsetCached == null) _feedOffsetCached = FeedOffset;
                BeginInvoke(_feedOffsetCached, offset);
                return;
            }
            FeedOffsetCore(offset);
        }

        private void FeedOffsetBatch(Point2Df[] batch)
        {
            for (int i = 0; i < batch.Length; i++) FeedOffsetCore(batch[i]);
        }

        private void FeedOffsetCore(Point2Df offset)
        {
            _rxFrames++;

            Point2Df comp;
            bool windowReady = _filter.TryAdd(offset, _samples, out comp);

            _data.Add(offset.x, offset.y);
            if (windowReady) _data.AddAverage(comp.x, comp.y);

            _csvLogger.Log(offset.x, offset.y, windowReady, comp.x, comp.y);

            if (windowReady && checkBox1.Checked)
            {
                var sender = CommTool.Services.CommRegistry.ActiveSender;
                string payload = comp.x.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)
                               + "," + comp.y.ToString("F3", System.Globalization.CultureInfo.InvariantCulture);
                if (sender == null || !sender.SendString(payload)) _sendFails++;
            }

            bool ok = (offset.x * offset.x + offset.y * offset.y) <= _tolerance * _tolerance;

            if (!_demoOn)
            {
                _totalCount++;
                if (ok) _okCount++;
                else _ngCount++;
            }

            UpdateLabels(offset, comp, windowReady, ok);
        }

        private void UpdateLabels(Point2Df offset, Point2Df comp, bool hasComp, bool ok)
        {
            int now = Environment.TickCount;
            if (unchecked(now - _lastUiTick) < UiIntervalMs) return;
            _lastUiTick = now;

            lblX.Text = "X: " + offset.x.ToString("F3");
            lblY.Text = "Y: " + offset.y.ToString("F3");

            if (hasComp)
                lblAvg.Text = "补偿: (" + comp.x.ToString("F3") + ", " + comp.y.ToString("F3") + ")";
            else
                lblAvg.Text = "补偿: 采集中 " + _filter.Pending + "/" + _samples;

            lblResult.Text = ok ? "OK" : "NG";
            lblResult.BackColor = ok ? Color.FromArgb(99, 153, 34) : Color.FromArgb(226, 75, 74);
            lblResult.ForeColor = Color.White;

            lblOkCount.Text = "OK: " + _okCount;
            lblNgCount.Text = "NG: " + _ngCount;
            lblTotalCount.Text = "总数: " + _totalCount;

            UpdateSourceState();
        }

        private void RefreshSourceState()
        {
            if (InvokeRequired)
            {
                if (IsDisposed || !IsHandleCreated) return;
                if (_sourceRefreshCached == null) _sourceRefreshCached = UpdateSourceState;
                BeginInvoke(_sourceRefreshCached);
                return;
            }
            UpdateSourceState();
        }

        private void UpdateSourceState()
        {
            // 新 UI 没有专门的状态标签，状态放到标题栏，不占画布
            bool bad = _rxPackets > 0 && _rxLastPoints == 0;
            string state = bad
                ? "解析失败"
                : (_demoOn ? "演示中" : "通讯中") + "  已收 " + _rxPackets + " 包 / " + _rxFrames + " 帧";
            if (!bad && _sendFails > 0) state += "  发送失败 " + _sendFails;
            if (Text != "偏移显示  -  " + state) Text = "偏移显示  -  " + state;
        }

        private void StartDemo()
        {
            if (_demoTimer != null)
            {
                if (!_demoTimer.Enabled) _demoTimer.Start();
                return;
            }

            var rnd = new Random(12345);

            _demoTimer = new Timer();
            _demoTimer.Interval = 300;
            _demoTimer.Tick += delegate
            {
                double noiseX = (rnd.NextDouble() - 0.5) * _tolerance * 1.6;
                double noiseY = (rnd.NextDouble() - 0.5) * _tolerance * 1.6;

                if (rnd.Next(100) < 8)
                {
                    noiseX += (rnd.NextDouble() - 0.5) * _tolerance * 6;
                    noiseY += (rnd.NextDouble() - 0.5) * _tolerance * 6;
                }

                FeedOffset(new Point2Df((float)noiseX, (float)noiseY));
            };
            _demoTimer.Start();
        }

        private void StopDemo()
        {
            if (_demoTimer != null) _demoTimer.Stop();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SaveParams();

            CommTool.Services.CommRegistry.OnReceived -= OnCommData;
            CommTool.Services.CommRegistry.OnSenderChanged -= OnSenderChanged;
            CommTool.Services.CommRegistry.OnStatusChanged -= RefreshCommStatus;

            _csvLogger.Dispose();
            CommTool.MainForm.ShutdownShared();
            _commForm = null;

            if (_demoTimer != null)
            {
                _demoTimer.Stop();
                _demoTimer.Dispose();
                _demoTimer = null;
            }
            base.OnFormClosed(e);
        }

        /// <summary>把实际字符转成 ini 里可存的可见文本，避免写入真实换行破坏文件格式</summary>
        private static string ToText(string value)
        {
            if (string.IsNullOrEmpty(value)) return "（无）";
            if (value == " ") return "（空格）";
            if (value == "\t") return "\\t";
            if (value == "\r\n") return "\\r\\n";
            if (value == "\n") return "\\n";
            if (value == "\r") return "\\r";
            return value;
        }
    }
}
