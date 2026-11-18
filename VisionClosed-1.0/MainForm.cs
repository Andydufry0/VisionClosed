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

        // 六个预览小图由设计器静态定义（previewChart0..5），标题与模式只在设计器里维护一份。
        private const int PreviewCount = 6;

        //大图顶部的一行简介：图表名 + XY 轴含义 + 怎么看
        private static readonly string[] ModeBrief =
        {
            "散点图  |  X:Y 分量落点，圆内 OK / 圆外 NG，金圈=本批补偿值，看分布是否居中",
            "CPK  |  X:偏移距离  Y:样本频数，柱高之和 = n，单边 Cpu≥1.33 合格",
            "距离趋势  |  X:帧号  Y:偏移距离，看漂移、突变与超差",
            "分量柱状  |  X:帧号  Y:分量偏移，左 X 右 Y 两根柱看正负 bias",
            "I-MR 控制图  |  X:帧号  Y:上=分量值(I图) 下=移动极差(MR图)，X蓝Y橙，出界即不稳",
            "分布热力  |  X/Y:分量偏移网格，颜色越深落点越密"
        };

        private readonly OffsetFilter _filter = new OffsetFilter();
        private readonly OffsetData _data = new OffsetData();
        private readonly OffsetChart[] _previews = new OffsetChart[PreviewCount];

        private int _samples = 5;
        private double _tolerance = 10;
        private double _range = 100;
        private ChartMode _mode = ChartMode.Scatter;
        private int _paramShownIndex;   // 参数框当前显示的是哪个补偿方法的值

        private static readonly char[] LineSeps = { '\r', '\n' };

        private int _lastUiTick;
        private Timer _demoTimer;
        private CommTool.MainForm _commForm;
        private GuideForm _guideForm;
        private Action<Point2Df> _feedOffsetCached;
        private Action<Point2Df[]> _feedBatchCached;
        private Action _statusRefreshCached;
        private Action _sourceRefreshCached;

        private bool _loading = true;
        /// <summary>
        /// 格式开关（默认开）：开 = 只认界面三项配置，不符合就判失败并写日志；
        /// 关 = 按前缀/分隔符/后缀解析，配错时自动兜底。
        /// </summary>
        private bool StrictParse => chkStrictParse != null && chkStrictParse.Checked;
        private bool _paramsSavedOnClose;
        private bool _demoOn = true;
        private int _rxFrames;
        private int _rxPackets;
        private volatile int _rxLastPoints;
        private int _sendFails;
        private bool _robotHintShown;   // 机械手臂通道缺失提示只弹一次，避免每帧刷日志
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
            // 采样数量此时才灌进 _samples；不刷新的话状态栏一直是设计器里的死文本「0/5」，
            // 看起来像配置没生效。演示/通讯来数据后这行会被正常覆盖
            lblAvg.Text = "补偿: 采集中 0/" + _samples;
            InitCsvLogger();
            SetDemo(toggleSwitch1.Checked);
            _loading = false;
        }

        private void WireButtons()
        {
            button1.Click += Button1_Click;
            button3.Click += Button3_Click;
            btnGuide.Click += BtnGuide_Click;
            // btnResetStats 现在就是界面上唯一的「清除」按钮：清数据 + 清统计 + 清日志 + 清图表
            btnResetStats.Click += ClearAll_Click;
            checkBox1.CheckedChanged += ChkSendComp_CheckedChanged;
        }

        /// <summary>
        /// 「说明」按钮：弹出速查表窗口（六张图表 + 四种补偿算法两张表）。
        /// 非模态，可以一边看说明一边改参数；重复点击只激活已有窗口，不叠一堆。
        /// </summary>
        private void BtnGuide_Click(object sender, EventArgs e)
        {
            if (_guideForm == null || _guideForm.IsDisposed)
                _guideForm = new GuideForm();
            if (_guideForm.Visible)
            {
                _guideForm.Activate();
                return;
            }
            _guideForm.Show(this);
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
            // 选项已固化在设计器里，这里只设默认项并挂事件，不再重复维护一份清单。
            if (comboBox1.SelectedIndex < 0 && comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;

            // 方向默认「正向（发偏差）」，事件在 WireSettings 里才挂，这里设默认不会触发
            if (cboCompDir.SelectedIndex < 0 && cboCompDir.Items.Count > 0)
                cboCompDir.SelectedIndex = 0;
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
            // 三个框分别是 X前缀 / 分隔符 / 帧尾后缀，全部即时生效。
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
            StoreParamValue();          // 先把旧方法下编辑过的值存回去，避免切换时丢参数
            _filter.Method = (CompMethod)comboBox1.SelectedIndex;
            _filter.Reset();
            UpdateParamVisibility();    // 再按新方法刷新唯一的一组参数框
        }

        private void StoreParamValue()
        {
            double d;
            if (!TryNum(txtParamValue, out d)) return;
            if (_paramShownIndex == 0) SetSmoothAlpha(d);
            else if (_paramShownIndex == 1) SetLimitRadius(d);
        }

        private static readonly string[] CompMethodDescriptions =
        {
            "一阶滞后滤波：均值与上批输出加权，越大越跟手",
            "限幅平均：剔除越限点，跳变超限沿用前值再平均",
            "中位值平均：X/Y 各去一个最大最小值再平均",
            "递推平均：本批窗口全部点取平均，每批输出一次"
        };

        private void UpdateParamVisibility()
        {
            int idx = comboBox1.SelectedIndex;
            if (idx < 0 || idx >= CompMethodDescriptions.Length) idx = 0;
            _paramShownIndex = idx;

            bool showAlpha = idx == 0;
            bool showRadius = idx == 1;
            bool noParam = !showAlpha && !showRadius;

            // 只保留一组参数控件，按补偿方法换标签和值；设计器里看到的即启动后的样子。
            tlpFilterParams.SetColumnSpan(lblParamName, noParam ? 2 : 1);
            lblParamName.Text = showAlpha ? "平滑系数 (0.1-1.0)"
                             : showRadius ? "限幅半径"
                             : "该方法无需额外参数";
            txtParamValue.Visible = !noParam;
            txtParamValue.Text = showAlpha ? _filter.SmoothAlpha.ToString("0.##")
                              : showRadius ? _filter.LimitRadius.ToString("0.###") : "";

            // 公共参数行的悬停提示随方法一起换
            string paramTip = showAlpha
                ? "一阶滞后滤波：本批均值与上批输出按 α 加权，0.1 = 很平滑但反应慢，1 = 完全跟本批；首批无历史时直接取均值"
                : showRadius
                ? "限幅平均滤波：本批内相邻跳变超过限幅半径的点按野值剔除，不进补偿计算"
                : "这两种方法（中位值平均 / 递推平均）没有额外参数";
            toolTipParams.SetToolTip(lblParamName, paramTip);
            toolTipParams.SetToolTip(txtParamValue, paramTip);

            lblMethodDesc.Text = CompMethodDescriptions[idx];
        }

        /// <summary>
        /// 机械手臂下发通道：必须是「TCP客户端」页连出来的那条。
        /// 收发分工（现场口径）：
        ///   接收 = 本软件做 TCP 服务器，收本机视觉软件推来的偏移数据；
        ///   发送 = 本软件做 TCP 客户端，主动连机械手臂下发补偿值。
        /// CommRegistry 只记最后一个注册的发送器：若 TCP 服务器页后启动/重启，
        /// ActiveSender 会被顶成「TCP服务器」，按名字识别，宁可漏发也绝不把补偿值广播回视觉软件。
        /// </summary>
        private static CommTool.Services.CommSenderInfo RobotSender()
        {
            var s = CommTool.Services.CommRegistry.ActiveSender;
            return s != null && s.Name == "TCP客户端" ? s : null;
        }

        private void ChkSendComp_CheckedChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            if (checkBox1.Checked)
            {
                if (RobotSender() == null)
                {
                    MessageBox.Show("补偿值通过「TCP客户端」发给机械手臂：\r\n" +
                                    "请打开通讯设置，在 TCP客户端 页填好机械手臂 IP/端口并点连接。\r\n" +
                                    "（TCP服务器 页只用于接收视觉软件的偏移数据，不负责下发）",
                                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            // 收发分工：偏移数据由本机的视觉软件推给本软件的「TCP服务器」页（本软件监听）。
            // 机械手臂一般只收不发；万一它回传了，也会进这里按解析格式解析，
            // 解析不出坐标只会记一条解析失败日志，不会污染图表数据。
            if (data == null || data.Length == 0) return;

            string text;
            try { text = System.Text.Encoding.UTF8.GetString(data); }
            catch { return; }

            // 显示通讯日志：不可打印字符转成可见转义，避免显示成小箭头/菱形
            string display = ToVisible(text);
            if (txtLog != null && IsHandleCreated)
                txtLog.LogMsg($"收到 {data.Length} 字节: {display}", saveFile: false);

            var points = new List<Point2Df>();
            bool strict = StrictParse;
            int badFrames = 0;
            string tailError = "";

            // 后缀真正参与分帧：先按换行分行，再用界面配置的后缀把一行拆成若干帧。
            // 严格模式下，行结束符类后缀还要求整段数据以它收尾（否则视为残帧）。
            if (strict && _parse.SuffixIsLineBreak &&
                !text.EndsWith(_parse.Suffix, StringComparison.Ordinal))
            {
                tailError = "帧尾不是 [" + ToText(_parse.Suffix) + "]";
            }
            else
            {
                string[] lines = text.Split(LineSeps, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < lines.Length; i++)
                {
                    string[] frames = _parse.SplitFrames(lines[i], strict);
                    for (int j = 0; j < frames.Length; j++)
                    {
                        int before = points.Count;
                        ParseLine(frames[j], points, strict);
                        if (points.Count == before) badFrames++;
                    }
                }
            }

            _rxPackets++;
            _rxLastPoints = points.Count;

            string cfg = "X前缀=[" + _parse.XPrefix + "] 分隔符=[" + ToText(_parse.Sep) +
                         "] 后缀=[" + ToText(_parse.Suffix) + "]";

            if (points.Count == 0)
            {
                if (txtLog != null && IsHandleCreated)
                {
                    string reason = tailError.Length > 0
                        ? "严格模式解析失败：" + tailError
                        : strict ? "严格模式解析失败：" + cfg
                                 : "解析失败: 0 个点，" + cfg;
                    txtLog.LogMsg(reason + " 原始=[" + display + "]", System.Drawing.Color.Red, false);
                }
                return;
            }

            if (strict && badFrames > 0 && txtLog != null && IsHandleCreated)
                txtLog.LogMsg("严格模式：忽略 " + badFrames + " 帧不符合 " + cfg + " 的数据",
                              System.Drawing.Color.Red, false);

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

        private void ParseLine(string frame, List<Point2Df> points, bool strict)
        {
            if (string.IsNullOrEmpty(frame)) return;
            string s = Normalize(frame);   // frame 已由 SplitFrames 剥掉后缀

            // 严格模式：X前缀必须匹配开头、分隔符必须切得动，切不出点就判失败，
            // 不再用自动分隔符或正则提数字兜底 —— 格式配错能立刻暴露出来。
            if (strict)
            {
                AddPoints(_parse.Tokens(s, true), points);
                return;
            }

            // 自动识别模式（默认）：先按界面三项配置解析，切不动才逐级兜底
            int before = points.Count;
            AddPoints(_parse.Tokens(s, false), points);            // 前缀 / 分隔符
            if (points.Count == before) AddPoints(_parse.AutoTokens(s), points);  // 自动分隔符
            if (points.Count == before) AddPoints(Numbers(s), points);            // 直接提数字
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
            // 预览小图在设计器里已摆好，这里只接数据和事件，设计视图与运行视图保持一致。
            offsetChart.DataSource = _data;

            OffsetChart[] charts =
            {
                previewChart0, previewChart1, previewChart2,
                previewChart3, previewChart4, previewChart5
            };
            for (int i = 0; i < charts.Length; i++)
            {
                OffsetChart c = charts[i];
                c.DataSource = _data;
                c.Tolerance = _tolerance;
                c.DisplayRange = _range;
                c.Tag = i;
                c.Click += Preview_Click;
                _previews[i] = c;
            }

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
            TextBox[] boxes = { textBox4, textBox5, textBox6, txtParamValue, txtDeadband, txtGain, txtGainY, txtMaxStep, txtOffsetX, txtOffsetY };
            for (int i = 0; i < boxes.Length; i++)
            {
                boxes[i].Leave += SettingBox_Leave;
                boxes[i].KeyDown += SettingBox_KeyDown;
            }
            cboCompDir.SelectedIndexChanged += CompOutput_Changed;
        }

        /// <summary>方向是开关类，改完立即生效，不用等失焦</summary>
        private void CompOutput_Changed(object sender, EventArgs e)
        {
            if (_loading) return;
            ApplyOutputOptions();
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
            if (TryNum(txtDeadband, out d)) SetDeadband(d);
            if (TryNum(txtGain, out d)) SetGainX(d);
            if (TryNum(txtGainY, out d)) SetGainY(d);
            if (TryNum(txtMaxStep, out d)) SetMaxStep(d);
            if (TryNum(txtOffsetX, out d)) SetOffsetX(d);
            if (TryNum(txtOffsetY, out d)) SetOffsetY(d);
            StoreParamValue();
            ApplyOutputOptions();
        }

        /// <summary>死区：偏差小于它就不修正（0 = 关）</summary>
        private void SetDeadband(double v)
        {
            if (v < 0) v = 0;
            if (v > 10000) v = 10000;
            _filter.Deadband = v;
        }

        /// <summary>补偿系数X：<1 阻尼，1 = 原样输出；上限锁 1，避免现场调大后自激</summary>
        private void SetGainX(double v)
        {
            if (v < 0.2) v = 0.2;
            if (v > 1.0) v = 1.0;
            _filter.GainX = v;
        }

        /// <summary>补偿系数Y：同 X，两轴各自独立</summary>
        private void SetGainY(double v)
        {
            if (v < 0.2) v = 0.2;
            if (v > 1.0) v = 1.0;
            _filter.GainY = v;
        }

        /// <summary>单步上限：一次补偿的向量幅度上限（0 = 不限）</summary>
        private void SetMaxStep(double v)
        {
            if (v < 0) v = 0;
            if (v > 10000) v = 10000;
            _filter.MaxStep = v;
        }

        /// <summary>附加偏置：限幅后直接加上的固定修正，正负均可（0 = 无）</summary>
        private void SetOffsetX(double v)
        {
            if (v < -10000) v = -10000;
            if (v > 10000) v = 10000;
            _filter.OffsetX = v;
        }

        private void SetOffsetY(double v)
        {
            if (v < -10000) v = -10000;
            if (v > 10000) v = 10000;
            _filter.OffsetY = v;
        }

        /// <summary>输出方向：开关类，直接同步到滤波器</summary>
        private void ApplyOutputOptions()
        {
            if (cboCompDir != null) _filter.Invert = cboCompDir.SelectedIndex == 1;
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
            FillBox(txtDeadband, kv, "补偿死区");
            // 新键「补偿系数X/Y」优先；老配置只有单个「补偿增益」，X 读它、Y 跟随 X，无缝迁移
            if (!FillBox(txtGain, kv, "补偿系数X")) FillBox(txtGain, kv, "补偿增益");
            if (!FillBox(txtGainY, kv, "补偿系数Y")) txtGainY.Text = txtGain.Text;
            FillBox(txtMaxStep, kv, "单步上限");
            FillBox(txtOffsetX, kv, "补偿偏置X");
            FillBox(txtOffsetY, kv, "补偿偏置Y");

            // 两个参数仍按原配置键分别保存，只是共用界面上的一组控件。
            string pv;
            double v;
            if (kv.TryGetValue("平滑系数", out pv) && TryParseInv(pv, out v)) SetSmoothAlpha(v);
            if (kv.TryGetValue("限幅半径", out pv) && TryParseInv(pv, out v)) SetLimitRadius(v);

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
            if (kv.TryGetValue("补偿方向", out mv)) cboCompDir.SelectedIndex = mv == "1" ? 1 : 0;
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
            // 「（无）」是合法选择（= 不指定分隔符，交给自动识别），原样恢复，不再强制改回逗号
            if (kv.TryGetValue("解析分隔符", out mv)) textBox2.Text = mv;
            if (kv.TryGetValue("解析后缀", out mv)) textBox3.Text = mv;
            // 没配过这个键就保持设计器默认（开启）
            if (kv.TryGetValue("严格模式", out mv)) chkStrictParse.Checked = mv == "1";
            ApplyParseFormat();
            UpdateParamVisibility();
        }

        private static bool FillBox(TextBox box, Dictionary<string, string> kv, string key)
        {
            string v;
            if (box != null && kv.TryGetValue(key, out v) && !string.IsNullOrEmpty(v))
            {
                box.Text = v;
                return true;
            }
            return false;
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
            kv["补偿死区"] = _filter.Deadband.ToString("0.###");
            kv["补偿系数X"] = _filter.GainX.ToString("0.###");
            kv["补偿系数Y"] = _filter.GainY.ToString("0.###");
            kv["单步上限"] = _filter.MaxStep.ToString("0.###");
            kv["补偿偏置X"] = _filter.OffsetX.ToString("0.###");
            kv["补偿偏置Y"] = _filter.OffsetY.ToString("0.###");
            kv["补偿方向"] = _filter.Invert ? "1" : "0";
            kv["图表形式"] = ((int)_mode).ToString();
            kv["补偿方法"] = ((int)_filter.Method).ToString();
            kv["发送补偿"] = checkBox1.Checked ? "1" : "0";
            kv["演示模式"] = toggleSwitch1.Checked ? "1" : "0";
            kv["解析X前缀"] = _parse.XPrefix;
            kv["解析分隔符"] = ToText(_parse.Sep);
            kv["解析后缀"] = ToText(_parse.Suffix);
            kv["严格模式"] = StrictParse ? "1" : "0";
            kv["OK计数"] = _okCount.ToString();
            kv["NG计数"] = _ngCount.ToString();
            kv["总计数"] = _totalCount.ToString();
            return ParamFile.Save(kv);
        }

        /// <summary>
        /// 关闭时自动保存本程序的全部参数。先把界面上还没失焦 / 没按回车的编辑
        /// 写回内部状态再落盘，否则直接关窗口会存成旧值；只执行一次。
        /// </summary>
        private void SaveParamsOnClose()
        {
            if (_paramsSavedOnClose) return;
            _paramsSavedOnClose = true;

            try { ApplySettings(); } catch { }       // 判定半径 / 显示范围 / 采样数量 / 补偿方法参数
            try { ApplyParseFormat(); } catch { }    // 解析前缀、分隔符、后缀
            try { SaveParams(); } catch { }
        }

        /// <summary>
        /// 界面上唯一的「清除」按钮（btnResetStats）。
        /// 合并了原「清除」按钮的清数据/滤波 与 原「置零」按钮的清统计，
        /// 并一并清掉日志与图表重绘，点一次界面回到初始状态。
        /// 只清内存与界面显示，不动 config.ini、Log.log、CSV 等已落盘的文件。
        /// </summary>
        private void ClearAll_Click(object sender, EventArgs e)
        {
            // 采样数据、滤波器与通讯计数
            _data.Clear();
            _filter.Reset();
            _rxFrames = 0;
            _rxPackets = 0;
            _rxLastPoints = 0;
            _sendFails = 0;

            // OK / NG / 总数
            _okCount = 0;
            _ngCount = 0;
            _totalCount = 0;

            // 顶部信息栏复位
            lblX.Text = "X: -";
            lblY.Text = "Y: -";
            lblAvg.Text = "补偿: 采集中 0/" + _samples;
            lblResult.Text = "等待";
            lblResult.BackColor = Color.Gainsboro;
            lblResult.ForeColor = Color.White;
            lblOkCount.Text = "OK: 0";
            lblNgCount.Text = "NG: 0";
            lblTotalCount.Text = "总数: 0";

            // 日志区
            if (txtLog != null) txtLog.ClearLog();

            // 图表重绘，避免还留着上一批点
            offsetChart.Invalidate();
            for (int i = 0; i < _previews.Length; i++)
                if (_previews[i] != null) _previews[i].Invalidate();

            UpdateSourceState();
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
            txtDeadband.Text = _filter.Deadband.ToString("0.###");
            txtGain.Text = _filter.GainX.ToString("0.###");
            txtGainY.Text = _filter.GainY.ToString("0.###");
            txtOffsetX.Text = _filter.OffsetX.ToString("0.###");
            txtOffsetY.Text = _filter.OffsetY.ToString("0.###");
            txtMaxStep.Text = _filter.MaxStep.ToString("0.###");
            cboCompDir.SelectedIndex = _filter.Invert ? 1 : 0;
            UpdateParamVisibility();   // 按当前补偿方法回显对应的参数值
        }

        private static bool TryNum(TextBox box, out double v)
        {
            v = 0;
            if (box == null) return false;
            return TryParseInv(box.Text, out v);
        }

        /// <summary>
        /// 数值统一按 InvariantCulture（小数点 = '.'）解析，与通讯解析、配置读写一致，
        /// 不受操作系统区域设置（例如欧洲的逗号小数点）影响。
        /// </summary>
        private static bool TryParseInv(string s, out double v)
        {
            return double.TryParse(s.Trim(), System.Globalization.NumberStyles.Float,
                                   System.Globalization.CultureInfo.InvariantCulture, out v)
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
            if (range < 0.1) range = 0.1;   //下限 0.1：支持 0.x 量级的实际偏移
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

            // 本批全部点被剔除时 LastSuppressed=true：保持上一补偿值，不发新的，
            // 免得把一个越差样本算出来的值真的下发给机床
            bool sent = false;
            if (windowReady && checkBox1.Checked && !_filter.LastSuppressed)
            {
                // 只经「TCP客户端」通道下发给机械手臂；通道不在时计失败并提示一次
                var sender = RobotSender();
                if (sender == null)
                {
                    _sendFails++;
                    if (!_robotHintShown)
                    {
                        _robotHintShown = true;
                        if (txtLog != null && IsHandleCreated)
                            txtLog.LogMsg("补偿未下发：机械手臂通道（TCP客户端）未连接，请打开通讯设置连接 TCP客户端",
                                          System.Drawing.Color.Red, false);
                    }
                }
                else
                {
                    _robotHintShown = false;
                    string payload = comp.x.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)
                                   + "," + comp.y.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)
                                   + ",0;";
                    if (!sender.SendString(payload)) _sendFails++;
                    else sent = true;
                }
            }

            bool ok = (offset.x * offset.x + offset.y * offset.y) <= _tolerance * _tolerance;

            // 补偿值先算出来一起落盘：哪一帧判 NG、补了多少、到底发没发，事后能对上账
            _csvLogger.Log(new CsvRow
            {
                RawX = offset.x,
                RawY = offset.y,
                Radius = Math.Sqrt((double)offset.x * offset.x + (double)offset.y * offset.y),
                Ok = ok,
                Tol = _tolerance,
                HasComp = windowReady,
                CompX = windowReady ? comp.x : 0f,
                CompY = windowReady ? comp.y : 0f,
                Sent = sent,
                Samples = _samples,
                MethodIndex = comboBox1.SelectedIndex,
                MethodName = comboBox1.SelectedIndex >= 0 && comboBox1.SelectedIndex < comboBox1.Items.Count
                           ? comboBox1.Items[comboBox1.SelectedIndex].ToString() : "",
                Remark = _filter.LastSuppressed ? "全越限保持" : (_filter.LastInDeadband ? "死区" : "")
            });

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
            {
                if (_filter.LastSuppressed)
                    lblAvg.Text = "补偿: 本批全部越限，保持 (" + comp.x.ToString("F3") + ", " + comp.y.ToString("F3") + ")";
                else if (_filter.LastInDeadband)
                    lblAvg.Text = "补偿: 死区内不修正";
                else
                    lblAvg.Text = "补偿: (" + comp.x.ToString("F3") + ", " + comp.y.ToString("F3") + ")";
            }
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
            if (!bad) state += RobotSender() != null ? "  下发:TCP客户端" : "  下发:未连接";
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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 点 X / Alt+F4 / Application.Exit 都会走到这里，先把本程序参数落盘
            SaveParamsOnClose();
            base.OnFormClosing(e);

            // 若关闭被取消，撤销标记，之后真正关闭时再存一次（期间可能又改过参数）
            if (e.Cancel) _paramsSavedOnClose = false;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SaveParamsOnClose();   // 兜底：直接 Dispose 等没经过 Closing 的关闭路径

            // 通讯部分由 CommTool 自己持久化到 %AppData%\CommTool\settings.json。
            // 它的 SaveAllSettings() 是私有的，唯一公开入口是 ShutdownShared()→ForceClose()，
            // 内部会遍历所有已打开的通讯页逐个 SaveSettings 再写盘。
            // 放在其它清理之前并单独包异常，避免被日志释放等步骤打断而漏存。
            try { CommTool.MainForm.ShutdownShared(); } catch { }
            _commForm = null;

            if (_guideForm != null && !_guideForm.IsDisposed) _guideForm.Close();

            try
            {
                CommTool.Services.CommRegistry.OnReceived -= OnCommData;
                CommTool.Services.CommRegistry.OnSenderChanged -= OnSenderChanged;
                CommTool.Services.CommRegistry.OnStatusChanged -= RefreshCommStatus;
                _csvLogger.Dispose();

                if (_demoTimer != null)
                {
                    _demoTimer.Stop();
                    _demoTimer.Dispose();
                    _demoTimer = null;
                }
            }
            catch { }
            finally { base.OnFormClosed(e); }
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
