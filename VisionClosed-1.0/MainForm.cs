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
        private const int PointCount = 2;
        private const int UiIntervalMs = 100;

        private static readonly char[] LineSeps = { '\r', '\n' };

        /// <summary>两个点位各自的工作区：数据、滤波、图表、出口参数全在这一块里</summary>
        private readonly PointPanel[] _pts = new PointPanel[PointCount];

        private readonly ParseFormat _parse = new ParseFormat();

        private int _lastUiTick;
        private Timer _demoTimer;
        private DemoDataProvider _demoProvider;
        private CommTool.MainForm _commForm;
        private GuideForm _guideForm;
        private bool _loading = true;

        private bool _paramsSavedOnClose;
        private int _rxFrames;
        private int _rxPackets;
        private int _rxNoProduct;
        private int _rxSentinel;            //无效值帧数：视觉没测到发 -999 / -999…（多个九）
        private int _rxRejected;            //超拦截阈值被拦下的帧数（按点位各记一次）
        private int _lastRejectLogTick;     //拦截日志限速（TickCount），防连续定位失败刷屏
        private int _lastAngRejectLogTick;  //角度拦截日志限速（TickCount），防连续角度野值刷屏
        private int _lastNoProductLog;
        private int _lastSentinelLogTick;   //无效值日志限速（TickCount），防视觉连续发无效值时刷屏

        /// <summary>无效值判定（无穷小或无穷大都不行）：|值| ≥ 999 或非数字 → 无效，不显示只提示</summary>
        private static bool IsInvalid(float v)
        {
            return float.IsNaN(v) || float.IsInfinity(v) || Math.Abs(v) >= AppConstants.InvalidValueThreshold;
        }

        // 角度补偿最近一次输出（调试转储 VC_SHOT 用；下发角度位由「发送角度补偿」勾选控制）
        private readonly double[] _lastAngComp = new double[PointCount];

        private readonly CsvLogger _csvLogger = new CsvLogger();
        private CompDispatcher _compDispatcher;
        private CommStatusManager _commStatusManager;

        // 日志保留天数与磁盘告警线：工业现场长期跑，不清会撑爆系统盘
        private const int LogKeepDays = 30;
        private const long LogFreeWarnMB = 512;
        private bool _csvFaultLogged;       //CSV 写入失败只提示一次，别每帧刷屏
        private string _startupNotice;      //启动阶段（窗体还没显示）攒下的提示，OnShown 补显
        private Color _startupColor = Color.Red;

        // ── 接收格式：菜单「接收设置」里改，这里只存当前生效的值 ──
        private string _recvPrefix = "";
        private string _recvSepText = ",";
        private string _recvSuffixText = "\\r\\n";
        private bool _strictParse;

        // ── 下发格式 ──
        private int _sendDecimals = 3;
        private string _sendEnderText = ";";

        public MainForm()
        {
            InitializeComponent();

            BuildPointPanels();
            ApplyParseFormat();
            WireCommReceiver();
            WireCommStatus();
            WireButtons();

            // 初始化补偿下发器（在 BuildPointPanels 之后，因为需要 _pts 数组）
            _compDispatcher = new CompDispatcher(_pts, _lastAngComp, txtLog);

            LoadParams();

            InitCsvLogger();
            SetDemo(toggleSwitch1.Checked);
            _loading = false;
        }

        // ─────────────────────────── 建两个点位面板 ───────────────────────────

        private void BuildPointPanels()
        {
            _pts[0] = new PointPanel("点位 1（左）", "P1_",
                                    Color.FromArgb(24, 95, 165), Color.FromArgb(230, 241, 251));
            _pts[1] = new PointPanel("点位 2（右）", "P2_",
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

            if (p.SendEnabled && !CompDispatcher.IsRobotSenderAvailable())
            {
                MessageBox.Show("补偿值通过「TCP客户端」发给机械手臂：\r\n" +
                                "请打开通讯设置，在 TCP客户端 页填好机械手臂 IP/端口并点连接。\r\n" +
                                "（TCP服务器 页只用于接收视觉软件的偏移数据，不负责下发）",
                                "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                p.SetSendCheckedSilently(false);
            }
        }

        // ─────────────────────── 报文格式（菜单弹窗，界面不再摆控件） ───────────────────────

        // ── 公共配置键：读写共用一份常量（定义集中在 AppConstants），避免两处字面量写不一致变成「写得进读不出」
        private const string KDemo = AppConstants.ConfigKeyDemo;
        private const string KXPrefix = AppConstants.ConfigKeyXPrefix;
        private const string KSep = AppConstants.ConfigKeySep;
        private const string KSuffix = AppConstants.ConfigKeySuffix;
        private const string KStrict = AppConstants.ConfigKeyStrict;
        private const string KDecimals = AppConstants.ConfigKeyDecimals;
        private const string KEnder = AppConstants.ConfigKeyEnder;

        /// <summary>把当前状态写进解析器；改完「接收设置」必须调一次</summary>
        private void ApplyParseFormat()
        {
            _parse.XPrefix = _recvPrefix;
            _parse.Sep = ParseFormat.Decode(_recvSepText);
            _parse.Suffix = ParseFormat.Decode(_recvSuffixText);
        }

        /// <summary>把下发格式参数同步给补偿下发器；改完「接收设置」或加载配置后必须调一次</summary>
        private void ApplySendFormat()
        {
            if (_compDispatcher == null) return;
            _compDispatcher.Decimals = _sendDecimals;
            _compDispatcher.Ender = _sendEnderText;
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

            string display = FrameParser.ToVisible(text);
            if (txtLog != null && IsHandleCreated)
                txtLog.LogMsg("收到 " + data.Length + " 字节: " + display, saveFile: false);

            var frames = new List<VisionFrame>();
            bool strict = _strictParse;
            int badFrames = 0;
            string tailError = "";

            if (strict && _parse.SuffixIsLineBreak &&
                !text.EndsWith(_parse.Suffix, StringComparison.Ordinal))
            {
                tailError = "帧尾不是 [" + FrameParser.ToText(_parse.Suffix) + "]";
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

            string cfg = "X前缀=[" + _parse.XPrefix + "] 分隔符=[" + FrameParser.ToText(_parse.Sep) +
                         "] 后缀=[" + FrameParser.ToText(_parse.Suffix) + "]";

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

        // 解析辅助方法已移至 FrameParser.cs

        /// <summary>
        /// 一帧按 X1,Y1,A1,X2,Y2,A2,标志 拆开。
        /// 数字少于 7 个时按位置降级兼容：6 个 = 缺标志；5 个 = 少一个角度；4 个 = 两组 XY；2~3 个 = 只有点位 1。
        /// </summary>
        private void ParseFrame(string frame, bool strict, List<VisionFrame> list)
        {
            if (string.IsNullOrEmpty(frame)) return;
            string s = FrameParser.Normalize(frame);

            string[] parts;
            if (strict)
                parts = _parse.Tokens(s, true);
            else
            {
                parts = _parse.Tokens(s, false);
                if (parts.Length < 2) parts = _parse.AutoTokens(s);
                if (parts.Length < 2) parts = FrameParser.Numbers(s);
            }
            if (parts.Length < 2) return;

            var v = new List<double>(8);
            for (int i = 0; i < parts.Length; i++)
            {
                string p = parts[i].Trim().TrimEnd('.', ',', ';');
                double d;
                if (NumParse.Try(p, out d)) v.Add(d);
            }
            if (v.Count < 2) return;

            list.Add(FrameParser.BuildVisionFrame(v));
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

            // 无效值：无穷小（-999 / -9999…）或无穷大（+999…）或非数字 → 数值无效。
            // 不显示、不计数、不进补偿窗口、不写 CSV，日志简单提示一句（2 秒限速防刷屏）。
            if (IsInvalid(f.X1) || IsInvalid(f.Y1) ||
                (f.HasPoint2 && (IsInvalid(f.X2) || IsInvalid(f.Y2))))
            {
                _rxSentinel++;
                if (txtLog != null && IsHandleCreated &&
                    Environment.TickCount - _lastSentinelLogTick >= 2000)
                {
                    _lastSentinelLogTick = Environment.TickCount;
                    txtLog.LogMsg("收到无效值，本帧跳过，累计 " + _rxSentinel + " 帧");
                }
                return;
            }

            var comp = new Point2Df[PointCount];
            var ready = new bool[PointCount];
            var inRange = new bool[PointCount];         //判定：相机原始值落本点位 X/Y 范围
            var pt = new Point2Df[PointCount];          //偏移值：原始值减基准（图表显示与补偿计算都用它）
            var angComp = new double[PointCount];       //角度补偿（与 X/Y 同批同方法算出；是否下发看「发送角度补偿」勾选）
            var angReady = new bool[PointCount];
            var rejected = new bool[PointCount];        //超拦截阈值：本路本帧整路不接入计算

            for (int i = 0; i < PointCount; i++)
            {
                if (i == 1 && !f.HasPoint2) continue;

                // 基准值：相机原始值减基准才是真实偏移（X/Y 共用一个基准，分点位参数）
                float rx = i == 0 ? f.X1 : f.X2;
                float ry = i == 0 ? f.Y1 : f.Y2;
                double baseOff = _pts[i].BaseOffset;
                pt[i] = new Point2Df((float)(rx - baseOff), (float)(ry - baseOff));

                // OK/NG 判定提前算：按相机原始值落 X/Y 上下限判（无论后面拦不拦截，
                // 计数都要按范围来——是否 NG 只看范围，拦截只管不参与计算）
                inRange[i] = _pts[i].InXyRange(rx, ry);

                // 拦截：X 或 Y 任一轴的偏移量绝对值超过本点位对应阈值，判为定位失败/野值，
                // 本路本帧整体跳过。不进补偿窗口、不进角度批（该点位两批仍严格对齐）、
                // ready 保持 false 使本路下发 0（另一路照常补）。
                // 计数不受拦截影响：是否 NG 只按 X/Y 范围判（2026-12-08 用户口径）。
                // 不写这里的数据永远污染不了均值/σ。
                double rejX = _pts[i].Filter.RejectX;
                double rejY = _pts[i].Filter.RejectY;
                bool overX = rejX > 0 && Math.Abs(pt[i].X) > rejX;
                bool overY = rejY > 0 && Math.Abs(pt[i].Y) > rejY;
                if (overX || overY)
                {
                    rejected[i] = true;
                    _rxRejected++;
                    if (txtLog != null && IsHandleCreated &&
                        Environment.TickCount - _lastRejectLogTick >= 2000)
                    {
                        _lastRejectLogTick = Environment.TickCount;
                        string x3 = pt[i].X.ToString("0.###"), y3 = pt[i].Y.ToString("0.###");
                        string why = overX && overY
                            ? "X=" + x3 + ">" + rejX.ToString("0.###") + " 且 Y=" + y3 + ">" + rejY.ToString("0.###")
                            : overX
                                ? "X=" + x3 + ">" + rejX.ToString("0.###")
                                : "Y=" + y3 + ">" + rejY.ToString("0.###");
                        txtLog.LogMsg(_pts[i].PointName + " 偏移量超拦截阈值（" + why
                                      + "），本帧该路不参与计算，累计 " + _rxRejected + " 帧",
                                      Color.DarkOrange, false);
                    }
                    continue;
                }

                // 采样数量、判定范围都是分点位的，各用各的。
                // NG 点计入 NG 点数但不参与补偿计算——NaN 占位进批（批次与角度严格对齐，
                // 同一帧完成），批内剔除不污染补偿值
                ready[i] = _pts[i].Filter.TryAdd(pt[i], inRange[i], _pts[i].Samples, out comp[i]);
                _pts[i].Data.Add(pt[i].X, pt[i].Y);
                if (ready[i]) _pts[i].Data.AddAverage(comp[i].X, comp[i].Y);

                // 角度补偿：实测角度进各自点位的角度通道，与 X/Y 同批同方法算出。
                // 判定联动：XY 判 NG 的帧角度不可信——帧仍占批次名额（与 XY 批次同一帧完成、严格对齐），
                // 批内按 NaN 占位剔除不参与计算；整批全是 NG 时角度保持上一输出且不下发。
                // 角度同口径：|角度| ≥ 999 / 非数字视为没测到，按占位进批（批次仍与 XY 对齐，批内剔除不参与计算）
                // 角度拦截阈值：实测角度绝对值超过它，本帧角度不可信，按 NG 占位进批（批次仍对齐，批内剔除）
                float av = i == 0 ? f.A1 : f.A2;
                double angRej = _pts[i].Filter.AngleReject;
                bool angOver = angRej > 0 && Math.Abs(av) > angRej;
                if (angOver && txtLog != null && IsHandleCreated &&
                    Environment.TickCount - _lastAngRejectLogTick >= 2000)
                {
                    _lastAngRejectLogTick = Environment.TickCount;
                    txtLog.LogMsg(_pts[i].PointName + " 角度超拦截阈值（A=" + av.ToString("0.###")
                                  + ">" + angRej.ToString("0.###") + "），本帧角度不参与计算，本帧角度按占位进批",
                                  Color.DarkOrange, false);
                }
                angReady[i] = _pts[i].Filter.TryAddAngle(av, inRange[i] && !IsInvalid(av) && !angOver, _pts[i].Samples, out angComp[i]);
                if (angReady[i]) _lastAngComp[i] = angComp[i];   //只记最近一次「算出的」值
            }

            bool need0 = _compDispatcher.NeedComp(0, ready[0]);
            bool need1 = _compDispatcher.NeedComp(1, ready[1]);

            if (need0 || need1) _compDispatcher.Send(comp[0], need0, comp[1], need1);

            LogCsv(f, pt, comp, ready, inRange, rejected);

            // 计数分点位各记各的：OK/NG 只按本点位弹窗里配的 X/Y 范围判（原始值落框内=OK、出框=NG）。
            // 拦截帧同样按范围计数——拦截只代表不参与补偿计算，不代表 NG（2026-12-08 用户口径）。
            // 报文标志 1/2 不参与判定（2026-11-18 用户口径：以本地范围为准）；标志 3（无产品）仍整帧丢弃。
            for (int i = 0; i < PointCount; i++)
            {
                if (i == 1 && !f.HasPoint2) continue;
                _pts[i].AddCount(inRange[i]);   //是否 NG 只看范围，拦截帧照判
            }

            UpdateLabels(f, pt, comp, ready, rejected);
        }

        private void LogCsv(VisionFrame f, Point2Df[] pt, Point2Df[] comp, bool[] ready, bool[] inRange, bool[] rejected)
        {
            // 判定：只按各点位弹窗里配的 X/Y 范围本地判（出范围即 NG），拦截不改变判定——
            // 是否 NG 只看范围（2026-12-08 用户口径）；拦截列另记 P1/P2 供区分。
            // 报文标志 1/2 不参与（2026-11-18 用户口径）；两点位都要求：任一路出范围整行记 NG；
            // 报文没带点位 2 时只看点位 1。
            bool ok1 = inRange[0];
            bool ok2 = f.HasPoint2 && inRange[1];
            bool hasJudge = true;
            bool ok = ok1 && ok2;

            string rejectText = "";
            if (rejected[0]) rejectText = "P1";
            if (f.HasPoint2 && rejected[1]) rejectText = rejectText.Length == 0 ? "P2" : rejectText + "+P2";

            bool has2 = f.HasPoint2 && ready[1];

            _csvLogger.Log(new CsvRow
            {
                // X/Y 列记「减基准后的偏差值」（补偿计算用的就是它）；补偿列同域。
                // 被拦截的帧也照记实际偏差，方便现场看「多大值被拦下来了」。
                X1 = pt[0].X,
                Y1 = pt[0].Y,
                A1 = f.A1,
                X2 = f.HasPoint2 ? pt[1].X : 0f,
                Y2 = f.HasPoint2 ? pt[1].Y : 0f,
                A2 = f.HasPoint2 ? f.A2 : 0f,
                HasPoint2 = f.HasPoint2,
                HasJudge = hasJudge,
                Ok = ok,
                Reject = rejectText,
                HasComp1 = ready[0],
                CompX1 = comp[0].X,
                CompY1 = comp[0].Y,
                Method1 = ready[0] ? CompMethodText.Of(_pts[0].Filter.Method) : "",
                HasComp2 = has2,
                CompX2 = comp[1].X,
                CompY2 = comp[1].Y,
                Method2 = has2 ? CompMethodText.Of(_pts[1].Filter.Method) : ""
            });

            //写盘失败已在 CsvLogger 内部拦下并停记录，这里只提示一次，避免每帧刷屏
            if (_csvLogger.LastError != null && !_csvFaultLogged)
            {
                _csvFaultLogged = true;
                LogUi("CSV 记录已停止：" + _csvLogger.LastError
                      + "（界面照常显示，清理磁盘空间后重启即可恢复记录）", Color.Red);
            }
        }

        private void UpdateLabels(VisionFrame f, Point2Df[] pt, Point2Df[] comp, bool[] ready, bool[] rejected)
        {
            int now = Environment.TickCount;
            if (unchecked(now - _lastUiTick) < UiIntervalMs) return;
            _lastUiTick = now;

            for (int i = 0; i < PointCount; i++)
            {
                // 被拦截的点位不刷新状态头，保留上一帧的正常值，避免把巨值摆到台面上
                bool has = (i == 0 || f.HasPoint2) && !rejected[i];
                _pts[i].ShowValues(pt[i].X, pt[i].Y, comp[i], ready[i],
                                   _pts[i].Filter.Pending, _pts[i].Samples,
                                   _pts[i].Filter.LastSuppressed, _pts[i].Filter.LastInDeadband,
                                   has);
            }
        }

        // ─────────────────────────── 下发通道 ───────────────────────────

        private void WireCommStatus()
        {
            _commStatusManager = new CommStatusManager(label1, label2);
            _commStatusManager.Bind();
        }

        /// <summary>角度补偿调试文本（VC_SHOT 转储专用）：点位 1/点位 2 最近一次角度补偿输出。
        /// 用 Filter.LastAngleValid 判有效性：Reset（清除/改参数）后显示 "-"，不会挂旧值。</summary>
        private string angDebugText()
        {
            var f0 = _pts[0].Filter;
            var f1 = _pts[1].Filter;
            string v0 = f0.LastAngleValid ? _lastAngComp[0].ToString("F3", CultureInfo.InvariantCulture) : "-";
            string v1 = f1.LastAngleValid ? _lastAngComp[1].ToString("F3", CultureInfo.InvariantCulture) : "-";
            return "v=" + v0 + "|" + v1
                 + " pend=" + f0.PendingAngle + "/" + f1.PendingAngle
                 + " sup=" + (f0.LastAngleSuppressed ? 1 : 0) + "/" + (f1.LastAngleSuppressed ? 1 : 0)
                 + " db=" + (f0.LastAngleInDeadband ? 1 : 0) + "/" + (f1.LastAngleInDeadband ? 1 : 0);
        }

        // ─────────────────────────── 演示 ───────────────────────────

        private void ToggleSwitch1_CheckedChanged(object sender, EventArgs e) { SetDemo(toggleSwitch1.Checked); }

        private void SetDemo(bool on)
        {
            for (int i = 0; i < PointCount; i++) _pts[i].Filter.Reset();

            if (on) StartDemo();
            else StopDemo();
        }

        private void StartDemo()
        {
            if (_demoTimer != null)
            {
                if (!_demoTimer.Enabled) _demoTimer.Start();
                return;
            }

            _demoProvider = new DemoDataProvider(_pts);
            _demoTimer = new Timer();
            _demoTimer.Interval = DemoDataProvider.Interval;
            _demoTimer.Tick += delegate
            {
                VisionFrame f = _demoProvider.Generate();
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

                CsvLogger.PurgeOldLogs(logDir, LogKeepDays);   //只删本程序生成的过期 csv

                long free = CsvLogger.FreeSpaceMB(logDir);
                if (free >= 0 && free < LogFreeWarnMB)
                    LogUi("日志磁盘剩余 " + free + " MB（低于 " + LogFreeWarnMB + " MB），请清理 " + logDir, Color.Red);

                _csvLogger.Start(logDir);   //文件名按当天日期由 CsvLogger 内部生成，跨天自动切新文件
            }
            catch (Exception ex)
            {
                ErrorLog.Record("MainForm.InitCsvLogger", ex);
                System.Diagnostics.Debug.WriteLine("CSV日志初始化失败: " + ex.Message);
                LogUi("CSV 日志无法写入（" + ex.Message + "），程序照常运行但本次不记录数据", Color.Red);
            }
        }

        /// <summary>启动阶段往界面日志写一行；句柄还没建好就先攒着，等窗体显示出来再补上</summary>
        private void LogUi(string msg, Color color)
        {
            System.Diagnostics.Debug.WriteLine(msg);
            if (!IsHandleCreated || txtLog == null)
            {
                _startupNotice = _startupNotice == null ? msg : _startupNotice + " ｜ " + msg;
                _startupColor = color;
                return;
            }
            txtLog.LogMsg(msg, color, false);
        }

        // ─────────────────────────── 配置 ───────────────────────────

        private void LoadParams()
        {
            var kv = ParamFile.Load();
            if (kv.Count == 0) return;

            string mv;
            //演示开关严格跟随配置：只有明确写 "1" 才算开；键缺失、空值、脏数据一律默认关，绝不强制打开
            if (kv.TryGetValue(KDemo, out mv)) toggleSwitch1.Checked = mv == "1";

            if (kv.TryGetValue(KXPrefix, out mv)) _recvPrefix = mv;
            if (kv.TryGetValue(KSep, out mv)) _recvSepText = mv;
            if (kv.TryGetValue(KSuffix, out mv)) _recvSuffixText = mv;
            if (kv.TryGetValue(KStrict, out mv)) _strictParse = mv == "1";

            int sd;
            if (kv.TryGetValue(KDecimals, out mv) && int.TryParse(mv, out sd)) _sendDecimals = (int)Clamp(sd, 0, 6);
            if (kv.TryGetValue(KEnder, out mv)) _sendEnderText = mv;

            ApplyParseFormat();
            ApplySendFormat();

            // 点位 1 兼容旧版单路配置（旧的「补偿死区」「补偿系数X」… 先搬成 P1_ 键再读）
            ConfigMigrator.MigrateLegacyKeys(kv);
            _pts[0].LoadParams(kv);
            _pts[1].LoadParams(kv);

        }

        private bool SaveParams()
        {
            var kv = new Dictionary<string, string>();
            kv[KDemo] = toggleSwitch1.Checked ? "1" : "0";
            kv[KXPrefix] = _recvPrefix;
            kv[KSep] = _recvSepText;
            kv[KSuffix] = _recvSuffixText;
            kv[KStrict] = _strictParse ? "1" : "0";
            kv[KDecimals] = _sendDecimals.ToString();
            kv[KEnder] = _sendEnderText;

            for (int i = 0; i < PointCount; i++) _pts[i].SaveParams(kv);

            return ParamFile.Save(kv);
        }

        private void SaveParamsOnClose()
        {
            if (_paramsSavedOnClose) return;
            _paramsSavedOnClose = true;
            try { ApplyParseFormat(); } catch { }
            try { SaveParams(); } catch { }
        }

        // ─────────────────────────── 按钮与清理 ───────────────────────────

        private void WireButtons()
        {
            menuComm.Click += MenuComm_Click;
            menuRecv.Click += MenuRecv_Click;
            menuCam1.Click += MenuCam1_Click;
            menuCam2.Click += MenuCam2_Click;
            menuGuide.Click += MenuGuide_Click;
            menuManual.Click += MenuManual_Click;
            btnClearLog.Click += BtnClearLog_Click;
            toggleSwitch1.CheckedChanged += ToggleSwitch1_CheckedChanged;

            // 两个状态灯双击直接打开通讯面板，不用每次都去拉菜单
            label1.DoubleClick += MenuComm_Click;
            label2.DoubleClick += MenuComm_Click;
            toolTipParams.SetToolTip(label1, "相机通讯状态；双击打开「通讯设置 → 通讯」面板");
            toolTipParams.SetToolTip(label2, "机器人通讯状态；双击打开「通讯设置 → 通讯」面板");
        }

        /// <summary>菜单「通讯设置 → 通讯」：直接拉起通讯面板（TCP服务器收、TCP客户端发）</summary>
        private void MenuComm_Click(object sender, EventArgs e) { OpenCommPanel(); }

        /// <summary>菜单「接收设置」：解析格式弹窗，确定后立刻生效并落盘</summary>
        private void MenuRecv_Click(object sender, EventArgs e)
        {
            using (var dlg = new ReceiveSettingsForm())
            {
                dlg.SetValues(_recvPrefix, _recvSepText, _recvSuffixText, _strictParse,
                              _sendDecimals.ToString(), _sendEnderText);
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                _recvPrefix = dlg.PrefixText;
                _recvSepText = dlg.SepText;
                _recvSuffixText = dlg.SuffixText;
                _strictParse = dlg.Strict;

                int sd;
                if (int.TryParse(dlg.SendDecimalsText.Trim(), out sd)) _sendDecimals = (int)Clamp(sd, 0, 6);
                _sendEnderText = dlg.SendEnderText;

                ApplyParseFormat();
                ApplySendFormat();
                SaveParams();
                if (txtLog != null) txtLog.LogMsg("收发格式已更新：前缀[" + _recvPrefix + "] 分隔[" + _recvSepText
                                                  + "] 帧尾[" + _recvSuffixText + "]" + (_strictParse ? " 严格" : "")
                                                  + " ｜ 下发小数位=" + _sendDecimals + " 结束符[" + _sendEnderText + "]",
                                                  saveFile: false);
            }
        }

        /// <summary>菜单「参数设置 → 点位 1 / 点位 2」：对应点位（左右图表）的参数弹窗</summary>
        private void MenuCam1_Click(object sender, EventArgs e) { OpenPointParams(0); }
        private void MenuCam2_Click(object sender, EventArgs e) { OpenPointParams(1); }

        private void OpenPointParams(int idx)
        {
            using (var dlg = new PointSettingsForm(_pts[idx]))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                SaveParams();
                if (txtLog != null) txtLog.LogMsg(_pts[idx].PointName + " 参数已更新并保存", saveFile: false);
            }
        }

        /// <summary>菜单「帮助 → 操作指引」：弹操作说明窗口，不再占按钮位置</summary>
        private void MenuGuide_Click(object sender, EventArgs e)
        {
            if (_guideForm == null || _guideForm.IsDisposed) _guideForm = new GuideForm();
            if (_guideForm.Visible) { _guideForm.Activate(); return; }
            _guideForm.Show(this);
        }

        /// <summary>菜单「帮助 → 操作手册」：用系统默认浏览器打开操作手册 HTML（界面截图标注 + 流程图）</summary>
        private void MenuManual_Click(object sender, EventArgs e)
        {
            string file = FindManual();
            if (file == null)
            {
                MessageBox.Show(this,
                    "未找到「操作手册.html」。\r\n它应位于程序目录或其上层目录（与 VisionClosed.sln 同级）。",
                    "操作手册", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(file) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ErrorLog.Record("MainForm.OpenManual", ex);
                MessageBox.Show(this, "打开操作手册失败：" + ex.Message,
                    "操作手册", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>从程序目录向上最多 6 级找「操作手册.html」，兼容 bin/x64/Release/... 各层部署位置</summary>
        private static string FindManual()
        {
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 6 && !string.IsNullOrEmpty(dir); i++)
            {
                string p = System.IO.Path.Combine(dir, "操作手册.html");
                if (System.IO.File.Exists(p)) return p;
                dir = System.IO.Path.GetDirectoryName(dir.TrimEnd(System.IO.Path.DirectorySeparatorChar));
            }
            return null;
        }

        /// <summary>通讯面板是本进程内的单例窗体，重复点只是激活已有窗口</summary>
        private void OpenCommPanel()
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

        /// <summary>只清屏幕上的日志文本，不动采样数据与计数（清数据用各点位自己的「清除」）</summary>
        private void BtnClearLog_Click(object sender, EventArgs e)
        {
            if (txtLog != null) txtLog.ClearLog();
        }

        // 标题栏固定为 Designer 里的「rrd」，不再动态拼接收发状态（用户口径 2026-11-19）

        private static double Clamp(double v, double lo, double hi) => MathUtils.Clamp(v, lo, hi);

        // ─────────────────────────── 生命周期 ───────────────────────────

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ActiveControl = null;
            CommTool.MainForm.EnsureAutoStarted();

            //启动阶段（日志/磁盘）的告警现在才补显出来
            if (_startupNotice != null)
            {
                if (txtLog != null) txtLog.LogMsg(_startupNotice, _startupColor, false);
                _startupNotice = null;
            }

            string shot = Environment.GetEnvironmentVariable("VC_SHOT");
            if (!string.IsNullOrEmpty(shot))
            {
                int delay = 1500;
                int d;
                if (int.TryParse(Environment.GetEnvironmentVariable("VC_SHOT_DELAY"), out d) && d > 0) delay = d;
                bool testClear = Environment.GetEnvironmentVariable("VC_CLEAR") == "1";
                bool testMax = Environment.GetEnvironmentVariable("VC_MAX") == "1";

                var t = new Timer { Interval = delay };
                t.Tick += delegate
                {
                    t.Stop();
                    if (testMax)
                    {
                        WindowState = FormWindowState.Maximized;
                        Application.DoEvents();     // 等布局按最大化尺寸重排完
                    }
                    using (var bmp = new Bitmap(Width, Height))
                    {
                        DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
                        bmp.Save(shot, System.Drawing.Imaging.ImageFormat.Png);
                    }
                    var sb = new System.Text.StringBuilder();
                    sb.AppendLine("Form " + Width + "x" + Height + "  Client " + ClientSize.Width + "x" + ClientSize.Height
                                  + "  AutoScale " + AutoScaleFactor);
                    sb.AppendLine("label1 AutoSize=" + label1.AutoSize + " Margin=" + label1.Margin
                                  + " rowStyleH=" + tlpCommonTop.RowStyles[0].Height
                                  + " topH=" + tlpCommonTop.Height + " font=" + label1.Font.SizeInPoints);
                    sb.AppendLine("counts=" + _pts[0].DebugCountsText());
                    sb.AppendLine("axis0 " + _pts[0].DebugAxisText());
                    sb.AppendLine("axis1 " + _pts[1].DebugAxisText());
                    sb.AppendLine("angleComp=" + angDebugText());   //角度补偿调试（VC_SHOT 专用）
                    sb.AppendLine("rx=" + _rxPackets + "包/" + _rxFrames + "帧 无产品=" + _rxNoProduct + " 无效值=" + _rxSentinel);   //VC_SHOT 专用
                    TestScreenshots.Dump(this, 0, sb);
                    TestScreenshots.DumpMenu(menuMain, 0, sb);
                    System.IO.File.WriteAllText(shot + ".txt", sb.ToString());

                    // VC_CLEAR=1：截完第一张后调两个点位的「清除」，再截一张验证计数归零（临时调试用）
                    if (testClear)
                    {
                        _pts[0].ClearAll();
                        _pts[1].ClearAll();
                        var t3 = new Timer { Interval = 1000 };
                        t3.Tick += delegate
                        {
                            t3.Stop();
                            using (var bmp = new Bitmap(Width, Height))
                            {
                                DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
                                bmp.Save(shot.Replace(".png", "_clear.png"), System.Drawing.Imaging.ImageFormat.Png);
                            }
                            System.IO.File.AppendAllText(shot + ".txt",
                                "\nclear-check counts=" + _pts[0].DebugCountsText());
                            Close();
                        };
                        t3.Start();
                        return;
                    }

                    // VC_DIALOG=路径：顺手把「参数设置」弹窗也截一张，用于验收（临时调试用）
                    string dlgShot = Environment.GetEnvironmentVariable("VC_DIALOG");
                    if (!string.IsNullOrEmpty(dlgShot))
                    {
                        var d = new PointSettingsForm(_pts[0]);
                        d.Show(this);
                        var t2 = new Timer { Interval = 600 };
                        t2.Tick += delegate
                        {
                            t2.Stop();
                            using (var bmp = new Bitmap(d.Width, d.Height))
                            {
                                d.DrawToBitmap(bmp, new Rectangle(0, 0, d.Width, d.Height));
                                bmp.Save(dlgShot, System.Drawing.Imaging.ImageFormat.Png);
                            }
                            d.Close();
                            Close();
                        };
                        t2.Start();
                        return;
                    }

                    // VC_COMM=路径：截「通讯设置」面板（TCP服务器收 / TCP客户端发），临时调试用
                    string commShot = Environment.GetEnvironmentVariable("VC_COMM");
                    if (!string.IsNullOrEmpty(commShot))
                    {
                        OpenCommPanel();
                        _commForm.Location = new Point(Location.X + Width, Location.Y);
                        var t5 = new Timer { Interval = 800 };
                        t5.Tick += delegate
                        {
                            t5.Stop();
                            using (var bmp = new Bitmap(_commForm.Width, _commForm.Height))
                            {
                                _commForm.DrawToBitmap(bmp, new Rectangle(0, 0, _commForm.Width, _commForm.Height));
                                bmp.Save(commShot, System.Drawing.Imaging.ImageFormat.Png);
                            }
                            _commForm.Hide();
                            Close();
                        };
                        t5.Start();
                        return;
                    }

                    Close();
                };
                t.Start();
            }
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
                if (_commStatusManager != null) _commStatusManager.Unbind();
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
