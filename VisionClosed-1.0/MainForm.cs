using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using CommTool.Controls;

namespace VisionClosed
{
    public partial class MainForm : Form
    {
        private const int UiIntervalMs = 100;
        private const int PointCount = 2;

        private static readonly string[] CompMethodDescriptions =
        {
            "一阶滞后滤波：均值与上批输出加权，越大越跟手",
            "限幅平均：剔除越限点，跳变超限沿用前值再平均",
            "中位值平均：X/Y 各去一个最大最小值再平均",
            "递推平均：本批窗口全部点取平均，每批输出一次"
        };

        private static readonly char[] LineSeps = { '\r', '\n' };

        /// <summary>两个点位各自的工作区：数据、滤波、图表、出口参数全在这一块里</summary>
        private readonly PointPanel[] _pts = new PointPanel[PointCount];

        // ── 整机公共参数（两个点位吃同一份） ──
        private int _samples = 20;
        private double _tolerance = 10;
        private double _range = 100;
        private double _smoothAlpha = 0.3;
        private double _limitRadius = 50;
        private CompMethod _method = CompMethod.ExpSmoothing;
        private ChartMode _mode = ChartMode.Scatter;
        private int _paramShownIndex;
        private readonly ParseFormat _parse = new ParseFormat();

        private int _lastUiTick;
        private Timer _demoTimer;
        private CommTool.MainForm _commForm;
        private GuideForm _guideForm;
        private bool _loading = true;

        private bool _paramsSavedOnClose;
        private bool _demoOn = true;
        private int _rxFrames;
        private int _rxPackets;
        private int _rxLastFrames;
        private int _rxNoProduct;
        private int _sendFails;
        private bool _robotHintShown;
        private int _okCount;
        private int _ngCount;
        private int _totalCount;
        private int _lastNoProductLog;

        private readonly CsvLogger _csvLogger = new CsvLogger();

        /// <summary>
        /// 格式开关（默认开）：开 = 只认界面三项配置，不符合就判失败并写日志；
        /// 关 = 按前缀/分隔符/后缀解析，配错时自动兜底。
        /// </summary>
        private bool StrictParse { get { return chkStrictParse != null && chkStrictParse.Checked; } }

        public MainForm()
        {
            InitializeComponent();

            BuildPointPanels();
            InitCompMethodCombo();
            InitParseUi();
            WireSettings();
            WireCommReceiver();
            WireCommStatus();
            WireButtons();

            toggleSwitch1.CheckedChanged += ToggleSwitch1_CheckedChanged;

            LoadParams();
            ApplySettings();
            UpdateParamVisibility();
            lblOkCount.Text = "OK: 0";
            lblNgCount.Text = "NG: 0";
            lblTotalCount.Text = "总数: 0";

            InitCsvLogger();
            SetDemo(toggleSwitch1.Checked);
            _loading = false;
        }

        // ─────────────────────────── 建两个点位面板 ───────────────────────────

        private void BuildPointPanels()
        {
            _pts[0] = new PointPanel("点位 1（X1 / Y1）", "P1_",
                                    Color.FromArgb(24, 95, 165), Color.FromArgb(230, 241, 251));
            _pts[1] = new PointPanel("点位 2（X2 / Y2）", "P2_",
                                    Color.FromArgb(133, 79, 11), Color.FromArgb(250, 238, 218));

            for (int i = 0; i < PointCount; i++)
            {
                _pts[i].Dock = DockStyle.Fill;
                _pts[i].Margin = new Padding(i == 0 ? 0 : 4, 0, i == 0 ? 4 : 0, 0);
                _pts[i].ParamsChanged += PointPanel_ParamsChanged;
                tlpDual.Controls.Add(_pts[i], i, 0);
            }
        }

