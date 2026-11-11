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
        Scatter = 0,    //十字散点 + 判定圆（与 VisionClosed 一致）
        Cpk = 1,        //偏移距离直方图 + 正态拟合 + 过程能力指数（单边规格 USL=判定半径）
        TrendR = 2,     //偏移距离随时间 + 容差线
        Bars = 3,       //最近若干帧分量柱
        IMR = 4,        //I-MR 控制图（单值 - 移动极差，SPC 标准）
        Heat = 5        //落点密度热力
    }

    /// <summary>
    /// 偏移图，六种画法共用一份 OffsetData。全部 GDI+ 自绘，不用 MS Chart。
    /// 散点模式照搬 VisionClosed 的 UserControl_OffsetChart：正方形绘图区、每 10 一格虚线、
    /// 金黄十字基准轴、轴内刻度、半透明黄判定圆、年龄淡化点、均值空心圈。
    /// 同一份数据可以同时喂给左边大图和右边小预览图（Compact = 不画文字）。
    /// </summary>
    public partial class OffsetChart : Control
    {
        private const int ScatterShown = 20;    //散点只画最近 20 个，和 VisionClosed 一致
        private const int TrendShown = 60;      //趋势画最近 60 帧
        private const int BarShown = 12;        //柱状画最近 12 帧
        private const int CpkBins = 20;         //CPK 直方图格数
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
        private static readonly Brush HintPlateBrush = new SolidBrush(Color.FromArgb(205, 255, 255, 255));
        private static readonly Brush HintBrush = new SolidBrush(Color.FromArgb(140, 140, 140));
        private static readonly Brush TolTextBrush = new SolidBrush(Color.FromArgb(170, 140, 40));
        private static readonly Pen PickPen = new Pen(Color.FromArgb(240, 180, 0), 2F);

        private static readonly Font TickFont = new Font("微软雅黑", 8F, FontStyle.Bold);
        private static readonly Brush TickBrush = new SolidBrush(Color.FromArgb(90, 90, 90));
        private static readonly Font LastFont = new Font("微软雅黑", 8F, FontStyle.Bold);
        private static readonly Font HintFont = new Font("微软雅黑", 8F);
        private static readonly Font CaptionFont = new Font("微软雅黑", 7.5F);
        private static readonly StringFormat TickLeft = MakeTickFormat(StringAlignment.Near);
        private static readonly StringFormat TickCenter = MakeTickFormat(StringAlignment.Center);
        private static readonly StringFormat TickRight = MakeTickFormat(StringAlignment.Far);
        private static readonly double[] TickSteps = { 10, 20, 25, 50, 100 };

        private OffsetData _data;
        private readonly int[] _heat = new int[HeatCells * HeatCells];
        private readonly SolidBrush _heatBrush = new SolidBrush(Color.White);
        private readonly int[] _cpkHist = new int[CpkBins];   //CPK 直方图计数，复用避免每帧分配

        private Bitmap _gridBmp;
        private int _gridSide = -1;
        private double _gridRange = double.NaN;

        private readonly System.Text.StringBuilder _sb = new System.Text.StringBuilder(64);

        private double _tol = 10.0;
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
            _heat = new int[HeatCells * HeatCells];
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

        /// <summary>判定半径（数据单位），到中心距离 ≤ 它判 OK</summary>
        public double Tolerance
        {
            get { return _tol; }
            set
            {
                double v = value <= 0 ? 10 : value;
                if (Math.Abs(v - _tol) < 1e-9) return;
                _tol = v;
                Invalidate();
            }
        }

        /// <summary>显示范围（±），默认 100</summary>
        public double DisplayRange
        {
            get { return _range; }
            set
            {
                double v = value < 10 ? 10 : value;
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

        /// <summary>大图顶部一行简介，画在绘图区上方的空白带里，不压住图</summary>
        private void DrawHintTop(Graphics g)
        {
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.DrawString(_hintText, HintFont, HintBrush,
                         new RectangleF(8, 3, ClientSize.Width - 16, 22), TickLeft);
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
            _plotLeft = _compact ? (ClientSize.Width - side) / 2 : 1;   //小图居中，大图贴左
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
                _sb.Append(((int)Math.Round(v)).ToString());
                string s = _sb.ToString();
                bool zero = Math.Abs(v) < 1e-6;

                int px = left + (int)Math.Round(per * (_range + v));
                if (i == 0) Txt(g, s, left + 2, yX, 42, TickLeft);
                else if (i == n * 2) Txt(g, s, right - 44, yX, 42, TickRight);
                else Txt(g, s, px - 21 - (zero ? 9 : 0), yX, 42, TickCenter);

                if (i == n * 2) Txt(g, s, left + 3, top + 1, 42, TickLeft);
                else if (i > 0)
                {
                    int py = top + (int)Math.Round(per * (_range - v));
                    Txt(g, s, left + 3, py - 9 - (zero ? 9 : 0), 42, TickLeft);
                }
            }
        }

        /// <summary>判定圆 + 渐隐轨迹 + 点 + 均值空心圈 + 最新点标注</summary>
        private void DrawScatterPoints(Graphics g)
        {
            int side = _plotSide;
            double per = side / (2.0 * _range);
            double cx = _plotLeft + side * 0.5;
            double cy = _plotTop + side * 0.5;
            double tol2 = _tol * _tol;

            SmoothingMode oldSm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            //判定圆填充
            int r = (int)Math.Round(_tol * per);
            if (r > 0)
            {
                g.FillEllipse(TolFillBrush, (float)(cx - r), (float)(cy - r), r * 2F, r * 2F);
                g.DrawEllipse(CirclePen, (float)(cx - r), (float)(cy - r), r * 2F, r * 2F);
            }

            int total = _data == null ? 0 : _data.Count;
            int n = total < ScatterShown ? total : ScatterShown;
            int frame = _data == null ? 0 : _data.Frame;

            int prevX = 0, prevY = 0;
            bool hasPrev = false;
            int lastX = 0, lastY = 0;
            bool lastOk = true;

            for (int i = 0; i < n; i++)
            {
                int k = _data.RingOf(n - 1 - i);   //从最老画到最新
                double dx = _data.Xs[k], dy = _data.Ys[k];
                int x = (int)Math.Round(cx + dx * per);
                int y = (int)Math.Round(cy - dy * per);

                int age = frame - _data.Born[k];
                if (age < 0) age = 0;
                else if (age > MaxAge) age = MaxAge;
                bool ok = (dx * dx + dy * dy) <= tol2;

                if (hasPrev) g.DrawLine(ok ? OkPen[age] : NgPen[age], prevX, prevY, x, y);
                prevX = x; prevY = y; hasPrev = true;

                float d = age == 0 ? 9F : 6F;
                g.FillEllipse(ok ? OkBrush[age] : NgBrush[age], x - d * 0.5F, y - d * 0.5F, d, d);

                lastX = x; lastY = y; lastOk = ok;
            }

            //最新点标注
            if (n > 0 && !_compact)
            {
                _sb.Length = 0;
                _sb.Append("最新 #").Append(frame);
                float tx = lastX + 8F;
                float ty = lastY - 20F;
                if (tx > _plotLeft + side - 48) tx = _plotLeft + side - 48;
                if (ty < _plotTop) ty = _plotTop;
                g.DrawString(_sb.ToString(), LastFont, lastOk ? OkBrush[0] : NgBrush[0], tx, ty);
            }

            g.SmoothingMode = oldSm;
        }

        /// <summary>淡化表的最大年龄下标（= 散点显示窗口长度）</summary>
        private const int MaxAge = ScatterShown;

        private double PickTickStep(double per)
        {
            for (int i = 0; i < TickSteps.Length; i++)
            {
                double s = TickSteps[i];
                if (s > _range) break;
                if (Math.Abs(_range / s - Math.Round(_range / s)) > 1e-6) continue;
                if (s * per >= 34) return s;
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
