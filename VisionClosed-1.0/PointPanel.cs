using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace VisionClosed
{
    /// <summary>
    /// 一个点位的完整工作区：状态头 + 一张大图 + 六张小图 + OK·NG 计数行。
    /// 两个点位各建一个实例，图表形式 / 基准值 / X·Y 判定范围 / 显示范围 / 采样数量 / OK·NG 计数 /
    /// 补偿方法及全部补偿参数各留各的；参数编辑统一走「参数设置」弹窗（PointSettingsForm），
    /// 面板上不再摆参数输入框。外面共用「解析格式、下发格式」这几项整机设置。
    /// </summary>
    public class PointPanel : UserControl
    {
        private const int PreviewCount = 6;

        private static readonly string[] SmallCaptions =
        {
            "散点图", "CPK", "距离趋势", "分量柱状", "I-MR 控制图", "CPK 表格"
        };

        private static readonly ChartMode[] SmallModes =
        {
            ChartMode.Scatter, ChartMode.Cpk, ChartMode.TrendR, ChartMode.Bars, ChartMode.IMR, ChartMode.CpkTable
        };

        private static readonly string[] ModeBrief =
        {
            "散点图  |  偏移落点（原始值减基准），框内 OK / 框外 NG，金圈=本批补偿值",
            "CPK  |  X:偏移距离  Y:样本频数，柱高之和 = n，单边 Cpu≥1.33 合格",
            "距离趋势  |  X:帧号  Y:偏移距离，看漂移、突变与超差",
            "分量柱状  |  X:帧号  Y:分量偏移，左 X 右 Y 两根柱看正负 bias",
            "I-MR 控制图  |  X:帧号  Y:上=分量值(I图) 下=移动极差(MR图)，X蓝Y橙，出界即不稳",
            "CPK 表格  |  产品统计：X/Y/偏移距离逐项 n μ σ Cpk 合格率 PPM，n≥30 且 Cpk≥1.33 判合格"
        };

        /// <summary>本点位的落点历史，六张图共用一份</summary>
        public readonly OffsetData Data = new OffsetData();

        /// <summary>本点位的补偿计算器，窗口与上次输出各留各的</summary>
        public readonly OffsetFilter Filter = new OffsetFilter();

        /// <summary>配置键前缀，例如 "P1_"</summary>
        public readonly string Prefix;

        /// <summary>面板名，例如「点位 1」</summary>
        public readonly string PointName;

        private OffsetChart _big;
        private readonly OffsetChart[] _small = new OffsetChart[PreviewCount];
        private readonly ToolTip _tip = new ToolTip();

        private Label _lblXy;
        private Label _lblComp;

        private Label _lblOk, _lblNg, _lblTotal;

        // 参数已收进菜单「参数设置」弹窗（PointSettingsForm），面板上只留计数与清除
        private bool _sendEnabled;
        private bool _sendAngleEnabled;
        private bool _invert;

        private ChartMode _mode = ChartMode.Scatter;
        private bool _loading = true;

        /// <summary>本点位基准值：相机原始值减去它才是真实偏移（X/Y 共用一个基准，角度基准固定 0）</summary>
        public double BaseOffset { get; private set; } = 0.5D;

        /// <summary>判定范围按相机「原始值」：X ∈ [XLower, XUpper] 且 Y ∈ [YLower, YUpper] 才算 OK</summary>
        public double XLower { get; private set; } = 0.2D;
        public double XUpper { get; private set; } = 1.1D;
        public double YLower { get; private set; } = 0.2D;
        public double YUpper { get; private set; } = 0.9D;

        /// <summary>本点位图表显示范围（±）</summary>
        public double DisplayRange { get; private set; } = 100D;

        /// <summary>本点位采样数量：攒够这么多个偏差算一次补偿</summary>
        public int Samples { get; private set; } = 20;

        /// <summary>本点位计数（一帧算一个产品）</summary>
        public int OkCount { get; private set; }
        public int NgCount { get; private set; }
        public int TotalCount { get { return OkCount + NgCount; } }

        /// <summary>本点位任意参数被改动</summary>
        public event EventHandler ParamsChanged;

        /// <summary>「发送补偿值」勾选状态（在参数设置弹窗里改）</summary>
        public bool SendEnabled { get { return _sendEnabled; } }

        /// <summary>「发送角度补偿」勾选状态：勾选后下发报文角度位发算出的角度补偿值，不勾固定发 0</summary>
        public bool SendAngleEnabled { get { return _sendAngleEnabled; } }

        /// <summary>输出方向：true = 反向（发修正量）</summary>
        public bool Invert { get { return _invert; } }

        public PointPanel(string pointName, string prefix, Color accent, Color accentLight)
        {
            PointName = pointName;
            Prefix = prefix;

            DoubleBuffered = true;
            BackColor = Color.White;
            Padding = new Padding(0);

            CreateStatusLabels(accent);
            var header = CreateHeaderPanel(accent, accentLight);
            _big = CreateBigChart();
            var tlpSmall = CreateSmallCharts();
            var tlpBase = BuildCountsRow();

            var root = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 4,
                Dock = DockStyle.Fill,
                Margin = new Padding(0)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 132F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            root.Controls.Add(header, 0, 0);
            root.Controls.Add(_big, 0, 1);
            root.Controls.Add(tlpSmall, 0, 2);
            root.Controls.Add(tlpBase, 0, 3);

            Controls.Add(root);
            _big.HintText = ModeBrief[0];
            SyncRangeBox();
            _loading = false;
        }

        private void CreateStatusLabels(Color accent)
        {
            _lblXy = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = "X: -   Y: -",
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = accent,
                Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular),
                Margin = new Padding(8, 0, 4, 0)
            };
            _lblComp = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = "补偿: 采集中",
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(95, 94, 90),
                Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular),
                Margin = new Padding(4, 0, 4, 0)
            };
        }

        private TableLayoutPanel CreateHeaderPanel(Color accent, Color accentLight)
        {
            var header = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Dock = DockStyle.Fill,
                BackColor = accentLight,
                Margin = new Padding(0)
            };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 204F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lblTitle = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = PointName,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = accent,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                Margin = new Padding(8, 0, 4, 0)
            };
            header.Controls.Add(lblTitle, 0, 0);
            header.Controls.Add(_lblXy, 1, 0);
            header.Controls.Add(_lblComp, 2, 0);

            return header;
        }

        private OffsetChart CreateBigChart()
        {
            return new OffsetChart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Caption = "",
                Compact = false,
                DataSource = Data,
                DisplayRange = 100D,
                Mode = ChartMode.Scatter,
                Margin = new Padding(2, 2, 2, 2)
            };
        }

        private TableLayoutPanel CreateSmallCharts()
        {
            var tlpSmall = new TableLayoutPanel
            {
                ColumnCount = PreviewCount,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Margin = new Padding(2)
            };
            for (int i = 0; i < PreviewCount; i++)
                tlpSmall.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / PreviewCount));
            tlpSmall.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            for (int i = 0; i < PreviewCount; i++)
            {
                int idx = i;
                var c = new OffsetChart
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    Caption = SmallCaptions[i],
                    Compact = true,
                    Cursor = Cursors.Hand,
                    DataSource = Data,
                    DisplayRange = 100D,
                    Mode = SmallModes[i],
                    Picked = i == 0,
                    Margin = new Padding(2)
                };
                c.Click += delegate { SetChartMode((ChartMode)idx); };
                _small[i] = c;
                tlpSmall.Controls.Add(c, i, 0);
            }

            return tlpSmall;
        }

        /// <summary>
        /// 小图下面这一条：本点位 OK·NG 计数 + 清除。设置类参数已收进菜单「参数设置」弹窗。
        /// </summary>
        private TableLayoutPanel BuildCountsRow()
        {
            _lblOk = CountLabel("OK: 0", Color.FromArgb(59, 109, 17));
            _lblNg = CountLabel("NG: 0", Color.FromArgb(163, 45, 45));
            _lblTotal = CountLabel("总数: 0", Color.FromArgb(60, 60, 60));

            // 三个计数放进一个等分小面板，横向窄一点也不会把数字切掉
            var pnlCounts = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Margin = new Padding(0)
            };
            pnlCounts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            pnlCounts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            pnlCounts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            pnlCounts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlCounts.Controls.Add(_lblOk, 0, 0);
            pnlCounts.Controls.Add(_lblNg, 1, 0);
            pnlCounts.Controls.Add(_lblTotal, 2, 0);

            var btnClear = new Button
            {
                Dock = DockStyle.Fill,
                Text = "清除",
                Margin = new Padding(6, 6, 2, 6)
            };
            btnClear.Click += delegate { ClearAll(); };

            var tlp = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 0, 2, 0)
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            tlp.Controls.Add(pnlCounts, 0, 0);
            tlp.Controls.Add(btnClear, 1, 0);

            _tip.SetToolTip(_lblOk, "原始值落在弹窗里配的 X/Y 范围内记 OK（与报文标志无关）");
            _tip.SetToolTip(_lblNg, "原始值超出弹窗里配的 X/Y 范围记 NG（与报文标志无关）");
            _tip.SetToolTip(btnClear, "只清本点位的落点数据、半批采样与本点位计数，另一路照常");

            return tlp;
        }

        private static Label CountLabel(string text, Color fore)
        {
            return new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = fore,
                Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold),
                Margin = new Padding(2, 0, 2, 0)
            };
        }

        /// <summary>
        /// 参数设置弹窗（PointSettingsForm）确定后一次性写入本点位全部参数。
        /// 数值在弹窗里已校验，这里只做限幅兜底；发送补偿勾选会经 ParamsChanged 触发通道校验。
        /// </summary>
        public void ApplyDialogParams(double range, int samples, bool send,
                                      double deadbandX, double deadbandY, double gainX, double gainY,
                                      double offsetX, double offsetY, double maxStep, bool invert)
        {
            SetDisplayRange(Clamp(range, 0.1, AppConstants.MaxParameterValue));

            samples = (int)Clamp(samples, 2, 20000);
            if (samples != Samples)
            {
                Samples = samples;
                Filter.Reset();         // 采样数量变了，半批的数据作废
            }

            _sendEnabled = send;
            Filter.DeadbandX = Clamp(deadbandX, 0, AppConstants.MaxParameterValue);
            Filter.DeadbandY = Clamp(deadbandY, 0, AppConstants.MaxParameterValue);
            Filter.GainX = Clamp(gainX, 0.2, 1.0);
            Filter.GainY = Clamp(gainY, 0.2, 1.0);
            Filter.OffsetX = Clamp(offsetX, -AppConstants.MaxParameterValue, AppConstants.MaxParameterValue);
            Filter.OffsetY = Clamp(offsetY, -AppConstants.MaxParameterValue, AppConstants.MaxParameterValue);
            Filter.MaxStep = Clamp(maxStep, 0, AppConstants.MaxParameterValue);
            Filter.Invert = invert;
            _invert = invert;

            RefreshCounts();
            if (_loading) return;
            EventHandler h = ParamsChanged;
            if (h != null) h(this, EventArgs.Empty);
        }

        /// <summary>
        /// 参数设置弹窗确定后写入本点位的偏移量拦截阈值（X、Y 各一个，填 0 = 该轴不拦截）。
        /// 任一轴超阈值，该帧在该点位整路不接入计算，见 MainForm.FeedFrameCore。
        /// </summary>
        public void ApplyDialogReject(double rejectX, double rejectY)
        {
            Filter.RejectX = Clamp(rejectX, 0, AppConstants.MaxParameterValue);
            Filter.RejectY = Clamp(rejectY, 0, AppConstants.MaxParameterValue);
        }

        /// <summary>
        /// 参数设置弹窗确定后写入角度补偿通道：发送开关 + 角度自己的不补偿区/系数/偏置/单步限幅/拦截阈值。
        /// 角度参数与 X/Y 出口参数完全独立；改参数不清半批（角度窗口由判定联动自然过滤）。
        /// </summary>
        public void ApplyDialogAngle(bool sendAngle, double deadband, double gain,
                                     double offset, double maxStep, double reject)
        {
            _sendAngleEnabled = sendAngle;
            Filter.AngleDeadband = Clamp(deadband, 0, AppConstants.MaxParameterValue);
            Filter.AngleGain = Clamp(gain, 0.2, 1.0);
            Filter.AngleOffset = Clamp(offset, -AppConstants.MaxParameterValue, AppConstants.MaxParameterValue);
            Filter.AngleMaxStep = Clamp(maxStep, 0, AppConstants.MaxParameterValue);
            Filter.AngleReject = Clamp(reject, 0, AppConstants.MaxParameterValue);
        }

        /// <summary>
        /// 参数设置弹窗确定后写入本点位的补偿方法与该方法的参数（每点位各一份，不再整机共用）。
        /// </summary>
        public void ApplyDialogMethod(CompMethod method, double alpha, double limitRadius)
        {
            if (method != Filter.Method) Filter.Reset();
            Filter.Method = method;
            Filter.SmoothAlpha = Clamp(alpha, 0.1, 1.0);
            Filter.LimitRadius = Clamp(limitRadius, 1, AppConstants.MaxParameterValue);
        }

        /// <summary>本地判定：相机原始值落在 X/Y 范围内才算 OK（基准与范围都是分点位参数）</summary>
        public bool InXyRange(float rawX, float rawY)
        {
            return rawX >= XLower && rawX <= XUpper && rawY >= YLower && rawY <= YUpper;
        }

        /// <summary>参数弹窗确定后写入基准值与判定范围（原始值域），并同步图表公差框</summary>
        public void ApplyDialogRange(double baseOff, double xlo, double xhi, double ylo, double yhi)
        {
            BaseOffset = Clamp(baseOff, -AppConstants.MaxParameterValue, AppConstants.MaxParameterValue);
            if (xlo > xhi) { double t = xlo; xlo = xhi; xhi = t; }
            if (ylo > yhi) { double t = ylo; ylo = yhi; yhi = t; }
            XLower = xlo; XUpper = xhi; YLower = ylo; YUpper = yhi;
            SyncRangeBox();
        }

        /// <summary>把判定范围换算成偏移域（减基准）同步给大图和小图的公差框</summary>
        private void SyncRangeBox()
        {
            double xmin = XLower - BaseOffset, xmax = XUpper - BaseOffset;
            double ymin = YLower - BaseOffset, ymax = YUpper - BaseOffset;
            _big.SetRangeBox(xmin, xmax, ymin, ymax);
            for (int i = 0; i < _small.Length; i++) _small[i].SetRangeBox(xmin, xmax, ymin, ymax);
        }

        public void SetDisplayRange(double v)
        {
            if (v < 0.1) v = 0.1;
            DisplayRange = v;
            _big.DisplayRange = v;
            for (int i = 0; i < _small.Length; i++) _small[i].DisplayRange = v;
        }

        /// <summary>记一个产品：一帧只算一次，两个点位各记各的</summary>
        public void AddCount(bool ok)
        {
            if (ok) OkCount++; else NgCount++;
            RefreshCounts();
        }

        public string DebugCountsText()
        {
            var sb = new System.Text.StringBuilder();
            Label[] ls = { _lblOk, _lblNg, _lblTotal };
            for (int i = 0; i < ls.Length; i++)
            {
                Size need = TextRenderer.MeasureText(ls[i].Text, ls[i].Font);
                sb.Append(ls[i].Text).Append(" w=").Append(ls[i].Width)
                  .Append(" need=").Append(need.Width)
                  .Append(" font=").Append(ls[i].Font.Name).Append('/').Append(ls[i].Font.SizeInPoints)
                  .Append("  ");
            }
            return sb.ToString();
        }

        /// <summary>VC_SHOT 调试用：大图坐标映射快照（临时）</summary>
        public string DebugAxisText()
        {
            return _big.DebugAxisText();
        }

        public void ResetCounts()
        {
            OkCount = 0;
            NgCount = 0;
            RefreshCounts();
        }

        private void RefreshCounts()
        {
            if (_lblOk == null) return;
            _lblOk.Text = "OK: " + OkCount;
            _lblNg.Text = "NG: " + NgCount;
            _lblTotal.Text = "总数: " + TotalCount;
        }

        public void SetChartMode(ChartMode mode)
        {
            int i = (int)mode;
            if (i < 0 || i >= PreviewCount) return;
            _mode = mode;
            _big.Mode = mode;
            _big.HintText = ModeBrief[i];
            for (int k = 0; k < _small.Length; k++) _small[k].Picked = k == i;
        }

        /// <summary>状态头：当前落点、本批补偿（判定圆内/圆外徽标已按需求去掉）</summary>
        public void ShowValues(float x, float y, Point2Df comp, bool hasComp, int pending, int samples,
                               bool suppressed, bool deadband, bool hasData)
        {
            if (!hasData) return;

            _lblXy.Text = "X: " + x.ToString("F3") + "   Y: " + y.ToString("F3");

            if (!hasComp)
                _lblComp.Text = "补偿: 采集中 " + pending + "/" + samples;
            else if (suppressed)
                _lblComp.Text = "补偿: 全越限保持 (" + comp.X.ToString("F3") + ", " + comp.Y.ToString("F3") + ")";
            else if (deadband)
                _lblComp.Text = "补偿: 死区内不修正";
            else
                _lblComp.Text = "补偿: (" + comp.X.ToString("F3") + ", " + comp.Y.ToString("F3") + ")";
        }

        public void ClearAll()
        {
            Data.Clear();
            Filter.Reset();
            ResetCounts();
            _lblXy.Text = "X: -   Y: -";
            _lblComp.Text = "补偿: 采集中";
            _big.Invalidate();
            for (int i = 0; i < _small.Length; i++) _small[i].Invalidate();
        }

        /// <summary>「发送补偿值」被程序改状态（例如通道没连上要退回勾选）</summary>
        public void SetSendCheckedSilently(bool on)
        {
            _sendEnabled = on;
        }

        public void LoadParams(Dictionary<string, string> kv)
        {
            bool save = _loading;
            _loading = true;

            double d;
            int n, c;
            string v;

            if (NumParse.FromDict(kv, Prefix + "显示范围", out d)) SetDisplayRange(Clamp(d, 0.1, AppConstants.MaxParameterValue));

            // 基准值与判定范围：相机原始值减基准才是偏移；OK/NG 按原始值落 X/Y 范围
            if (NumParse.FromDict(kv, Prefix + "基准值", out d)) BaseOffset = Clamp(d, -AppConstants.MaxParameterValue, AppConstants.MaxParameterValue);
            if (NumParse.FromDict(kv, Prefix + "X下限", out d)) XLower = d;
            if (NumParse.FromDict(kv, Prefix + "X上限", out d)) XUpper = d;
            if (NumParse.FromDict(kv, Prefix + "Y下限", out d)) YLower = d;
            if (NumParse.FromDict(kv, Prefix + "Y上限", out d)) YUpper = d;
            if (XLower > XUpper) { double t = XLower; XLower = XUpper; XUpper = t; }
            if (YLower > YUpper) { double t = YLower; YLower = YUpper; YUpper = t; }
            SyncRangeBox();
            if (kv.TryGetValue(Prefix + "采样数量", out v) && int.TryParse(v.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out n))
                Samples = (int)Clamp(n, 2, 20000);

            // 死区按轴拆开（旧版是单值「死区」，读不到新键就沿用它兜底）
            double dbLegacy = 0;
            bool dbHasLegacy = NumParse.FromDict(kv, Prefix + "死区", out dbLegacy);
            Filter.DeadbandX = NumParse.FromDict(kv, Prefix + "死区X", out d) ? Clamp(d, 0, AppConstants.MaxParameterValue)
                             : (dbHasLegacy ? Clamp(dbLegacy, 0, AppConstants.MaxParameterValue) : Filter.DeadbandX);
            Filter.DeadbandY = NumParse.FromDict(kv, Prefix + "死区Y", out d) ? Clamp(d, 0, AppConstants.MaxParameterValue)
                             : (dbHasLegacy ? Clamp(dbLegacy, 0, AppConstants.MaxParameterValue) : Filter.DeadbandY);
            if (NumParse.FromDict(kv, Prefix + "系数X", out d)) Filter.GainX = Clamp(d, 0.2, 1.0);
            if (NumParse.FromDict(kv, Prefix + "系数Y", out d)) Filter.GainY = Clamp(d, 0.2, 1.0);
            if (NumParse.FromDict(kv, Prefix + "偏置X", out d)) Filter.OffsetX = Clamp(d, -AppConstants.MaxParameterValue, AppConstants.MaxParameterValue);
            if (NumParse.FromDict(kv, Prefix + "偏置Y", out d)) Filter.OffsetY = Clamp(d, -AppConstants.MaxParameterValue, AppConstants.MaxParameterValue);
            if (NumParse.FromDict(kv, Prefix + "单步限幅", out d)) Filter.MaxStep = Clamp(d, 0, AppConstants.MaxParameterValue);

            // 偏移量拦截阈值（X、Y 各一个，0 = 该轴不拦截）；旧 ini 只有单值「拦截阈值」就铺给两轴
            double rejLegacy = 0;
            bool rejHasLegacy = NumParse.FromDict(kv, Prefix + "拦截阈值", out rejLegacy);
            Filter.RejectX = NumParse.FromDict(kv, Prefix + "拦截阈值X", out d) ? Clamp(d, 0, AppConstants.MaxParameterValue)
                           : (rejHasLegacy ? Clamp(rejLegacy, 0, AppConstants.MaxParameterValue) : Filter.RejectX);
            Filter.RejectY = NumParse.FromDict(kv, Prefix + "拦截阈值Y", out d) ? Clamp(d, 0, AppConstants.MaxParameterValue)
                           : (rejHasLegacy ? Clamp(rejLegacy, 0, AppConstants.MaxParameterValue) : Filter.RejectY);

            // 角度通道独立参数（不勾「发送角度」时算出来的角度补偿也不下发）
            if (NumParse.FromDict(kv, Prefix + "角度死区", out d)) Filter.AngleDeadband = Clamp(d, 0, AppConstants.MaxParameterValue);
            if (NumParse.FromDict(kv, Prefix + "角度系数", out d)) Filter.AngleGain = Clamp(d, 0.2, 1.0);
            if (NumParse.FromDict(kv, Prefix + "角度偏置", out d)) Filter.AngleOffset = Clamp(d, -AppConstants.MaxParameterValue, AppConstants.MaxParameterValue);
            if (NumParse.FromDict(kv, Prefix + "角度单步", out d)) Filter.AngleMaxStep = Clamp(d, 0, AppConstants.MaxParameterValue);
            if (NumParse.FromDict(kv, Prefix + "角度拦截阈值", out d)) Filter.AngleReject = Clamp(d, 0, AppConstants.MaxParameterValue);

            if (kv.TryGetValue(Prefix + "发送补偿", out v)) _sendEnabled = v == "1";
            if (kv.TryGetValue(Prefix + "方向", out v)) Filter.Invert = _invert = v == "1";
            if (kv.TryGetValue(Prefix + "发送角度", out v)) _sendAngleEnabled = v == "1";

            // 补偿方法与该方法参数：分点位存；旧 ini 只有公共键，MigrateLegacyKeys 已铺成 P1_/P2_ 两份
            int mi;
            if (kv.TryGetValue(Prefix + "补偿方法", out v) && int.TryParse(v.Trim(), out mi)
                && mi >= 0 && mi <= (int)CompMethod.MovingAverage)
                Filter.Method = (CompMethod)mi;

            if (NumParse.FromDict(kv, Prefix + "平滑系数", out d)) Filter.SmoothAlpha = Clamp(d, 0.1, 1.0);
            if (NumParse.FromDict(kv, Prefix + "限幅半径", out d)) Filter.LimitRadius = Clamp(d, 1, AppConstants.MaxParameterValue);

            if (kv.TryGetValue(Prefix + "OK计数", out v) && int.TryParse(v, out c)) OkCount = c;
            if (kv.TryGetValue(Prefix + "NG计数", out v) && int.TryParse(v, out c)) NgCount = c;

            // 图表形式：每点位独立；旧 ini 只有公共键，MigrateLegacyKeys 已铺成两份
            if (kv.TryGetValue(Prefix + "图表形式", out v))
            {
                int cm;
                if (int.TryParse(v.Trim(), out cm) && cm >= 0 && cm < PreviewCount)
                    SetChartMode((ChartMode)cm);
            }

            RefreshCounts();
            _loading = save;
        }

        public void SaveParams(Dictionary<string, string> kv)
        {
            kv[Prefix + "显示范围"] = DisplayRange.ToString("0.###");
            kv[Prefix + "基准值"] = BaseOffset.ToString("0.###");
            kv[Prefix + "X下限"] = XLower.ToString("0.###");
            kv[Prefix + "X上限"] = XUpper.ToString("0.###");
            kv[Prefix + "Y下限"] = YLower.ToString("0.###");
            kv[Prefix + "Y上限"] = YUpper.ToString("0.###");
            kv[Prefix + "采样数量"] = Samples.ToString();
            kv[Prefix + "OK计数"] = OkCount.ToString();
            kv[Prefix + "NG计数"] = NgCount.ToString();

            kv.Remove(Prefix + "死区");                         // 拆分前的单值死区，不再写
            kv[Prefix + "死区X"] = Filter.DeadbandX.ToString("0.###");
            kv[Prefix + "死区Y"] = Filter.DeadbandY.ToString("0.###");
            kv[Prefix + "系数X"] = Filter.GainX.ToString("0.###");
            kv[Prefix + "系数Y"] = Filter.GainY.ToString("0.###");
            kv[Prefix + "偏置X"] = Filter.OffsetX.ToString("0.###");
            kv[Prefix + "偏置Y"] = Filter.OffsetY.ToString("0.###");
            kv[Prefix + "单步限幅"] = Filter.MaxStep.ToString("0.###");
            kv.Remove(Prefix + "拦截阈值");                      // 单值版（刚加过一版），不再写
            kv[Prefix + "拦截阈值X"] = Filter.RejectX.ToString("0.###");
            kv[Prefix + "拦截阈值Y"] = Filter.RejectY.ToString("0.###");
            kv[Prefix + "发送补偿"] = _sendEnabled ? "1" : "0";
            kv[Prefix + "方向"] = _invert ? "1" : "0";
            kv[Prefix + "发送角度"] = _sendAngleEnabled ? "1" : "0";
            kv[Prefix + "角度死区"] = Filter.AngleDeadband.ToString("0.###");
            kv[Prefix + "角度系数"] = Filter.AngleGain.ToString("0.###");
            kv[Prefix + "角度偏置"] = Filter.AngleOffset.ToString("0.###");
            kv[Prefix + "角度单步"] = Filter.AngleMaxStep.ToString("0.###");
            kv[Prefix + "角度拦截阈值"] = Filter.AngleReject.ToString("0.###");

            // 补偿方法与该方法参数（每点位各一份）
            kv[Prefix + "补偿方法"] = ((int)Filter.Method).ToString();
            kv[Prefix + "平滑系数"] = Filter.SmoothAlpha.ToString("0.##");
            kv[Prefix + "限幅半径"] = Filter.LimitRadius.ToString("0.###");

            // 图表形式（每点位各一份，小图点击切换后保存的就是当前值）
            kv[Prefix + "图表形式"] = ((int)_mode).ToString();
        }

        private static double Clamp(double v, double lo, double hi) => MathUtils.Clamp(v, lo, hi);
    }
}