        /// <summary>任意一路的「发送补偿值」被勾上时，先确认 TCP 客户端通道在</summary>
        private void PointPanel_ParamsChanged(object sender, EventArgs e)
        {
            if (_loading) return;

            PointPanel p = sender as PointPanel;
            if (p == null) return;

            if (p.SendEnabled && RobotSender() == null)
            {
                MessageBox.Show("补偿值通过「TCP客户端」发给机械手臂：\r\n" +
                                "请打开通讯设置，在 TCP客户端 页填好机械手臂 IP/端口并点连接。\r\n" +
                                "（TCP服务器 页只用于接收视觉软件的偏移数据，不负责下发）",
                                "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                p.SetSendCheckedSilently(false);
            }
        }

        // ─────────────────────────── 公共参数界面 ───────────────────────────

        private void WireSettings()
        {
            TextBox[] boxes = { textBox4, textBox5, textBox6, txtParamValue };
            for (int i = 0; i < boxes.Length; i++)
            {
                boxes[i].Leave += SettingBox_Leave;
                boxes[i].KeyDown += SettingBox_KeyDown;
            }
        }

        private void SettingBox_Leave(object sender, EventArgs e) { ApplySettings(); }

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
            StoreParamValue();
            ApplySharedToPoints();
        }

        private void SetTolerance(double r)
        {
            double v = r <= 0 ? 10 : r;
            if (v == _tolerance) return;
            _tolerance = v;
            for (int i = 0; i < PointCount; i++) _pts[i].SetTolerance(v);
        }

        private void SetDisplayRange(double range)
        {
            if (range < 0.1) range = 0.1;
            if (range > 10000) range = 10000;
            if (range == _range) return;
            _range = range;
            for (int i = 0; i < PointCount; i++) _pts[i].SetDisplayRange(range);
        }

        public void SetSamples(int n)
        {
            n = n < 2 ? 2 : n;
            if (n == _samples) return;
            _samples = n;
            for (int i = 0; i < PointCount; i++) _pts[i].Filter.Reset();
        }

        /// <summary>补偿方法 / α / 限幅半径是整机共用的一份，同步写进两路</summary>
        private void ApplySharedToPoints()
        {
            for (int i = 0; i < PointCount; i++)
                _pts[i].ApplyShared(_method, _smoothAlpha, _limitRadius);
        }

        private void InitCompMethodCombo()
        {
            if (comboBox1.Items.Count == 0)
            {
                comboBox1.Items.AddRange(new object[]
                {
                    "一阶滞后滤波", "限幅平均", "中位值平均", "递推平均"
                });
            }
            if (comboBox1.SelectedIndex < 0) comboBox1.SelectedIndex = 0;
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            StoreParamValue();
            _method = (CompMethod)comboBox1.SelectedIndex;
            for (int i = 0; i < PointCount; i++) _pts[i].Filter.Reset();
            ApplySharedToPoints();
            UpdateParamVisibility();
        }

        private void StoreParamValue()
        {
            double d;
            if (!TryNum(txtParamValue, out d)) return;
            if (_paramShownIndex == 0)
            {
                if (d < 0.1) d = 0.1;
                if (d > 1.0) d = 1.0;
                _smoothAlpha = d;
            }
            else if (_paramShownIndex == 1)
            {
                if (d < 1) d = 1;
                if (d > 10000) d = 10000;
                _limitRadius = d;
            }
        }

        private void UpdateParamVisibility()
        {
            int idx = comboBox1.SelectedIndex;
            if (idx < 0 || idx >= CompMethodDescriptions.Length) idx = 0;
            _paramShownIndex = idx;

            bool showAlpha = idx == 0;
            bool showRadius = idx == 1;
            bool noParam = !showAlpha && !showRadius;

            lblParamName.Text = showAlpha ? "平滑系数 (0.1-1.0)"
                             : showRadius ? "限幅半径"
                             : "该方法无需额外参数";
            txtParamValue.Visible = !noParam;
            txtParamValue.Text = showAlpha ? _smoothAlpha.ToString("0.##")
                              : showRadius ? _limitRadius.ToString("0.###") : "";

            string paramTip = showAlpha
                ? "一阶滞后滤波：本批均值与上批输出按 α 加权，0.1 = 很平滑但反应慢，1 = 完全跟本批；首批无历史时直接取均值"
                : showRadius
                ? "限幅平均滤波：本批内相邻跳变超过限幅半径的点按野值剔除，不进补偿计算"
                : "这两种方法（中位值平均 / 递推平均）没有额外参数";
            toolTipParams.SetToolTip(lblParamName, paramTip);
            toolTipParams.SetToolTip(txtParamValue, paramTip);

            lblMethodDesc.Text = CompMethodDescriptions[idx];
        }

        // ─────────────────────────── 解析格式 ───────────────────────────

