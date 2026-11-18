using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace VisionClosed
{
    /// <summary>
    /// 一个点位的完整工作区：状态头 + 一张大图 + 六张小图 + 本点位自己的补偿输出参数。
    /// 两个点位各建一个实例，数据缓冲、滤波状态、出口参数互不影响；
    /// 只共用外面的「判定半径 / 显示范围 / 采样数量 / 补偿方法」这几项整机参数。
    /// </summary>
    public class PointPanel : UserControl
    {
        private const int PreviewCount = 6;

        private static readonly string[] SmallCaptions =
        {
            "散点图", "CPK", "距离趋势", "分量柱状", "I-MR 控制图", "分布热力"
        };

        private static readonly ChartMode[] SmallModes =
        {
            ChartMode.Scatter, ChartMode.Cpk, ChartMode.TrendR, ChartMode.Bars, ChartMode.IMR, ChartMode.Heat
        };

        private static readonly string[] ModeBrief =
        {
            "散点图  |  X:Y 分量落点，圆内 OK / 圆外 NG，金圈=本批补偿值，看分布是否居中",
            "CPK  |  X:偏移距离  Y:样本频数，柱高之和 = n，单边 Cpu≥1.33 合格",
            "距离趋势  |  X:帧号  Y:偏移距离，看漂移、突变与超差",
            "分量柱状  |  X:帧号  Y:分量偏移，左 X 右 Y 两根柱看正负 bias",
            "I-MR 控制图  |  X:帧号  Y:上=分量值(I图) 下=移动极差(MR图)，X蓝Y橙，出界即不稳",
            "分布热力  |  X/Y:分量偏移网格，颜色越深落点越密"
        };

        /// <summary>本点位的落点历史，六张图共用一份</summary>
        public readonly OffsetData Data = new OffsetData();

        /// <summary>本点位的补偿计算器，窗口与上次输出各留各的</summary>
        public readonly OffsetFilter Filter = new OffsetFilter();

        /// <summary>配置键前缀，例如 "P1_"</summary>
        public readonly string Prefix;

        /// <summary>面板名，例如「点位 1」</summary>
        public readonly string PointName;

        private readonly OffsetChart _big;
        private readonly OffsetChart[] _small = new OffsetChart[PreviewCount];
        private readonly ToolTip _tip = new ToolTip();

        private readonly Label _lblXy;
        private readonly Label _lblComp;
        private readonly Label _lblJudge;

        private CheckBox _chkSend;
        private TextBox _txtDeadband;
        private TextBox _txtGainX, _txtGainY;
        private TextBox _txtOffX, _txtOffY;
        private TextBox _txtMaxStep;
        private ComboBox _cboDir;

        private ChartMode _mode = ChartMode.Scatter;
        private bool _loading = true;

        /// <summary>本点位任意参数被改动</summary>
        public event EventHandler ParamsChanged;

        /// <summary>「发送补偿值」勾选状态</summary>
        public bool SendEnabled { get { return _chkSend.Checked; } }

        public PointPanel(string pointName, string prefix, Color accent, Color accentLight)
        {
            PointName = pointName;
            Prefix = prefix;

            DoubleBuffered = true;
            BackColor = Color.White;
            Padding = new Padding(0);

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
            _lblJudge = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = "等待",
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Gainsboro,
                ForeColor = Color.White,
                Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold),
                Margin = new Padding(4, 2, 4, 2)
            };

            var header = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                Dock = DockStyle.Fill,
                BackColor = accentLight,
                Margin = new Padding(0)
            };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lblTitle = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = pointName,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = accent,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                Margin = new Padding(8, 0, 4, 0)
            };
            header.Controls.Add(lblTitle, 0, 0);
            header.Controls.Add(_lblXy, 1, 0);
            header.Controls.Add(_lblComp, 2, 0);
            header.Controls.Add(_lblJudge, 3, 0);

            _big = new OffsetChart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Caption = "",
                Compact = false,
                DataSource = Data,
                DisplayRange = 100D,
                Tolerance = 10D,
                Mode = ChartMode.Scatter,
                Margin = new Padding(2, 2, 2, 2)
            };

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
                    Tolerance = 10D,
                    Mode = SmallModes[i],
                    Picked = i == 0,
                    Margin = new Padding(2)
                };
                c.Click += delegate { SetChartMode((ChartMode)idx); };
                _small[i] = c;
                tlpSmall.Controls.Add(c, i, 0);
            }

            TableLayoutPanel tlpParams = BuildParams(accent);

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
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 226F));
            root.Controls.Add(header, 0, 0);
            root.Controls.Add(_big, 0, 1);
            root.Controls.Add(tlpSmall, 0, 2);
            root.Controls.Add(tlpParams, 0, 3);

            Controls.Add(root);
            _big.HintText = ModeBrief[0];
            _loading = false;
        }

        private TableLayoutPanel BuildParams(Color accent)
        {
            var pnlGain = new TableLayoutPanel { ColumnCount = 4, RowCount = 1, Dock = DockStyle.Fill, Margin = new Padding(0) };
            pnlGain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
            pnlGain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlGain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
            pnlGain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlGain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _txtGainX = NumBox("1.000");
            _txtGainY = NumBox("1.000");
            pnlGain.Controls.Add(TagLabel("X"), 0, 0);
            pnlGain.Controls.Add(_txtGainX, 1, 0);
            pnlGain.Controls.Add(TagLabel("Y"), 2, 0);
            pnlGain.Controls.Add(_txtGainY, 3, 0);

            var pnlOffset = new TableLayoutPanel { ColumnCount = 4, RowCount = 1, Dock = DockStyle.Fill, Margin = new Padding(0) };
            pnlOffset.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
            pnlOffset.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlOffset.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
            pnlOffset.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlOffset.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _txtOffX = NumBox("0.000");
            _txtOffY = NumBox("0.000");
            pnlOffset.Controls.Add(TagLabel("X"), 0, 0);
            pnlOffset.Controls.Add(_txtOffX, 1, 0);
            pnlOffset.Controls.Add(TagLabel("Y"), 2, 0);
            pnlOffset.Controls.Add(_txtOffY, 3, 0);

            _txtDeadband = NumBox("0.000");
            _txtMaxStep = NumBox("0.000");
            _cboDir = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(4, 2, 4, 2)
            };
            _cboDir.Items.AddRange(new object[] { "正向（发偏差）", "反向（发修正量）" });
            _cboDir.SelectedIndex = 0;

            _chkSend = new CheckBox
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = "发送补偿值（本点位参与下发）",
                Margin = new Padding(6, 0, 4, 0)
            };

            var tlp = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 7,
                Dock = DockStyle.Fill,
                Margin = new Padding(2)
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));

            var lblOutTitle = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = PointName + " · 补偿输出（只作用于本点位）",
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = accent,
                Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold),
                Margin = new Padding(2, 0, 0, 0)
            };
            tlp.SetColumnSpan(lblOutTitle, 2);
            tlp.SetColumnSpan(_chkSend, 2);
            tlp.Controls.Add(lblOutTitle, 0, 0);
            tlp.Controls.Add(_chkSend, 0, 1);
            tlp.Controls.Add(RowLabel("死区阈值"), 0, 2);
            tlp.Controls.Add(_txtDeadband, 1, 2);
            tlp.Controls.Add(RowLabel("补偿系数 (X/Y)"), 0, 3);
            tlp.Controls.Add(pnlGain, 1, 3);
            tlp.Controls.Add(RowLabel("补偿值 (X/Y)"), 0, 4);
            tlp.Controls.Add(pnlOffset, 1, 4);
            tlp.Controls.Add(RowLabel("单步限幅"), 0, 5);
            tlp.Controls.Add(_txtMaxStep, 1, 5);
            tlp.Controls.Add(RowLabel("输出方向"), 0, 6);
            tlp.Controls.Add(_cboDir, 1, 6);

            TextBox[] boxes = { _txtDeadband, _txtGainX, _txtGainY, _txtOffX, _txtOffY, _txtMaxStep };
            for (int i = 0; i < boxes.Length; i++)
            {
                boxes[i].Leave += OnParamEdited;
                boxes[i].KeyDown += OnParamKeyDown;
            }
            _cboDir.SelectedIndexChanged += OnParamEdited;
            _chkSend.CheckedChanged += OnParamEdited;

            _tip.SetToolTip(_chkSend, "勾选后本点位的补偿值才会写进下发报文；不勾 = 这一路永远发 0（等于只监视不修正），另一路照常下发");
            _tip.SetToolTip(_txtDeadband, "死区（不灵敏区）：本批偏差模长小于它就不做动态修正，本路发 0。0 = 关。用来避免追着噪声来回补");
            _tip.SetToolTip(_txtGainX, "补偿系数 X：偏差 × 系数 得到下发量。0.2~1.0，小于 1 相当于阻尼，抑制过冲；1 = 原样输出");
            _tip.SetToolTip(_txtGainY, "补偿系数 Y：同 X，两轴各自独立");
            _tip.SetToolTip(_txtOffX, "补偿值（附加偏置）X：直接加在算出的补偿值上的固定修正，正负均可，用来消掉标定残留的零点偏差");
            _tip.SetToolTip(_txtOffY, "补偿值（附加偏置）Y：同 X，两轴各自独立");
            _tip.SetToolTip(_txtMaxStep, "单步限幅：一次下发补偿向量的模长上限，超出按等比缩放、方向不变。0 = 不限");
            _tip.SetToolTip(_cboDir, "正向 = 发偏差本身；反向 = 发 −偏差。机械手臂那侧要的是「修正量」而不是「偏差」时选反向");

            return tlp;
        }

        private static Label RowLabel(string text) => new Label
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            Text = text,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(2, 0, 0, 0)
        };

        private static Label TagLabel(string text) => new Label
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            Text = text,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(95, 94, 90),
            Margin = new Padding(0)
        };

        private static TextBox NumBox(string text) => new TextBox
        {
            Dock = DockStyle.Fill,
            Text = text,
            TextAlign = HorizontalAlignment.Center,
            Margin = new Padding(4, 2, 4, 2)
        };

        private void OnParamKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            ApplyParams();
        }

        private void OnParamEdited(object sender, EventArgs e)
        {
            ApplyParams();
        }

        /// <summary>把界面上的数值写进本点位的滤波器</summary>
        public void ApplyParams()
        {
            double d;
            if (TryNum(_txtDeadband, out d)) Filter.Deadband = Clamp(d, 0, 10000);
            if (TryNum(_txtGainX, out d)) Filter.GainX = Clamp(d, 0.2, 1.0);
            if (TryNum(_txtGainY, out d)) Filter.GainY = Clamp(d, 0.2, 1.0);
            if (TryNum(_txtOffX, out d)) Filter.OffsetX = Clamp(d, -10000, 10000);
            if (TryNum(_txtOffY, out d)) Filter.OffsetY = Clamp(d, -10000, 10000);
            if (TryNum(_txtMaxStep, out d)) Filter.MaxStep = Clamp(d, 0, 10000);
            Filter.Invert = _cboDir.SelectedIndex == 1;

            if (_loading) return;
            EventHandler h = ParamsChanged;
            if (h != null) h(this, EventArgs.Empty);
        }

        /// <summary>整机公共参数：补偿方法、方法参数同步到本点位</summary>
        public void ApplyShared(CompMethod method, double smoothAlpha, double limitRadius)
        {
            Filter.Method = method;
            Filter.SmoothAlpha = smoothAlpha;
            Filter.LimitRadius = limitRadius;
        }

        public void SetTolerance(double v)
        {
            _big.Tolerance = v;
            for (int i = 0; i < _small.Length; i++) _small[i].Tolerance = v;
        }

        public void SetDisplayRange(double v)
        {
            _big.DisplayRange = v;
            for (int i = 0; i < _small.Length; i++) _small[i].DisplayRange = v;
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

        public ChartMode ChartMode { get { return _mode; } }

        /// <summary>状态头：当前落点、本批补偿、本地判定（圆内 / 圆外）</summary>
        public void ShowValues(float x, float y, Point2Df comp, bool hasComp, int pending, int samples,
                               bool suppressed, bool deadband, bool inCircle, bool hasData)
        {
            if (!hasData)
            {
                _lblJudge.Text = "无数据";
                _lblJudge.BackColor = Color.Gainsboro;
                return;
            }

            _lblXy.Text = "X: " + x.ToString("F3") + "   Y: " + y.ToString("F3");

            if (!hasComp)
                _lblComp.Text = "补偿: 采集中 " + pending + "/" + samples;
            else if (suppressed)
                _lblComp.Text = "补偿: 全越限保持 (" + comp.x.ToString("F3") + ", " + comp.y.ToString("F3") + ")";
            else if (deadband)
                _lblComp.Text = "补偿: 死区内不修正";
            else
                _lblComp.Text = "补偿: (" + comp.x.ToString("F3") + ", " + comp.y.ToString("F3") + ")";

            _lblJudge.Text = inCircle ? "圆内" : "圆外";
            _lblJudge.BackColor = inCircle ? Color.FromArgb(99, 153, 34) : Color.FromArgb(226, 75, 74);
            _lblJudge.ForeColor = Color.White;
        }

        public void ClearAll()
        {
            Data.Clear();
            Filter.Reset();
            _lblXy.Text = "X: -   Y: -";
            _lblComp.Text = "补偿: 采集中";
            _lblJudge.Text = "等待";
            _lblJudge.BackColor = Color.Gainsboro;
            _big.Invalidate();
            for (int i = 0; i < _small.Length; i++) _small[i].Invalidate();
        }

        public void InvalidateAll()
        {
            _big.Invalidate();
            for (int i = 0; i < _small.Length; i++) _small[i].Invalidate();
        }

        /// <summary>「发送补偿值」被程序改状态（例如通道没连上要退回勾选）</summary>
        public void SetSendCheckedSilently(bool on)
        {
            bool save = _loading;
            _loading = true;
            _chkSend.Checked = on;
            _loading = save;
        }

        public void LoadParams(Dictionary<string, string> kv)
        {
            bool save = _loading;
            _loading = true;

            string v;
            Fill(_txtDeadband, kv, Prefix, "死区");
            Fill(_txtGainX, kv, Prefix, "系数X");
            Fill(_txtGainY, kv, Prefix, "系数Y");
            Fill(_txtOffX, kv, Prefix, "偏置X");
            Fill(_txtOffY, kv, Prefix, "偏置Y");
            Fill(_txtMaxStep, kv, Prefix, "单步限幅");

            if (kv.TryGetValue(Prefix + "发送补偿", out v)) _chkSend.Checked = v == "1";
            if (kv.TryGetValue(Prefix + "方向", out v)) _cboDir.SelectedIndex = v == "1" ? 1 : 0;

            _loading = save;
            ApplyParams();
        }

        public void SaveParams(Dictionary<string, string> kv)
        {
            ApplyParams();
            kv[Prefix + "死区"] = Filter.Deadband.ToString("0.###");
            kv[Prefix + "系数X"] = Filter.GainX.ToString("0.###");
            kv[Prefix + "系数Y"] = Filter.GainY.ToString("0.###");
            kv[Prefix + "偏置X"] = Filter.OffsetX.ToString("0.###");
            kv[Prefix + "偏置Y"] = Filter.OffsetY.ToString("0.###");
            kv[Prefix + "单步限幅"] = Filter.MaxStep.ToString("0.###");
            kv[Prefix + "发送补偿"] = _chkSend.Checked ? "1" : "0";
            kv[Prefix + "方向"] = _cboDir.SelectedIndex == 1 ? "1" : "0";
        }

        private static void Fill(TextBox box, Dictionary<string, string> kv, string prefix, string key)
        {
            string v;
            if (kv.TryGetValue(prefix + key, out v) && v.Length > 0) box.Text = v;
        }

        private static bool TryNum(TextBox box, out double v)
        {
            v = 0;
            if (box == null) return false;
            return double.TryParse(box.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v)
                   && !double.IsNaN(v) && !double.IsInfinity(v);
        }

        private static double Clamp(double v, double lo, double hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }
    }
}
