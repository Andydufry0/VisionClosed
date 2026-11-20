using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace VisionClosed
{
    /// <summary>图表形式</summary>
    public enum ChartMode
    {
        Scatter = 0,    //十字散点 + 判定公差框（X/Y 各自上下限）
        Cpk = 1,        //偏移距离直方图 + 正态拟合 + 过程能力指数（单边规格 USL=等效规格半径）
        TrendR = 2,     //偏移距离随时间 + 容差线
        Bars = 3,       //最近若干帧分量柱
        IMR = 4,        //I-MR 控制图（单值 - 移动极差，SPC 标准）
        Heat = 5        //落点密度热力
    }

    /// <summary>
    /// 偏移图，六种画法共用一份 OffsetData。全部 GDI+ 自绘，不用 MS Chart。
    /// 散点模式照搬 VisionClosed 的 UserControl_OffsetChart：正方形绘图区、每 10 一格虚线、
    /// 金黄十字基准轴、轴内刻度、半透明黄判定公差框、年龄淡化点、均值空心圈。
    /// 同一份数据可以同时喂给左边大图和右边小预览图（Compact = 不画文字）。
    /// </summary>
    public partial class OffsetChart : Control
    {
        // I-MR 控制图监控的分量：0 = X，1 = Y
        private const int ComponentX = 0;
        private const int ComponentY = 1;

        private const int ScatterShown = 20;    //散点只画最近 20 个，和 VisionClosed 一致
        private const int AvgShown = 6;         //散点叠加的补偿点个数（最近 6 批）
        private const int TrendShown = 60;      //趋势画最近 60 帧
        private const int BarShown = 12;        //柱状画最近 12 帧
        private const int CpkBins = 30;         //CPK 直方图最大格数（实际按样本量取 5..30）
        private const int HeatCells = 50;       //热力网格边长（格数），固定 50×50 细粒度
        private const double GridStep = 10.0;   //散点图每 10 一格

        private static readonly Color OkColor = Color.FromArgb(99, 153, 34);
        private static readonly Color NgColor = Color.FromArgb(226, 75, 74);
        private static readonly Color AvgColor = Color.FromArgb(15, 110, 86);
        private static readonly Color BaseColor = Color.FromArgb(240, 180, 0);
        private static readonly Color CircleColor = Color.FromArgb(128, 34, 153, 95);
        private static readonly Color GridColor = Color.FromArgb(205, 205, 205);
        private static readonly Color XColor = Color.FromArgb(24, 95, 165);
        private static readonly Color YColor = Color.FromArgb(186, 117, 23);

        //按年龄预生成的淡化色表，画点直接查表，不建对象
        private static readonly Color[] OkFade = BuildFadePalette(OkColor);
        private static readonly Color[] NgFade = BuildFadePalette(NgColor);
        private static readonly Brush[] OkBrush = BuildBrushes(OkFade);
        private static readonly Brush[] NgBrush = BuildBrushes(NgFade);
        private static readonly Pen[] OkPen = BuildPens(OkFade);
        private static readonly Pen[] NgPen = BuildPens(NgFade);

        private static readonly Pen GridPen = BuildDashPen(GridColor);
        private static readonly Pen GridZeroPen = BuildDashPen(BaseColor);
        private static readonly Pen BorderPen = BuildDashPen(Color.FromArgb(120, 120, 120));
        private static readonly Pen CirclePen = BuildCirclePen();
        private static readonly Pen TolPen = BuildDashPen(Color.FromArgb(34, 153, 95));
        private static readonly Pen XSpecPen = BuildDashPen(XColor);         //分量柱状：X 范围参考线
        private static readonly Pen YSpecPen = BuildDashPen(YColor);         //分量柱状：Y 范围参考线
        private static readonly Pen UslPen = BuildDashPen(NgColor);           //CPK 规格上限线
        private static readonly Brush CpkOkBrush = new SolidBrush(Color.FromArgb(140, OkColor));
        private static readonly Brush CpkNgBrush = new SolidBrush(Color.FromArgb(140, NgColor));
        private static readonly Pen AvgPen = new Pen(AvgColor, 1.6F);
        private static readonly Brush AvgFill = new SolidBrush(Color.White);

        private static readonly Pen OkLinePen = new Pen(OkColor, 1.8F);
        private static readonly Pen NgLinePen = new Pen(NgColor, 1.8F);
        private static readonly Brush XLineBrush = new SolidBrush(XColor);
        private static readonly Brush YLineBrush = new SolidBrush(YColor);
        private static readonly Brush XBarBrush = new SolidBrush(Color.FromArgb(150, XColor));
        private static readonly Brush YBarBrush = new SolidBrush(Color.FromArgb(150, YColor));
        private static readonly Brush TolBandBrush = new SolidBrush(Color.FromArgb(40, 34, 153, 95));
        private static readonly Brush TolFillBrush = new SolidBrush(Color.FromArgb(30, 34, 153, 95));  // 判定范围内填充
        private static readonly Brush NgBandBrush = new SolidBrush(Color.FromArgb(18, NgColor));
        // 文字底板：压在曲线/格线上保证可读。必须在 240 以上，低了（205）红线会透上来变成脏字
        private static readonly Brush HintPlateBrush = new SolidBrush(Color.FromArgb(240, 255, 255, 255));
        private static readonly Brush HintBrush = new SolidBrush(Color.FromArgb(140, 140, 140));
        private static readonly Brush TolTextBrush = new SolidBrush(Color.FromArgb(170, 140, 40));
        private static readonly Pen PickPen = new Pen(Color.FromArgb(240, 180, 0), 2F);
        private static readonly Pen CompPen = new Pen(Color.FromArgb(196, 146, 0), 2F);            //补偿点：最新一批
        private static readonly Pen CompFadePen = new Pen(Color.FromArgb(140, 196, 146, 0), 1F);   //补偿点：历史批次
        private static readonly Brush CompTextBrush = new SolidBrush(Color.FromArgb(150, 110, 0));

        private static readonly Font TickFont = new Font("微软雅黑", 8F, FontStyle.Bold);
        private static readonly Brush TickBrush = new SolidBrush(Color.FromArgb(90, 90, 90));
        private static readonly Font LastFont = new Font("微软雅黑", 8F, FontStyle.Bold);
        private static readonly Font HintFont = new Font("微软雅黑", 8F);
        private static readonly Font CaptionFont = new Font("微软雅黑", 7.5F);
        private static readonly StringFormat TickLeft = MakeTickFormat(StringAlignment.Near);
        private static readonly StringFormat TickCenter = MakeTickFormat(StringAlignment.Center);
        private static readonly StringFormat TickRight = MakeTickFormat(StringAlignment.Far);
        private static readonly double[] TickSteps = { 0.1, 0.2, 0.25, 0.5, 1, 2, 5, 10, 20, 25, 50, 100 };

        private OffsetData _data;
        private readonly int[] _heat = new int[HeatCells * HeatCells];
        private readonly int[] _heatNg = new int[HeatCells * HeatCells];   //每格里的 NG 数，用来按占比着色
        private readonly SolidBrush _heatBrush = new SolidBrush(Color.White);
        private readonly int[] _cpkHist = new int[CpkBins];   //CPK 直方图计数，复用避免每帧分配

        private Bitmap _gridBmp;
        private int _gridSide = -1;
        private double _gridRange = double.NaN;

        private readonly System.Text.StringBuilder _sb = new System.Text.StringBuilder(64);

        private double _tol = 10.0;

        // 判定公差框（偏移域，相机原始值减基准后）：OK/NG 按 X/Y 各自上下限的矩形判
        private double _xmin = double.NaN, _xmax = double.NaN, _ymin = double.NaN, _ymax = double.NaN;
        private double _range = 100.0;
        private ChartMode _mode = ChartMode.Scatter;
        private bool _compact;
        private bool _picked;
        private string _caption = string.Empty;
        private string _hintText = string.Empty;

        private int _plotLeft;
        private int _plotTop;
        private int _plotSide;

        public OffsetChart()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        /// <summary>VC_SHOT 调试用：当前坐标映射与刻度步长快照（临时）</summary>
        internal string DebugAxisText()
        {
            double per = _plotSide / (2.0 * _range);
            double step = PickTickStep(per);
            int ac = _data == null ? 0 : _data.AvgCount;
            double ax = 0, ay = 0;
            if (ac > 0)
            {
                int k = _data.AvgRingOf(0);
                ax = _data.AvgXs[k]; ay = _data.AvgYs[k];
            }
            double cx = _plotLeft + _plotSide * 0.5, cy = _plotTop + _plotSide * 0.5;
            return "mode=" + _mode + " client=" + ClientSize.Width + "x" + ClientSize.Height
                 + " plotLeft=" + _plotLeft + " plotTop=" + _plotTop + " side=" + _plotSide
                 + " range=" + _range.ToString("0.###") + " per=" + per.ToString("0.###")
                 + " tickStep=" + step.ToString("0.##")
                 + " avg#" + ac + "=(" + ax.ToString("0.000") + "," + ay.ToString("0.000") + ")"
                 + " avgPx=(" + (cx + ax * per).ToString("0.#") + "," + (cy - ay * per).ToString("0.#") + ")"
                 + " center=(" + cx.ToString("0.#") + "," + cy.ToString("0.#") + ")";
        }

        /// <summary>数据源，换源时自动解绑旧事件</summary>
        public OffsetData DataSource
        {
            get { return _data; }
            set
            {
                if (ReferenceEquals(_data, value)) return;
                if (_data != null) _data.Changed -= Data_Changed;
                _data = value;
                if (_data != null) _data.Changed += Data_Changed;
                Invalidate();
            }
        }

        /// <summary>
        /// 判定公差框（偏移域）：X ∈ [xmin, xmax]、Y ∈ [ymin, ymax]，减基准后的真实偏移坐标。
        /// 散点图按它画公差框并给点着色；CPK / 距离趋势 / 热力用最远角等效半径 _tol 画规格线。
        /// </summary>
        public void SetRangeBox(double xmin, double xmax, double ymin, double ymax)
        {
            if (xmin == _xmin && xmax == _xmax && ymin == _ymin && ymax == _ymax) return;
            _xmin = xmin; _xmax = xmax; _ymin = ymin; _ymax = ymax;
            // 等效规格半径 = 公差框最远角的模长：CPK / 距离趋势 / 分量柱状 / 热力的规格线跟随判定范围，
            // 不再有独立的「判定半径」参数（2026-11-18 判定改用基准值 + X/Y 范围后删）
            double xf = Math.Max(Math.Abs(xmin), Math.Abs(xmax));
            double yf = Math.Max(Math.Abs(ymin), Math.Abs(ymax));
            _tol = Math.Sqrt(xf * xf + yf * yf);
            Invalidate();
        }

        /// <summary>散点图判定（偏移域）：在公差框内算 OK</summary>
        private bool InBox(double dx, double dy)
        {
            if (double.IsNaN(_xmin) || double.IsNaN(_ymin))
                return (dx * dx + dy * dy) <= _tol * _tol;
            return dx >= _xmin && dx <= _xmax && dy >= _ymin && dy <= _ymax;
        }


        /// <summary>显示范围（±），默认 100</summary>
        public double DisplayRange
        {
            get { return _range; }
            set
            {
                //下限 0.1：实际偏移量小时（0.x 量级）坐标轴刻度才能到 0.1 级
                double v = value < 0.1 ? 0.1 : value;
                if (Math.Abs(v - _range) < 1e-9) return;
                _range = v;
                Invalidate();
            }
        }

        /// <summary>当前这种画法</summary>
        public ChartMode Mode
        {
            get { return _mode; }
            set
            {
                if (_mode == value) return;
                _mode = value;
                Invalidate();
            }
        }

        /// <summary>小预览图：不画刻度、图例、说明这些细字</summary>
        public bool Compact
        {
            get { return _compact; }
            set
            {
                if (_compact == value) return;
                _compact = value;
                Invalidate();
            }
        }

        /// <summary>被选中的小图：描一圈金边</summary>
        public bool Picked
        {
            get { return _picked; }
            set
            {
                if (_picked == value) return;
                _picked = value;
                Invalidate();
            }
        }

        /// <summary>小图左下角的名称</summary>
        public string Caption
        {
            get { return _caption; }
            set { _caption = value == null ? string.Empty : value; Invalidate(); }
        }

        /// <summary>大图顶部的一行图表简介（Compact 不画）</summary>
        public string HintText
        {
            get { return _hintText; }
            set { _hintText = value == null ? string.Empty : value; Invalidate(); }
        }

        //跨线程投递用的委托缓存，避免每帧 new
        private Action _invalCached;

        private void Data_Changed(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                if (_invalCached == null) _invalCached = Invalidate;
                BeginInvoke(_invalCached);
                return;
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);

            if (ClientSize.Width < 60 || ClientSize.Height < 60) return;

            switch (_mode)
            {
                case ChartMode.Cpk: DrawCpkMode(g); break;
                case ChartMode.TrendR: DrawTrendRMode(g); break;
                case ChartMode.Bars: DrawBarsMode(g); break;
                case ChartMode.IMR: DrawIMRMode(g); break;
                case ChartMode.Heat: DrawHeatMode(g); break;
                default: DrawScatterMode(g); break;
            }

            if (_compact && _caption.Length > 0) DrawCaption(g);
            if (!_compact && _hintText.Length > 0) DrawHintTop(g);

            if (_picked)
            {
                Rectangle r = new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
                g.DrawRectangle(PickPen, r);
            }
        }

        /// <summary>大图顶部一行简介。下移到顶端刻度（Y=100 画在 top+1..top+17）下方并垫白底片，
        /// 否则「100」会和简介第一个字叠在一起</summary>
        private void DrawHintTop(Graphics g)
        {
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            float w = g.MeasureString(_hintText, HintFont).Width;
            float y = Math.Max(20, _plotTop + 20);
            g.FillRectangle(HintPlateBrush, 6, y - 1, w + 10, HintFont.Height + 4);
            g.DrawString(_hintText, HintFont, HintBrush,
                         new RectangleF(8, y, ClientSize.Width - 16, 22), TickLeft);
        }

        private void DrawCaption(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.None;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float w = g.MeasureString(_caption, CaptionFont).Width;
            float h = CaptionFont.Height + 2;
            float y = ClientSize.Height - h - 2;
            g.FillRectangle(HintPlateBrush, 2, y, w + 8, h);
            g.DrawString(_caption, CaptionFont, TickBrush, 6, y + 1);
        }

        // ───────────── 散点图 ─────────────

        private void DrawScatterMode(Graphics g)
        {
            int side = Math.Min(ClientSize.Width, ClientSize.Height) - 2;
            if (side < 40) return;
            side -= (side % 2);   //偶数边长，中心点落在整像素上

            _plotSide = side;
            _plotLeft = (ClientSize.Width - side) / 2;   //大小图都水平居中，窗口拉宽时两侧留白对称
            _plotTop = (ClientSize.Height - side) / 2;  //上下顶满；高度有富余时居中

            DrawGrid(g);
            g.DrawRectangle(BorderPen, _plotLeft, _plotTop, _plotSide - 1, _plotSide - 1);
            DrawScatterPoints(g);
            if (!_compact) DrawTicks(g);
        }

        /// <summary>分格网：横竖各一条虚线，缓存成位图，只在边长/量程变化时重建</summary>
        private void DrawGrid(Graphics g)
        {
            if (_gridBmp == null || _gridSide != _plotSide || _gridRange != _range)
            {
                Bitmap old = _gridBmp;
                _gridBmp = BuildGridBitmap(_plotSide, _range);
                _gridSide = _plotSide;
                _gridRange = _range;
                if (old != null) old.Dispose();
            }
            g.DrawImageUnscaled(_gridBmp, _plotLeft, _plotTop);
        }

        private static Bitmap BuildGridBitmap(int side, double range)
        {
            Bitmap bmp = new Bitmap(side, side, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.None;      //1px 线不抗锯齿才锐利
                g.PixelOffsetMode = PixelOffsetMode.Half;

                double per = side / (2.0 * range);
                int n = (int)Math.Round(range / GridStep);

                for (int i = -n; i <= n; i++)
                {
                    if (i == 0) continue;                  //0 交给金黄线
                    int p = (int)Math.Round(per * (range + i * GridStep));
                    if (p <= 0 || p >= side - 1) continue;
                    g.DrawLine(GridPen, p, 0, p, side - 1);
                    g.DrawLine(GridPen, 0, p, side - 1, p);
                }

                int c = (int)Math.Round(per * range);
                if (c > 0 && c < side - 1)
                {
                    g.DrawLine(GridZeroPen, c, 0, c, side - 1);
                    g.DrawLine(GridZeroPen, 0, c, side - 1, c);
                }
            }
            return bmp;
        }

        /// <summary>刻度数字画在绘图区内部，和 VisionClosed 一致</summary>
        private void DrawTicks(Graphics g) => DrawSquareTicks(g, _plotLeft, _plotTop, _plotSide);

        /// <summary>
        /// 正方形绘图区的 X / Y 刻度：底边一行 X 值、左边一列 Y 值。
        /// 散点图、极坐标、热力图共用这一套，三个模式的坐标读数才对得上。
        /// </summary>
        private void DrawSquareTicks(Graphics g, int left, int top, int side)
        {
            int right = left + side, bottom = top + side;

            double per = side / (2.0 * _range);
            double step = PickTickStep(per);
            int n = (int)Math.Round(_range / step);
            if (n < 1) n = 1;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int yX = bottom - 18;
            for (int i = 0; i <= n * 2; i++)
            {
                double v = -_range + i * step;
                _sb.Length = 0;
                //步长小于 1 时刻度带小数（0.1 级量程），标签不能再取整
                _sb.Append(v.ToString(step < 1 ? "0.##" : "0.#"));
                string s = _sb.ToString();
                bool zero = Math.Abs(v) < 1e-6;

                //端点与 Y 列用 60 宽的盒：42 装不下「-100」四个字符，GDI+ 会把最后一个 0 修剪掉
                int px = left + (int)Math.Round(per * (_range + v));
                if (i == 0) Txt(g, s, left + 2, yX, 60, TickLeft);
                else if (i == n * 2) Txt(g, s, right - 62, yX, 60, TickRight);
                else Txt(g, s, px - 21 - (zero ? 9 : 0), yX, 42, TickCenter);

                if (i == n * 2) Txt(g, s, left + 3, top + 1, 60, TickLeft);
                else if (i > 0)
                {
                    int py = top + (int)Math.Round(per * (_range - v));
                    Txt(g, s, left + 3, py - 9 - (zero ? 9 : 0), 60, TickLeft);
                }
            }
        }

        /// <summary>
        /// 判定公差框（矩形：X/Y 各自上下限，减基准后的偏移域） + 渐隐轨迹 + 点 + 补偿点（金圈） + 最新点标注。
        /// 超出显示范围的点钳到绘图区边缘，并在右上角标出界点数 ——
        /// 既不让点压到刻度标签上，也不让「看不见就当没有」。
        /// </summary>
        private void DrawScatterPoints(Graphics g)
        {
            int side = _plotSide;
            double per = side / (2.0 * _range);
            double cx = _plotLeft + side * 0.5;
            double cy = _plotTop + side * 0.5;
            int left = _plotLeft, top = _plotTop;
            int right = _plotLeft + side - 1, bottom = _plotTop + side - 1;

            SmoothingMode oldSm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            //判定公差框（矩形：X/Y 各自上下限，即基准值 + X/Y 范围换算到偏移域）
            double xmin = double.IsNaN(_xmin) ? -_tol : _xmin;
            double xmax = double.IsNaN(_xmax) ? _tol : _xmax;
            double ymin = double.IsNaN(_ymin) ? -_tol : _ymin;
            double ymax = double.IsNaN(_ymax) ? _tol : _ymax;
            int bxL = (int)Math.Round(cx + xmin * per);
            int bxR = (int)Math.Round(cx + xmax * per);
            int byT = (int)Math.Round(cy - ymax * per);
            int byB = (int)Math.Round(cy - ymin * per);
            if (bxR > bxL && byB > byT)
            {
                g.FillRectangle(TolFillBrush, bxL, byT, bxR - bxL, byB - byT);
                g.DrawRectangle(CirclePen, bxL, byT, bxR - bxL, byB - byT);
            }

            int total = _data == null ? 0 : _data.Count;
            int n = total < ScatterShown ? total : ScatterShown;
            int frame = _data == null ? 0 : _data.Frame;
            int outside = 0;

            int prevX = 0, prevY = 0;
            bool hasPrev = false;
            int lastX = 0, lastY = 0;
            bool lastOk = true;

            for (int i = 0; i < n; i++)
            {
                int k = _data.RingOf(n - 1 - i);   //从最老画到最新
                double dx = _data.Xs[k], dy = _data.Ys[k];

                double px = cx + dx * per;
                double py = cy - dy * per;
                if (px < left || px > right || py < top || py > bottom) outside++;
                int x = (int)Math.Round(Clamp(px, left, right));
                int y = (int)Math.Round(Clamp(py, top, bottom));

                int age = frame - _data.Born[k];
                if (age < 0) age = 0;
                else if (age > MaxAge) age = MaxAge;
                bool ok = InBox(dx, dy);

                if (hasPrev) g.DrawLine(ok ? OkPen[age] : NgPen[age], prevX, prevY, x, y);
                prevX = x; prevY = y; hasPrev = true;

                float d = age == 0 ? 9F : 6F;
                g.FillEllipse(ok ? OkBrush[age] : NgBrush[age], x - d * 0.5F, y - d * 0.5F, d, d);

                lastX = x; lastY = y; lastOk = ok;
            }

            //补偿点：金圈落在图上的位置就是本批实际要下发的补偿值
            DrawCompPoints(g, cx, cy, per, left, top, right, bottom);

            g.SmoothingMode = SmoothingMode.None;
            if (_compact) { g.SmoothingMode = oldSm; return; }

            //最新点标注
            if (n > 0)
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                _sb.Length = 0;
                _sb.Append("最新 #").Append(frame);
                float tx = lastX + 8F;
                float ty = lastY - 20F;
                if (tx > right - 48) tx = right - 48;
                if (ty < top) ty = top;
                g.DrawString(_sb.ToString(), LastFont, lastOk ? OkBrush[0] : NgBrush[0], tx, ty);
            }

            //出界点数：钳边之后必须告诉操作工「还有多少点在图外」。
            //宽度按文字实测，右缘贴绘图区内侧；数字多也不会被截断（之前写死 60px 会截成「…界 2」）
            if (outside > 0)
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                _sb.Length = 0;
                _sb.Append("出界 ").Append(outside).Append(" 点");
                string txt = _sb.ToString();
                SizeF tsz = g.MeasureString(txt, CaptionFont);
                float lx = right - 2 - tsz.Width;
                if (lx < left + 2) lx = left + 2;
                g.DrawString(txt, CaptionFont, NgBrush[0], lx, top + 2);
            }

            g.SmoothingMode = oldSm;
        }

        /// <summary>
        /// 叠加补偿点（最近 AvgShown 批）：金圈空心，最新一批加十字准线并标注数值。
        /// 之前这套数据只存不画，操作工看不到补偿到底落在哪，等于闭环没法目视确认。
        /// </summary>
        private void DrawCompPoints(Graphics g, double cx, double cy, double per,
                                    int left, int top, int right, int bottom)
        {
            if (_data == null) return;
            int ac = _data.AvgCount;
            if (ac <= 0) return;

            int shown = ac < AvgShown ? ac : AvgShown;
            float nx = 0, ny = 0;
            for (int i = shown - 1; i >= 0; i--)     //先画老的，最新的压在最上面
            {
                int k = _data.AvgRingOf(i);
                double ax = _data.AvgXs[k], ay = _data.AvgYs[k];
                float x = (float)Clamp(cx + ax * per, left + 2, right - 2);
                float y = (float)Clamp(cy - ay * per, top + 2, bottom - 2);

                bool newest = i == 0;
                float rad = newest ? 6F : 3F;
                g.DrawEllipse(newest ? CompPen : CompFadePen, x - rad, y - rad, rad * 2F, rad * 2F);
                if (newest) { nx = x; ny = y; }
            }

            //十字准线，值和点分得清
            g.DrawLine(CompPen, nx - 11F, ny, nx - 6F, ny);
            g.DrawLine(CompPen, nx + 6F, ny, nx + 11F, ny);
            g.DrawLine(CompPen, nx, ny - 11F, nx, ny - 6F);
            g.DrawLine(CompPen, nx, ny + 6F, nx, ny + 11F);

            if (_compact) return;

            int kNew = _data.AvgRingOf(0);
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            _sb.Length = 0;
            _sb.Append("补偿 (")
               .Append(_data.AvgXs[kNew].ToString("0.00")).Append(", ")
               .Append(_data.AvgYs[kNew].ToString("0.00")).Append(")");
            string label = _sb.ToString();
            float w = g.MeasureString(label, CaptionFont).Width;
            float tx = nx + 13F;
            float ty = ny + 4F;
            if (tx + w > right - 2) tx = nx - 13F - w;
            if (tx < left + 2) tx = left + 2;
            if (ty > bottom - 16) ty = bottom - 16;
            if (ty < top + 2) ty = top + 2;
            // 白底片：补偿标签常压在轨迹线上，不打底看不清
            g.FillRectangle(HintPlateBrush, tx - 2, ty - 1, w + 4, CaptionFont.Height + 2);
            g.DrawString(label, CaptionFont, CompTextBrush, tx, ty);
        }

        private static double Clamp(double v, double lo, double hi)
        {
            return v < lo ? lo : (v > hi ? hi : v);
        }

        /// <summary>淡化表的最大年龄下标（= 散点显示窗口长度）</summary>
        private const int MaxAge = ScatterShown;

        private double PickTickStep(double per)
        {
            //48 = 刻度标签盒宽 42 + 间隙 6。34 的旧阈值会让相邻标签叠字（-100/-90 挤成 -1090）
            for (int i = 0; i < TickSteps.Length; i++)
            {
                double s = TickSteps[i];
                if (s > _range) break;
                if (Math.Abs(_range / s - Math.Round(_range / s)) > 1e-6) continue;
                if (s * per >= 48) return s;
            }
            return _range;
        }

        private static void Txt(Graphics g, string s, int x, int y, int w, StringFormat sf)
        {
            g.DrawString(s, TickFont, TickBrush, new RectangleF(x, y, w, 16), sf);
        }

        private static StringFormat MakeTickFormat(StringAlignment align)
        {
            StringFormat sf = new StringFormat();
            sf.Alignment = align;
            sf.LineAlignment = StringAlignment.Center;
            sf.FormatFlags = StringFormatFlags.NoWrap;
            return sf;
        }

        private static Color[] BuildFadePalette(Color c)
        {
            Color[] arr = new Color[MaxAge + 1];
            for (int i = 0; i <= MaxAge; i++)
            {
                double t = (double)i / MaxAge * 0.85;
                arr[i] = Color.FromArgb(
                    (int)Math.Round(c.R + (255 - c.R) * t),
                    (int)Math.Round(c.G + (255 - c.G) * t),
                    (int)Math.Round(c.B + (255 - c.B) * t));
            }
            return arr;
        }

        private static Brush[] BuildBrushes(Color[] palette)
        {
            Brush[] arr = new Brush[palette.Length];
            for (int i = 0; i < palette.Length; i++) arr[i] = new SolidBrush(palette[i]);
            return arr;
        }

        private static Pen[] BuildPens(Color[] palette)
        {
            Pen[] arr = new Pen[palette.Length];
            for (int i = 0; i < palette.Length; i++) arr[i] = new Pen(palette[i], 1F);
            return arr;
        }

        private static Pen BuildCirclePen()
        {
            Pen p = new Pen(CircleColor, 2F);
            p.DashStyle = DashStyle.Dash;
            return p;
        }

        private static Pen BuildDashPen(Color c)
        {
            Pen p = new Pen(c, 1F);
            p.DashStyle = DashStyle.Custom;
            p.DashPattern = new float[] { 3F, 3F };
            p.Alignment = PenAlignment.Center;
            return p;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_data != null) _data.Changed -= Data_Changed;
                if (_gridBmp != null)
                {
                    _gridBmp.Dispose();
                    _gridBmp = null;
                }
                _heatBrush.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