        private void InitParseUi()
        {
            if (textBox2.Items.Count == 0)
            {
                textBox2.Items.AddRange(new object[] { ",", ";", "（空格）", "（Tab）", "（无）" });
                textBox3.Items.AddRange(new object[] { "\\r\\n", "\\n", "\\r", "（无）" });
            }
            textBox1.Text = "";
            textBox2.Text = ",";
            textBox3.Text = "\\r\\n";

            textBox1.TextChanged += ParseFormat_Changed;
            textBox2.TextChanged += ParseFormat_Changed;
            textBox2.SelectedIndexChanged += ParseFormat_Changed;
            textBox3.TextChanged += ParseFormat_Changed;
            textBox3.SelectedIndexChanged += ParseFormat_Changed;
            chkStrictParse.CheckedChanged += ParseFormat_Changed;
        }

        private void ParseFormat_Changed(object sender, EventArgs e) { ApplyParseFormat(); }

        private void ApplyParseFormat()
        {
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

        // ─────────────────────────── 通讯 ───────────────────────────

        private void WireCommReceiver()
        {
            CommTool.Services.CommRegistry.OnReceived -= OnCommData;
            CommTool.Services.CommRegistry.OnReceived += OnCommData;
        }

        private void OnCommData(byte[] data)
        {
            // 收发分工：偏移数据由本机的视觉软件推给本软件的「TCP服务器」页（本软件监听）。
            if (data == null || data.Length == 0) return;

            string text;
            try { text = System.Text.Encoding.UTF8.GetString(data); }
            catch { return; }

            string display = ToVisible(text);
            if (txtLog != null && IsHandleCreated)
                txtLog.LogMsg("收到 " + data.Length + " 字节: " + display, saveFile: false);

            var frames = new List<VisionFrame>();
            bool strict = StrictParse;
            int badFrames = 0;
            string tailError = "";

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
                    string[] parts = _parse.SplitFrames(lines[i], strict);
                    for (int j = 0; j < parts.Length; j++)
                    {
                        int before = frames.Count;
                        ParseFrame(parts[j], strict, frames);
                        if (frames.Count == before) badFrames++;
                    }
                }
            }

            _rxPackets++;
            _rxLastFrames = frames.Count;

            string cfg = "X前缀=[" + _parse.XPrefix + "] 分隔符=[" + ToText(_parse.Sep) +
                         "] 后缀=[" + ToText(_parse.Suffix) + "]";

            if (frames.Count == 0)
            {
                if (txtLog != null && IsHandleCreated)
                {
                    string reason = tailError.Length > 0
                        ? "严格模式解析失败：" + tailError
                        : strict ? "严格模式解析失败：" + cfg
                                 : "解析失败: 0 帧，" + cfg;
                    txtLog.LogMsg(reason + " 原始=[" + display + "]", Color.Red, false);
                }
                return;
            }

            if (strict && badFrames > 0 && txtLog != null && IsHandleCreated)
                txtLog.LogMsg("严格模式：忽略 " + badFrames + " 帧不符合 " + cfg + " 的数据", Color.Red, false);

            FeedFrameBatch(frames.ToArray());
        }

        private static string Normalize(string line)
            => line.Replace('，', ',').Replace('；', ';').Replace('：', ':')
                   .Replace('＝', '=').Replace('（', '(').Replace('）', ')');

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

        private static string ToText(string s)
        {
            if (s == null) return "";
            return s.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t")
                    .Replace(" ", "（空格）");
        }

        private static readonly System.Text.RegularExpressions.Regex NumRx =
            new System.Text.RegularExpressions.Regex(@"[-+]?\d*\.?\d+",
                System.Text.RegularExpressions.RegexOptions.Compiled);

        /// <summary>
        /// 一帧按 X1,Y1,A1,X2,Y2,A2,标志 拆开。
        /// 数字少于 7 个时按位置降级兼容：6 个 = 缺标志；5 个 = 少一个角度；4 个 = 两组 XY；2~3 个 = 只有点位 1。
        /// </summary>
        private void ParseFrame(string frame, bool strict, List<VisionFrame> list)
        {
            if (string.IsNullOrEmpty(frame)) return;
            string s = Normalize(frame);

            string[] parts;
            if (strict)
                parts = _parse.Tokens(s, true);
            else
            {
                parts = _parse.Tokens(s, false);
                if (parts == null || parts.Length < 2) parts = _parse.AutoTokens(s);
                if (parts.Length < 2) parts = Numbers(s);
            }
            if (parts == null || parts.Length < 2) return;

            var v = new List<double>(8);
            for (int i = 0; i < parts.Length; i++)
            {
                string p = parts[i].Trim().TrimEnd('.', ',', ';');
                double d;
                if (double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture, out d)
                    && !double.IsNaN(d) && !double.IsInfinity(d))
                    v.Add(d);
            }
            int n = v.Count;
            if (n < 2) return;

            VisionFrame f = new VisionFrame();
            f.X1 = (float)v[0];
            f.Y1 = (float)v[1];

            if (n >= 7)
            {
                f.A1 = (float)v[2];
                f.X2 = (float)v[3];
                f.Y2 = (float)v[4];
                f.A2 = (float)v[5];
                f.Flag = (int)Math.Round(v[6]);
                f.HasPoint2 = true;
            }
            else if (n == 6)
            {
                f.A1 = (float)v[2];
                f.X2 = (float)v[3];
                f.Y2 = (float)v[4];
                f.A2 = (float)v[5];
                f.Flag = 0;
                f.HasPoint2 = true;
            }
            else if (n == 5)
            {
                f.A1 = (float)v[2];
                f.X2 = (float)v[3];
                f.Y2 = (float)v[4];
                f.Flag = 0;
                f.HasPoint2 = true;
            }
            else if (n == 4)
            {
                f.X2 = (float)v[2];
                f.Y2 = (float)v[3];
                f.Flag = 0;
                f.HasPoint2 = true;
            }
            else if (n == 3)
            {
                f.A1 = (float)v[2];
                f.Flag = 0;
            }
            else
            {
                f.Flag = 0;
            }

            list.Add(f);
        }

        private static string[] Numbers(string s)
        {
            var mc = NumRx.Matches(s);
            var arr = new string[mc.Count];
            for (int i = 0; i < mc.Count; i++) arr[i] = mc[i].Value;
            return arr;
        }

        private void FeedFrameBatch(VisionFrame[] batch)
        {
            if (InvokeRequired)
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke(new Action<VisionFrame[]>(FeedFrameBatch), new object[] { batch });
                return;
            }
            for (int i = 0; i < batch.Length; i++) FeedFrameCore(batch[i]);
        }

        // ─────────────────────────── 核心：一帧两路 ───────────────────────────

        private void FeedFrameCore(VisionFrame f)
        {
            _rxFrames++;

            // 无产品：整帧丢弃，两路都不进窗口，也不计 OK/NG
            if (f.NoProduct)
            {
                _rxNoProduct++;
                if (_rxFrames - _lastNoProductLog >= 50 && txtLog != null && IsHandleCreated)
                {
                    _lastNoProductLog = _rxFrames;
                    txtLog.LogMsg("报文标志 = 3（无值 / 无产品），整帧跳过，累计 " + _rxNoProduct + " 帧", saveFile: false);
                }
                return;
            }

            var comp = new Point2Df[PointCount];
            var ready = new bool[PointCount];
            var inCircle = new bool[PointCount];
            var pt = new Point2Df[PointCount];

            pt[0] = new Point2Df(f.X1, f.Y1);
            pt[1] = new Point2Df(f.X2, f.Y2);

            for (int i = 0; i < PointCount; i++)
            {
                if (i == 1 && !f.HasPoint2) continue;

                ready[i] = _pts[i].Filter.TryAdd(pt[i], _samples, out comp[i]);
                _pts[i].Data.Add(pt[i].x, pt[i].y);
                if (ready[i]) _pts[i].Data.AddAverage(comp[i].x, comp[i].y);

                inCircle[i] = (pt[i].x * pt[i].x + pt[i].y * pt[i].y) <= _tolerance * _tolerance;
            }

            bool need0 = NeedComp(0, ready[0]);
            bool need1 = NeedComp(1, ready[1]);

            bool sent = false;
            if (need0 || need1) sent = SendComp(comp[0], need0, comp[1], need1);

            // 整帧判定：报文标志优先，没带标志时退回点位 1 的圆判定
            bool frameOk;
            if (f.Flag == 1) frameOk = true;
            else if (f.Flag == 2) frameOk = false;
            else frameOk = inCircle[0];

            LogCsv(f, pt, comp, ready, inCircle, sent);

            if (!_demoOn)
            {
                _totalCount++;
                if (frameOk) _okCount++;
                else _ngCount++;
            }

            UpdateLabels(f, pt, comp, ready, inCircle, frameOk);
        }

        /// <summary>
        /// 本路这一批要不要写进下发报文：
        /// 攒够了、没被全越限抑制、没落死区、并且本路「发送补偿值」是勾上的。
        /// 不满足就发 0（等于这一路原地不动），不影响另一路。
        /// </summary>
        private bool NeedComp(int i, bool ready)
        {
            if (!ready) return false;
            OffsetFilter flt = _pts[i].Filter;
            if (flt.LastSuppressed) return false;
            if (flt.LastInDeadband) return false;
            return _pts[i].SendEnabled;
        }

        private bool SendComp(Point2Df c0, bool need0, Point2Df c1, bool need1)
        {
            var sender = RobotSender();
            if (sender == null)
            {
                _sendFails++;
                if (!_robotHintShown)
                {
                    _robotHintShown = true;
                    if (txtLog != null && IsHandleCreated)
                        txtLog.LogMsg("补偿未下发：机械手臂通道（TCP客户端）未连接，请打开通讯设置连接 TCP客户端",
                                      Color.Red, false);
                }
                return false;
            }
            _robotHintShown = false;

            // 下发格式：X1,Y1,0,X2,Y2,0;  角度先用 0 占位
            string payload =
                Format(need0 ? c0.x : 0f) + "," + Format(need0 ? c0.y : 0f) + ",0," +
                Format(need1 ? c1.x : 0f) + "," + Format(need1 ? c1.y : 0f) + ",0;";

            if (!sender.SendString(payload)) { _sendFails++; return false; }

            if (txtLog != null && IsHandleCreated)
                txtLog.LogMsg("→ " + payload, saveFile: false);
            return true;
        }

        private static string Format(float v) => v.ToString("F3", CultureInfo.InvariantCulture);

        private void LogCsv(VisionFrame f, Point2Df[] pt, Point2Df[] comp, bool[] ready, bool[] inCircle, bool sent)
        {
            string methodName = comboBox1.SelectedIndex >= 0 && comboBox1.SelectedIndex < comboBox1.Items.Count
                              ? comboBox1.Items[comboBox1.SelectedIndex].ToString() : "";

            for (int i = 0; i < PointCount; i++)
            {
                if (i == 1 && !f.HasPoint2) continue;

                _csvLogger.Log(new CsvRow
                {
                    Point = _pts[i].PointName,
                    RawX = pt[i].x,
                    RawY = pt[i].y,
                    Angle = i == 0 ? f.A1 : f.A2,
                    Flag = f.Flag,
                    Radius = Math.Sqrt((double)pt[i].x * pt[i].x + (double)pt[i].y * pt[i].y),
                    LocalOk = inCircle[i],
                    Ok = f.Flag == 1 || (f.Flag != 2 && inCircle[i]),
                    Tol = _tolerance,
                    HasComp = ready[i],
                    CompX = ready[i] ? comp[i].x : 0f,
                    CompY = ready[i] ? comp[i].y : 0f,
                    Sent = sent,
                    Samples = _samples,
                    MethodIndex = comboBox1.SelectedIndex,
                    MethodName = methodName,
                    Remark = _pts[i].Filter.LastSuppressed ? "全越限保持"
                           : _pts[i].Filter.LastInDeadband ? "死区"
                           : (!_pts[i].SendEnabled ? "本路不发送" : "")
                });
            }
        }

        private void UpdateLabels(VisionFrame f, Point2Df[] pt, Point2Df[] comp, bool[] ready, bool[] inCircle, bool frameOk)
        {
            int now = Environment.TickCount;
            if (unchecked(now - _lastUiTick) < UiIntervalMs) return;
            _lastUiTick = now;

            for (int i = 0; i < PointCount; i++)
            {
                bool has = i == 0 || f.HasPoint2;
                _pts[i].ShowValues(pt[i].x, pt[i].y, comp[i], ready[i],
                                   _pts[i].Filter.Pending, _samples,
                                   _pts[i].Filter.LastSuppressed, _pts[i].Filter.LastInDeadband,
                                   inCircle[i], has);
            }

            lblOkCount.Text = "OK: " + _okCount;
            lblNgCount.Text = "NG: " + _ngCount;
            lblTotalCount.Text = "总数: " + _totalCount;

            UpdateSourceState();
        }

        // ─────────────────────────── 下发通道 ───────────────────────────

        /// <summary>
        /// 机械手臂下发通道：必须是「TCP客户端」页连出来的那条。
        /// CommRegistry 只记最后一个注册的发送器：若 TCP 服务器页后启动/重启，
        /// ActiveSender 会被顶成「TCP服务器」，按名字识别，宁可漏发也绝不把补偿值广播回视觉软件。
        /// </summary>
        private static CommTool.Services.CommSenderInfo RobotSender()
        {
            var s = CommTool.Services.CommRegistry.ActiveSender;
            return s != null && s.Name == "TCP客户端" ? s : null;
        }

        private void WireCommStatus()
        {
            CommTool.Services.CommRegistry.OnSenderChanged -= OnSenderChanged;
            CommTool.Services.CommRegistry.OnSenderChanged += OnSenderChanged;
            CommTool.Services.CommRegistry.OnStatusChanged -= RefreshCommStatus;
            CommTool.Services.CommRegistry.OnStatusChanged += RefreshCommStatus;
            UpdateCommStatusLabels();
        }

        private void OnSenderChanged(string name, bool registered) { RefreshCommStatus(); }

        private void RefreshCommStatus()
        {
            if (InvokeRequired)
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke(new Action(UpdateCommStatusLabels));
                return;
            }
            UpdateCommStatusLabels();
        }

        private static StatusNavList.CommStatus ToNavStatus(CommTool.Services.CommState s)
        {
            switch (s)
            {
                case CommTool.Services.CommState.Running: return StatusNavList.CommStatus.Running;
                case CommTool.Services.CommState.Connected: return StatusNavList.CommStatus.Connected;
                case CommTool.Services.CommState.Error: return StatusNavList.CommStatus.Error;
                default: return StatusNavList.CommStatus.Stopped;
            }
        }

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

        // ─────────────────────────── 演示 ───────────────────────────

        private void ToggleSwitch1_CheckedChanged(object sender, EventArgs e) { SetDemo(toggleSwitch1.Checked); }

        private void SetDemo(bool on)
        {
            _demoOn = on;
            for (int i = 0; i < PointCount; i++) _pts[i].Filter.Reset();

            if (on) StartDemo();
            else StopDemo();

            UpdateSourceState();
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
                VisionFrame f = new VisionFrame();
                f.X1 = (float)((rnd.NextDouble() - 0.5) * _tolerance * 1.2);
                f.Y1 = (float)((rnd.NextDouble() - 0.5) * _tolerance * 1.2);
                f.X2 = (float)((rnd.NextDouble() - 0.5) * _tolerance * 1.5);
                f.Y2 = (float)((rnd.NextDouble() - 0.5) * _tolerance * 1.5);
                f.HasPoint2 = true;

                if (rnd.Next(100) < 8)
                {
                    f.X1 += (float)((rnd.NextDouble() - 0.5) * _tolerance * 5);
                    f.Y1 += (float)((rnd.NextDouble() - 0.5) * _tolerance * 5);
                }
                if (rnd.Next(100) < 12)
                {
                    f.X2 += (float)((rnd.NextDouble() - 0.5) * _tolerance * 6);
                    f.Y2 += (float)((rnd.NextDouble() - 0.5) * _tolerance * 6);
                }

                bool ok1 = f.X1 * f.X1 + f.Y1 * f.Y1 <= _tolerance * _tolerance;
                bool ok2 = f.X2 * f.X2 + f.Y2 * f.Y2 <= _tolerance * _tolerance;

                if (rnd.Next(1000) < 15) f.Flag = 3;              // 偶尔来一帧无产品
                else f.Flag = (ok1 && ok2) ? 1 : 2;

                FeedFrameCore(f);
            };
            _demoTimer.Start();
        }

        private void StopDemo()
        {
            if (_demoTimer != null) _demoTimer.Stop();
        }

        // ─────────────────────────── CSV ───────────────────────────

        private void InitCsvLogger()
        {
            try
            {
                string logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "log");
                if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);

                string fileName = string.Format("offset_log_{0:yyyyMMdd}.csv", DateTime.Now);
                _csvLogger.Start(Path.Combine(logDir, fileName));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("CSV日志初始化失败: " + ex.Message);
            }
        }

        // ─────────────────────────── 配置 ───────────────────────────

        private void LoadParams()
        {
            var kv = ParamFile.Load();
            if (kv.Count == 0) return;

            FillBox(textBox4, kv, "判定半径");
            FillBox(textBox5, kv, "显示范围");
            FillBox(textBox6, kv, "采样数量");

            string pv;
            double v;
            if (kv.TryGetValue("平滑系数", out pv) && TryParseInv(pv, out v)) _smoothAlpha = Clamp(v, 0.1, 1.0);
            if (kv.TryGetValue("限幅半径", out pv) && TryParseInv(pv, out v)) _limitRadius = Clamp(v, 1, 10000);

            string mv;
            if (kv.TryGetValue("图表形式", out mv))
            {
                int mi;
                if (int.TryParse(mv, out mi) && mi >= 0 && mi < 6) _mode = (ChartMode)mi;
            }
            if (kv.TryGetValue("补偿方法", out mv))
            {
                int mi;
                if (int.TryParse(mv, out mi) && mi >= 0 && mi < comboBox1.Items.Count) comboBox1.SelectedIndex = mi;
            }
            if (kv.TryGetValue("演示模式", out mv)) toggleSwitch1.Checked = mv != "0";

            if (kv.TryGetValue("OK计数", out mv)) { int c; if (int.TryParse(mv, out c)) _okCount = c; }
            if (kv.TryGetValue("NG计数", out mv)) { int c; if (int.TryParse(mv, out c)) _ngCount = c; }
            if (kv.TryGetValue("总计数", out mv)) { int c; if (int.TryParse(mv, out c)) _totalCount = c; }

            if (kv.TryGetValue("解析X前缀", out mv)) textBox1.Text = mv;
            if (kv.TryGetValue("解析分隔符", out mv)) textBox2.Text = mv;
            if (kv.TryGetValue("解析后缀", out mv)) textBox3.Text = mv;
            if (kv.TryGetValue("严格模式", out mv)) chkStrictParse.Checked = mv == "1";
            ApplyParseFormat();

            // 点位 1 兼容旧版单路配置（旧的「补偿死区」「补偿系数X」… 先搬成 P1_ 键再读）
            MigrateLegacyKeys(kv);
            _pts[0].LoadParams(kv);
            _pts[1].LoadParams(kv);

            for (int i = 0; i < PointCount; i++) _pts[i].SetChartMode(_mode);
            UpdateParamVisibility();
        }

        /// <summary>旧版只有一路参数，键名没有 P1_ 前缀，读之前先无痛搬过来</summary>
        private static void MigrateLegacyKeys(Dictionary<string, string> kv)
        {
            Migrate(kv, "补偿死区", "P1_死区");
            Migrate(kv, "补偿系数X", "P1_系数X");
            if (!kv.ContainsKey("P1_系数X")) Migrate(kv, "补偿增益", "P1_系数X");
            Migrate(kv, "补偿系数Y", "P1_系数Y");
            if (!kv.ContainsKey("P1_系数Y")) Migrate(kv, "P1_系数X", "P1_系数Y");
            Migrate(kv, "补偿偏置X", "P1_偏置X");
            Migrate(kv, "补偿偏置Y", "P1_偏置Y");
            Migrate(kv, "单步上限", "P1_单步限幅");
            Migrate(kv, "发送补偿", "P1_发送补偿");
            Migrate(kv, "补偿方向", "P1_方向");
        }

        private static void Migrate(Dictionary<string, string> kv, string from, string to)
        {
            string v;
            if (kv.ContainsKey(to)) return;
            if (kv.TryGetValue(from, out v) && v.Length > 0) kv[to] = v;
        }

        private static void FillBox(TextBox box, Dictionary<string, string> kv, string key)
        {
            string v;
            if (box != null && kv.TryGetValue(key, out v) && !string.IsNullOrEmpty(v)) box.Text = v;
        }

        private bool SaveParams()
        {
            var kv = new Dictionary<string, string>();
            kv["判定半径"] = _tolerance.ToString("0.###");
            kv["显示范围"] = _range.ToString("0.###");
            kv["采样数量"] = _samples.ToString();
            kv["平滑系数"] = _smoothAlpha.ToString("0.##");
            kv["限幅半径"] = _limitRadius.ToString("0.###");
            kv["图表形式"] = ((int)_mode).ToString();
            kv["补偿方法"] = ((int)_method).ToString();
            kv["演示模式"] = toggleSwitch1.Checked ? "1" : "0";
            kv["解析X前缀"] = _parse.XPrefix;
            kv["解析分隔符"] = ToText(_parse.Sep);
            kv["解析后缀"] = ToText(_parse.Suffix);
            kv["严格模式"] = StrictParse ? "1" : "0";
            kv["OK计数"] = _okCount.ToString();
            kv["NG计数"] = _ngCount.ToString();
            kv["总计数"] = _totalCount.ToString();

            for (int i = 0; i < PointCount; i++) _pts[i].SaveParams(kv);

            return ParamFile.Save(kv);
        }

        private void SaveParamsOnClose()
        {
            if (_paramsSavedOnClose) return;
            _paramsSavedOnClose = true;
            try { ApplySettings(); } catch { }
            try { ApplyParseFormat(); } catch { }
            try { SaveParams(); } catch { }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            ApplySettings();
            FillBoxesFromState();
            if (SaveParams())
                MessageBox.Show("参数已保存", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("保存失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void FillBoxesFromState()
        {
            textBox4.Text = _tolerance.ToString("0.###");
            textBox5.Text = _range.ToString("0.###");
            textBox6.Text = _samples.ToString();
            UpdateParamVisibility();
        }

        // ─────────────────────────── 按钮与清理 ───────────────────────────

        private void WireButtons()
        {
            button1.Click += Button1_Click;
            button3.Click += Button3_Click;
            btnGuide.Click += BtnGuide_Click;
            btnResetStats.Click += ClearAll_Click;
        }

        private void BtnGuide_Click(object sender, EventArgs e)
        {
            if (_guideForm == null || _guideForm.IsDisposed) _guideForm = new GuideForm();
            if (_guideForm.Visible) { _guideForm.Activate(); return; }
            _guideForm.Show(this);
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (_commForm == null || _commForm.IsDisposed) _commForm = CommTool.MainForm.GetShared();

            if (_commForm.Visible)
            {
                if (_commForm.WindowState == FormWindowState.Minimized)
                    _commForm.WindowState = FormWindowState.Normal;
                _commForm.Activate();
            }
            else _commForm.Show(this);
        }

        /// <summary>清除：两路的采样数据与滤波状态、统计计数、日志、图表一起复位</summary>
        private void ClearAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < PointCount; i++) _pts[i].ClearAll();

            _rxFrames = 0;
            _rxPackets = 0;
            _rxLastFrames = 0;
            _rxNoProduct = 0;
            _sendFails = 0;
            _lastNoProductLog = 0;

            _okCount = 0;
            _ngCount = 0;
            _totalCount = 0;

            lblOkCount.Text = "OK: 0";
            lblNgCount.Text = "NG: 0";
            lblTotalCount.Text = "总数: 0";

            if (txtLog != null) txtLog.ClearLog();
            UpdateSourceState();
        }

        private void UpdateSourceState()
        {
            bool bad = _rxPackets > 0 && _rxLastFrames == 0;
            string state = bad
                ? "解析失败"
                : (_demoOn ? "演示中" : "通讯中") + "  已收 " + _rxPackets + " 包 / " + _rxFrames + " 帧"
                  + (_rxNoProduct > 0 ? "（无产品 " + _rxNoProduct + "）" : "");
            if (!bad) state += RobotSender() != null ? "  下发:TCP客户端" : "  下发:未连接";
            if (!bad && _sendFails > 0) state += "  发送失败 " + _sendFails;
            if (Text != "偏移显示  -  " + state) Text = "偏移显示  -  " + state;
        }

        private static bool TryNum(TextBox box, out double v)
        {
            v = 0;
            if (box == null) return false;
            return TryParseInv(box.Text, out v);
        }

        private static bool TryParseInv(string s, out double v)
        {
            return double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v)
                   && !double.IsNaN(v) && !double.IsInfinity(v);
        }

        private static double Clamp(double v, double lo, double hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }

        // ─────────────────────────── 生命周期 ───────────────────────────

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ActiveControl = null;
            CommTool.MainForm.EnsureAutoStarted();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveParamsOnClose();
            base.OnFormClosing(e);
            if (e.Cancel) _paramsSavedOnClose = false;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SaveParamsOnClose();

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
        }
    }
}
