using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace RRD_Vision._1._0
{
    /// <summary>图表模式：趋势折线 / X-Y 公差散点</summary>
    public enum OffsetChartMode { Trend, Scatter }

    /// <summary>
    /// 偏移监控图表（只做显示，不参与判定）。
    /// Trend 模式：上下分面——上图画 X 偏移、下图画 Y 偏移，各自纵轴 ±100、绿色合格带（±公差），
    ///             最近 20 个点滚动，超差的数据点标记变红；当前值/均值显示在右上角悬浮标签。
    /// Scatter 模式：X-Y 偏移散点（两轴 ±100，绘图区强制正方形）。
    ///             中心是 (0,0)，画横竖两条贯通虚线 + 一个半径 = Tolerance 的黄色虚线判定圆，
    ///             圆内 OK（绿点）、圆外 NG（红点）。点的颜色按自身年龄淡化：最新一帧最实，
    ///             之后逐帧变淡，最多保留 20 个点，更旧的被滑窗淘汰。
    ///             另用空心标记叠加每 5 帧的均值点。
    ///             时间顺序用「渐隐轨迹」表达：20 个点按到达顺序连成轨迹线，越旧越淡、越新越实，
    ///             最新点放大并标注帧号；不做 1~20 滚动重编号（每帧全体跳号，页面会闪）。
    ///             数据层不用 Series/Annotation：环形缓冲存原始数值，全部在 Chart_PostPaint 里
    ///             用 GDI+ 直接画（圆、轨迹、点、均值圈、帧号），Chart 只负责网格和两条中心虚线。
    /// 数据由 Form1.OnWorkThreadSignal 的 out_XY / offset_XY 信号喂入。
    /// 轴范围固定，工具失败帧（如 Y=±61/-598）裁剪到边缘并标红，不撑爆坐标轴。
    /// </summary>
    public class UserControl_OffsetChart : UserControl
    {
        private const int MaxPoints = 20;      // 散点/趋势滚动窗口：最多显示 20 个点
        private const int MaxAvgPoints = 10;   // 散点均值标记上限（1/5 输出率，20 点窗口内约 4 个）
        private const int LabelIntervalMs = 200;  // 右侧数值文字刷新节流（5Hz 足够看，省 CPU 和 GC）
        private const double GridStep = 10.0;     // 网格分格：每 10 一格（±100 就是 20 格）

        //判定状态，用整数代替字符串比较（每帧都要判断，别拼字符串）
        private const int StWait = 0;
        private const int StOk = 1;
        private const int StNg = 2;
        private const int StOob = 3;

        private static readonly Color OkColor = Color.FromArgb(99, 153, 34);
        private static readonly Color NgColor = Color.FromArgb(226, 75, 74);
        private static readonly Color XColor = Color.FromArgb(24, 95, 165);
        private static readonly Color YColor = Color.FromArgb(186, 117, 23);
        private static readonly Color AvgColor = Color.FromArgb(15, 110, 86);
        private static readonly Color BaseColor = Color.FromArgb(240, 180, 0);      // 中心基准虚线（金黄，白底可辨）
        private static readonly Color CircleColor = Color.FromArgb(128, 235, 170, 0);   // 判定圆：半透明黄色虚线（A=128 ≈ 50%）
        private static readonly Color GridColor = Color.FromArgb(205, 205, 205);   // 分格虚线（白底能看清但不抢眼）
        private static readonly Color BandColor = Color.FromArgb(226, 240, 217);   // 合格带填充（浅绿）
        private static readonly Color BandEdge = Color.FromArgb(151, 196, 89);     // 合格带边界

        //按"年龄"预生成的淡化调色板：下标 = 年龄（0=最新，MaxPoints=最旧），一次算好，每帧只查表
        private static readonly Color[] OkFade = BuildFadePalette(OkColor);
        private static readonly Color[] NgFade = BuildFadePalette(NgColor);
        //按年龄预生成的画刷/画笔：画点和轨迹直接从表里取，不建 DataPoint、不碰 Chart 的 Series
        private static readonly Brush[] OkBrush = BuildBrushes(OkFade);
        private static readonly Brush[] NgBrush = BuildBrushes(NgFade);
        private static readonly Pen[] OkPen = BuildPens(OkFade);
        private static readonly Pen[] NgPen = BuildPens(NgFade);
        private static readonly Pen CirclePen = BuildCirclePen();          // 半透明黄色虚线
        private static readonly Pen AvgPen = new Pen(AvgColor, 1.6F);      // 5 帧均值空心圈
        private static readonly Brush AvgFill = new SolidBrush(Color.White);
        //分格虚线笔：DashPattern 3 实 3 空，1px 下肉眼明确是虚线（MS Chart 自带的 Dash 太细，浅色下看不见）
        private static readonly Pen GridPen = BuildDashPen(GridColor);
        private static readonly Pen GridZeroPen = BuildDashPen(BaseColor); // 0 轴那一条用金黄

        private readonly OffsetChartMode _mode;
        private Chart _chart;
        private ChartArea _areaX;
        private ChartArea _areaY;
        private Label _lblInfo;
        private Action<string, Color> _infoSink;   //外部信息栏（设计器里拖的 Label）

        private Series _sx;
        private Series _sy;

        //散点数据自己拿环形缓冲存：只存数据坐标 + 出生帧，画的时候按年龄查色表。
        //不用 Series/DataPoint —— 每帧改 20 个点的颜色会触发几十次 Chart 内部 Invalidate，
        //而且 MS Chart 渲染 marker 比自己 FillEllipse 慢得多。
        private readonly double[] _pxs = new double[MaxPoints];
        private readonly double[] _pys = new double[MaxPoints];
        private readonly int[] _pborn = new int[MaxPoints];
        private int _pCount;
        private int _pHead;

        private readonly double[] _axs = new double[MaxAvgPoints];
        private readonly double[] _ays = new double[MaxAvgPoints];
        private int _aCount;
        private int _aHead;

        //刻度数字（PostPaint 里自己画）：字体、画刷、对齐格式都建一次复用。
        //不用 TextRenderer —— 它每次调用都要 GetHdc/ReleaseHdc，25fps 下 9 个数字光抢 HDC
        //就要几毫秒；Graphics.DrawString 用缓存画刷，整批不到 1ms。
        private static readonly Font TickFont = new Font("宋体", 8F, FontStyle.Bold);
        private static readonly Color TickColor = Color.FromArgb(105, 105, 105);
        private static readonly Brush TickBrush = new SolidBrush(TickColor);
        private static readonly StringFormat TickLeft = MakeTickFormat(StringAlignment.Near);
        private static readonly StringFormat TickCenter = MakeTickFormat(StringAlignment.Center);
        private static readonly StringFormat TickRight = MakeTickFormat(StringAlignment.Far);
        private static readonly Font LastFont = new Font("宋体", 8F, FontStyle.Bold);   //最新点标注

        //标尺数字候选间隔。只列能整除常用量程的值，端点数字才落得准。
        private static readonly double[] TickSteps = { 10, 20, 25, 50, 100 };

        //跨线程投递用的委托缓存：每帧都 new 委托会产生垃圾，这里建一次复用
        private readonly Action<double, double, bool> _addOffsetAct;
        private readonly Action<double, double> _addAvgAct;
        private readonly Action _clearAct;

        private readonly System.Text.StringBuilder _sb = new System.Text.StringBuilder(96);

        private int _frame;
        private double _tol = 10.0;
        private double _range = 100.0;

        private double _lastX;
        private double _lastY;
        private double _lastAvgX;
        private double _lastAvgY;
        private bool _hasAvg;

        private int _state = StWait;
        private int _lblTick;       // 上次刷新文字的时刻（Environment.TickCount）
        private int _lblState = -1; // 上次刷新时的状态，状态变了要立刻刷
        private int _lastW = -1;    // 上次布局的控件尺寸，没变就不重排
        private int _lastH = -1;
        private int _plotRight;     // 绘图区右边缘的像素位置
        private int _plotLeft;      // 绘图区左上角与边长，PostPaint 画刻度用
        private int _plotTop;
        private int _plotSide;

        //分格网缓存：网格只跟边长和量程有关，攒成一张位图，每帧只贴一次，不重复画 42 条线
        private Bitmap _gridBmp;
        private int _gridSide = -1;
        private double _gridRange = double.NaN;

        /// <summary>判定半径（像素），默认 10：散点图里到中心距离 ≤ 半径判 OK，超出判 NG</summary>
        public double Tolerance
        {
            get { return _tol; }
            set { _tol = value <= 0 ? 10 : value; ApplyTolerance(); }
        }

        /// <summary>
        /// 外部信息栏（设计器里拖的 Label）。设了之后数值文字全部推给它，
        /// 控件内部那个叠加标签就隐藏，右侧不再预留文字列——绘图区能用满整格。
        /// </summary>
        public Action<string, Color> InfoSink
        {
            get { return _infoSink; }
            set
            {
                _infoSink = value;
                if (_lblInfo != null) _lblInfo.Visible = false;
                _lastW = -1;          //尺寸缓存失效，重新按新边距排一次
                RefreshOverlay();
            }
        }

        /// <summary>显示范围（±），默认 100</summary>
        public double DisplayRange
        {
            get { return _range; }
            set { _range = value <= 0 ? 100 : value; ApplyRangeAll(); }
        }

        /// <summary>设计器/工具箱拖进来时用这个构造（默认散点图）</summary>
        public UserControl_OffsetChart() : this(OffsetChartMode.Scatter) { }

        public UserControl_OffsetChart(OffsetChartMode mode)
        {
            _mode = mode;
            _addOffsetAct = AddOffset;
            _addAvgAct = AddAverage;
            _clearAct = ClearAll;

            DoubleBuffered = true;
            Dock = DockStyle.Fill;
            Margin = new Padding(0);   //贴满 TableLayoutPanel 的单元格，别让默认 3px 边距吃掉绘图区
            BackColor = Color.White;

            _chart = mode == OffsetChartMode.Trend ? BuildTrend() : BuildScatter();
            //Chart 是 Dock=Fill 的子控件，它的尺寸变化不一定能触发 UserControl.OnResize，
            //挂自己的 SizeChanged 才能保证每次拿到的是真实尺寸（否则会按旧尺寸排布局）
            _chart.SizeChanged += Chart_SizeChanged;
            _chart.PostPaint += Chart_PostPaint;   //绘图区画完后叠刻度数字
            Controls.Add(_chart);

            //数值说明：文字宽度自适应（不折行），每次刷新时贴到网格（绘图区）右上角内侧
            _lblInfo = new Label
            {
                AutoSize = true,
                TextAlign = ContentAlignment.TopLeft,
                BackColor = Color.White,
                Font = new Font("宋体", mode == OffsetChartMode.Scatter ? 9F : 10F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Text = "等待数据...",
                Padding = new Padding(2, 1, 2, 1),
                Visible = false   //默认不显示：有数据来了 PushInfo 里打开
            };
            _chart.Controls.Add(_lblInfo);
            RefreshOverlay();
        }

        private void Chart_SizeChanged(object sender, EventArgs e)
        {
            RefreshOverlay();
        }

        /// <summary>
        /// 请求重画。数据层现在是 PostPaint 画的，必须让 Chart 自己失效——
        /// 父控件 Invalidate 不会重画子控件（Chart 是独立 HWND），点会卡住不动。
        /// </summary>
        private void Repaint()
        {
            if (_chart != null) _chart.Invalidate();
        }

        /// <summary>
        /// 数值文字贴在网格（绘图区）右上角内侧，白底保证可读。
        /// 右侧信息栏已撤掉，数值统一由内部标签显示。
        /// </summary>
        private void PlaceLabel()
        {
            if (_lblInfo == null || _chart == null) return;
            if (_infoSink != null) return;   //万一外部还要接信息栏，内部标签就让位
            int x = _plotLeft + _plotSide - _lblInfo.Width - 6;
            if (x < 4) x = 4;
            _lblInfo.Location = new Point(x, _plotTop + 6);
        }

        /// <summary>趋势图：说明文字贴右上角（随尺寸与文字长度调整）</summary>
        private void PositionOverlay()
        {
            if (_lblInfo == null || _chart == null) return;
            _lblInfo.Location = new Point(Math.Max(4, _chart.Width - _lblInfo.Width - 10), 6);
        }

        private void RefreshOverlay()
        {
            if (_mode == OffsetChartMode.Scatter)
                LayoutScatterSquare();
            else
                PositionOverlay();
        }

        /// <summary>
        /// 散点图：X/Y 都是 ±range，绘图区强制成正方形（像素上等宽等高）。
        /// 刻度数字画在坐标系内部，所以四边一律不留刻度带：
        /// 控件是正方形时绘图区正好铺满，上/下/左/右缝隙都是 0。
        /// </summary>
        private void LayoutScatterSquare()
        {
            if (_mode != OffsetChartMode.Scatter || _chart == null || _chart.ChartAreas.Count == 0) return;
            int w = _chart.ClientSize.Width;
            int h = _chart.ClientSize.Height;
            if (w < 80 || h < 80) return;
            //尺寸没变就不重排：每帧重设 InnerPlotPosition 会触发 Chart 重新计算布局
            if (w == _lastW && h == _lastH) return;
            _lastW = w;
            _lastH = h;

            //四边缝隙全 0：绘图区正好铺满整个控件。
            //数值文字由内部标签浮在网格右上角，白底保证可读。
            const int left = 0;
            const int bottom = 0;
            const int top = 0;
            const int right = 0;

            int availW = w - left - right;
            int availH = h - top - bottom;
            int side = Math.Min(availW, availH);
            if (side < 40) side = 40;

            int px = left;
            //贴下沿；控件是正方形时 py 正好 0，非正方形时余量全在上方
            int py = h - bottom - side;
            if (py < top) py = top;
            _plotRight = px + side;
            _plotLeft = px;
            _plotTop = py;
            _plotSide = side;

            ChartArea ca = _chart.ChartAreas[0];
            ca.Position = new ElementPosition(0F, 0F, 100F, 100F);
            ca.InnerPlotPosition = new ElementPosition(
                px * 100F / w,
                py * 100F / h,
                side * 100F / w,
                side * 100F / h);

            if (_lblInfo != null)
            {
                PlaceLabel();   //绘图区位置变了，标签要重新贴到网格右上角
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            RefreshOverlay();
        }

        /// <summary>
        /// OnResize 触发时 Dock=Fill 的子控件可能还没完成布局，读到的是旧尺寸。
        /// OnLayout 在子控件摆好之后才来，用它兜底保证拿到真实尺寸。
        /// </summary>
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            RefreshOverlay();
        }

        /// <summary>
        /// 喂入当前帧偏移（原始单帧）。
        /// 散点图模式下 OK/NG 由「到中心距离 ≤ Tolerance」自行判定，ok 参数不再参与；
        /// 趋势图模式按 |x|、|y| 是否超过 Tolerance 着色。
        /// </summary>
        public void AddOffset(double x, double y, bool ok)
        {
            if (InvokeRequired) { BeginInvoke(_addOffsetAct, x, y, ok); return; }
            _frame++;
            int prevState = _state;
            bool oob = x > _range || x < -_range || y > _range || y < -_range;

            if (_mode == OffsetChartMode.Trend)
            {
                //X、Y 分面显示，逐点着色：超差（含工具失效越界）标红，正常用本系颜色
                int ix = _sx.Points.AddXY(_frame, Clamp(x));
                _sx.Points[ix].MarkerColor = (Math.Abs(x) > _tol || oob) ? NgColor : XColor;

                int iy = _sy.Points.AddXY(_frame, Clamp(y));
                _sy.Points[iy].MarkerColor = (Math.Abs(y) > _tol || oob) ? NgColor : YColor;

                TrimTrend();
                UpdateAxes();
            }
            else
            {
                //散点图按"到圆心的距离"自己判 OK/NG，用平方比较省一次开方
                ok = !oob && (x * x + y * y) <= _tol * _tol;
                //只往环形缓冲塞一组数，不建对象、不改 Chart 属性，真正画图放到 PostPaint
                PushScatter(Clamp(x), Clamp(y));
            }

            _lastX = x;
            _lastY = y;
            _state = oob ? StOob : (ok ? StOk : StNg);
            UpdateLabel(_state != prevState);   //状态变了立刻刷文字，其余按 5Hz 节流
            Repaint();
        }

        /// <summary>把点塞进环形缓冲：满了就覆盖最旧的那个，全程不产生对象</summary>
        private void PushScatter(double x, double y)
        {
            int idx;
            if (_pCount < MaxPoints)
            {
                idx = (_pHead + _pCount) % MaxPoints;
                _pCount++;
            }
            else
            {
                idx = _pHead;                          //覆盖最旧
                _pHead = (_pHead + 1) % MaxPoints;
            }
            _pxs[idx] = x;
            _pys[idx] = y;
            _pborn[idx] = _frame;
        }

        /// <summary>喂入 5 帧均值（每 5 帧才有值，(0,0) 为无效帧不画）</summary>
        public void AddAverage(double x, double y)
        {
            if (InvokeRequired) { BeginInvoke(_addAvgAct, x, y); return; }
            if (x == 0 && y == 0) return;
            _lastAvgX = x;
            _lastAvgY = y;
            _hasAvg = true;

            if (_mode == OffsetChartMode.Scatter)
            {
                int idx;
                if (_aCount < MaxAvgPoints) { idx = (_aHead + _aCount) % MaxAvgPoints; _aCount++; }
                else { idx = _aHead; _aHead = (_aHead + 1) % MaxAvgPoints; }
                _axs[idx] = Clamp(x);
                _ays[idx] = Clamp(y);
            }
            UpdateLabel(true);
            Repaint();
        }

        /// <summary>清空所有显示（配合计数置零）</summary>
        public void ClearAll()
        {
            if (InvokeRequired) { BeginInvoke(_clearAct); return; }
            if (_mode == OffsetChartMode.Trend)
            {
                _sx.Points.Clear();
                _sy.Points.Clear();
                _frame = 0;
                UpdateAxes();
            }
            else
            {
                _pCount = 0;
                _pHead = 0;
                _aCount = 0;
                _aHead = 0;
            }
            _hasAvg = false;
            _state = StWait;
            UpdateLabel(true);
            Repaint();
        }

        // ---------- 图表构建 ----------

        private Chart BuildTrend()
        {
            Chart c = NewBaseChart();

            _areaX = NewTrendArea("areaX", 0F, "X 偏移", XColor, true);
            _areaY = NewTrendArea("areaY", 50F, "Y 偏移", YColor, false);
            c.ChartAreas.Add(_areaX);
            c.ChartAreas.Add(_areaY);

            _sx = NewTrendSeries("X偏移", "areaX", XColor);
            _sy = NewTrendSeries("Y偏移", "areaY", YColor);
            c.Series.Add(_sx);
            c.Series.Add(_sy);
            return c;
        }

        /// <summary>单条趋势子图：固定 ±range、绿色合格带、上方子图不显示 X 刻度</summary>
        private ChartArea NewTrendArea(string name, float topPercent, string yTitle, Color color, bool isTop)
        {
            ChartArea ca = new ChartArea(name) { BackColor = Color.White };
            ca.Position = new ElementPosition(0F, topPercent, 100F, 50F);
            ca.InnerPlotPosition = new ElementPosition(10F, 4F, 87F, isTop ? 90F : 80F);

            ca.AxisY.Minimum = -_range;
            ca.AxisY.Maximum = _range;
            ca.AxisY.Interval = 20;
            ca.AxisY.Title = yTitle;
            ca.AxisY.TitleFont = new Font("宋体", 9F, FontStyle.Bold);
            ca.AxisY.TitleForeColor = color;
            ca.AxisY.LabelStyle.Font = new Font("宋体", 8F);
            ca.AxisY.LabelStyle.ForeColor = Color.DimGray;
            ca.AxisY.MajorGrid.LineColor = GridColor;

            ca.AxisX.Minimum = 0;
            ca.AxisX.Maximum = MaxPoints;
            ca.AxisX.Interval = MaxPoints / 4;
            ca.AxisX.MajorGrid.LineColor = GridColor;
            ca.AxisX.LabelStyle.Font = new Font("宋体", 8F);
            ca.AxisX.LabelStyle.ForeColor = Color.DimGray;
            if (isTop)
            {
                ca.AxisX.LabelStyle.Enabled = false;
                ca.AxisX.MajorTickMark.Enabled = false;
            }
            else
            {
                ca.AxisX.Title = "帧号";
            }

            AddToleranceBand(ca.AxisY);
            return ca;
        }

        private Series NewTrendSeries(string name, string area, Color color)
        {
            return new Series(name)
            {
                ChartType = SeriesChartType.Line,
                ChartArea = area,
                Color = color,
                BorderWidth = 2,
                MarkerStyle = MarkerStyle.Diamond,
                MarkerSize = 6,
                MarkerColor = color
            };
        }

        private Chart BuildScatter()
        {
            Chart c = NewBaseChart();
            ChartArea ca = new ChartArea { BackColor = Color.White };
            ca.Position = new ElementPosition(0F, 0F, 100F, 100F);
            ca.InnerPlotPosition = new ElementPosition(12F, 2F, 86F, 84F);
            //刻度数字不再画在坐标系外面，改到内部（见 Chart_PostPaint），
            //这样绘图区可以直接贴住面板边框
            ca.AxisX.LabelStyle.Enabled = false;
            ca.AxisY.LabelStyle.Enabled = false;
            ca.AxisX.MajorTickMark.Enabled = false;
            ca.AxisY.MajorTickMark.Enabled = false;
            ca.AxisX.LineColor = Color.Silver;
            ca.AxisY.LineColor = Color.Silver;
            //分格线不用 MS Chart 画了：它的 ChartDashStyle.Dash 在 1px 浅灰下几乎看不见，
            //而且端点、间隔不受控。整张网格改到 PostPaint 里自绘（DrawGrid），
            //每 GridStep 一条横线 + 一条竖线，位图缓存后每帧只贴一次。
            ca.AxisX.MajorGrid.Enabled = false;
            ca.AxisY.MajorGrid.Enabled = false;
            ca.AxisX.MinorGrid.Enabled = false;
            ca.AxisY.MinorGrid.Enabled = false;
            c.ChartAreas.Add(ca);
            ApplyRange(ca);

            //中心基准（0 轴）也交给 DrawGrid 用金黄虚线一并画，StripLines 全部清空
            ca.AxisX.StripLines.Clear();
            ca.AxisY.StripLines.Clear();

            //判定圆、散点、均值圈、最新点标注全部在 Chart_PostPaint 里用 GDI+ 直接画：
            //Chart 只负责铺白底，一个 Series 都不建，
            //省掉 MS Chart 渲染 marker 和每帧几十次属性变更引发的重算。
            return c;
        }

        /// <summary>无标题/图例的空图表外壳（说明文字在右上角悬浮标签）</summary>
        private Chart NewBaseChart()
        {
            return new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0)
            };
        }

        // ---------- 公差带 / 公差线 / 轴 / 修剪 ----------

        /// <summary>合格带：-tol ~ +tol 之间填充浅绿色（趋势图两个子图都用）</summary>
        private void AddToleranceBand(Axis ax)
        {
            ax.StripLines.Add(new StripLine
            {
                Interval = 0,
                IntervalOffset = -_tol,
                StripWidth = _tol * 2,
                BackColor = BandColor,
                BorderColor = BandEdge,
                BorderWidth = 1,
                BorderDashStyle = ChartDashStyle.Dash
            });
        }

        /// <summary>
        /// X/Y 刻度数字画在坐标系「内部」：X 贴底边内侧、Y 贴左边内侧。
        /// MS Chart 原生刻度只能画在绘图区外面；用 Annotation 锚数据坐标在 WinForms 版里渲染不出来，
        /// 所以改成在 PostPaint 里用 TextRenderer 自己画——位置按绘图区像素几何反推，绝对可控。
        /// </summary>
        private void Chart_PostPaint(object sender, ChartPaintEventArgs e)
        {
            if (_mode != OffsetChartMode.Scatter) return;
            if (!(e.ChartElement is ChartArea)) return;   //绘图区画完再叠字，只走一次
            Graphics g = e.ChartGraphics.Graphics;
            DrawGrid(g);          //分格网：每格一条横虚线 + 一条竖虚线
            DrawScatter(g);       //数据层压在网上
            DrawInnerTicks(g);    //刻度数字再压在最上面
        }

        /// <summary>
        /// 分格网：X、Y 每 GridStep 一条虚线，横竖都有，铺满整个正方形绘图区。
        /// 0 位置那两条换成金黄虚线当基准轴。整张网缓存成位图，只有边长或量程变了才重画，
        /// 每帧只做一次 DrawImageUnscaled。
        /// </summary>
        private void DrawGrid(Graphics g)
        {
            int side = _plotSide;
            if (g == null || side < 40) return;

            if (_gridBmp == null || _gridSide != side || _gridRange != _range)
            {
                Bitmap old = _gridBmp;
                _gridBmp = BuildGridBitmap(side, _range);
                _gridSide = side;
                _gridRange = _range;
                if (old != null) old.Dispose();   //旧网立刻释放，别等 GC
            }
            g.DrawImageUnscaled(_gridBmp, _plotLeft, _plotTop);
        }

        /// <summary>
        /// 生成 side×side 的透明网格位图：先竖线（X 刻度）再横线（Y 刻度），
        /// 端点和贴边的两条不画（避免压住绘图区边框），0 位置用金黄。
        /// </summary>
        private static Bitmap BuildGridBitmap(int side, double range)
        {
            Bitmap bmp = new Bitmap(side, side, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;  //1px 线不抗锯齿才锐利
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;

                double per = side / (2.0 * range);
                int n = (int)Math.Round(range / GridStep);

                for (int i = -n; i <= n; i++)
                {
                    if (i == 0) continue;                 //0 交给下面的金黄线
                    int px = (int)Math.Round(per * (range + i * GridStep));
                    if (px <= 0 || px >= side - 1) continue;
                    g.DrawLine(GridPen, px, 0, px, side - 1);        //竖线：X 每个刻度
                    g.DrawLine(GridPen, 0, px, side - 1, px);        //横线：Y 每个刻度
                }

                int c = (int)Math.Round(per * range);     //正中间
                if (c > 0 && c < side - 1)
                {
                    g.DrawLine(GridZeroPen, c, 0, c, side - 1);
                    g.DrawLine(GridZeroPen, 0, c, side - 1, c);
                }
            }
            return bmp;
        }

        private void DrawInnerTicks(Graphics g)
        {
            int side = _plotSide;
            if (g == null || side < 40) return;
            int left = _plotLeft, top = _plotTop;
            int right = left + side, bottom = top + side;
            double per = side / (2.0 * _range);       //每 1 个数据单位对应多少像素
            double step = PickTickStep(per);
            int n = (int)Math.Round(_range / step);   //半轴上的格数，总格数 = 2n
            if (n < 1) n = 1;

            int yX = bottom - 17;                     //X 轴数字：底边内侧
            for (int i = 0; i <= n * 2; i++)
            {
                double v = -_range + i * step;
                string s = TickText(v);
                bool zero = Math.Abs(v) < 1e-6;

                //X 轴：两端的字往内对齐避免出界，其余以刻度为中心；0 偏开竖中线
                int px = left + (int)Math.Round(per * (_range + v));
                if (i == 0) Txt(g, s, left + 2, yX, 42, TickLeft);
                else if (i == n * 2) Txt(g, s, right - 44, yX, 42, TickRight);
                else Txt(g, s, px - 21 - (zero ? 9 : 0), yX, 42, TickCenter);

                //Y 轴：贴左边内侧；左下角的 -range 已由 X 轴标出，不重复画
                if (i == n * 2) Txt(g, s, left + 3, top + 1, 42, TickLeft);
                else if (i > 0)
                {
                    int py = top + (int)Math.Round(per * (_range - v));
                    Txt(g, s, left + 3, py - 8 - (zero ? 9 : 0), 42, TickLeft);
                }
            }
        }

        /// <summary>
        /// 按像素密度挑标尺数字间隔：够宽就每 10 一个，挤到字碰字就退到 20/25/50。
        /// 相邻数字至少留 24px（"−100" 约 19px 宽），保证永不重叠。
        /// </summary>
        private double PickTickStep(double per)
        {
            for (int i = 0; i < TickSteps.Length; i++)
            {
                double s = TickSteps[i];
                if (s > _range) break;
                if (Math.Abs(_range / s - Math.Round(_range / s)) > 1e-6) continue;  //不整除会跑出界
                if (s * per >= 24) return s;
            }
            return _range;   //极端小尺寸：只标 ±range
        }

        /// <summary>
        /// 散点层：判定圆 + 渐隐轨迹 + 点 + 均值空心圈 + 最新点标注，全部 GDI+ 直接画。
        /// 换算：px = 绘图区中心 + 数据 × 每单位像素；y 轴向上，所以减。
        /// </summary>
        private void DrawScatter(Graphics g)
        {
            int side = _plotSide;
            if (side < 40 || _pCount == 0) return;

            double per = side / (2.0 * _range);
            double cx = _plotLeft + side * 0.5;
            double cy = _plotTop + side * 0.5;
            double tol2 = _tol * _tol;

            System.Drawing.Drawing2D.SmoothingMode oldSm = g.SmoothingMode;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            //判定圆：半径 = 公差（像素），半透明黄色虚线
            int r = (int)Math.Round(_tol * per);
            if (r > 0) g.DrawEllipse(CirclePen, (float)(cx - r), (float)(cy - r), r * 2F, r * 2F);

            int prevX = 0, prevY = 0;
            bool hasPrev = false;
            int lastX = 0, lastY = 0;
            bool lastOk = true;

            for (int i = 0; i < _pCount; i++)
            {
                int k = (_pHead + i) % MaxPoints;
                double dx = _pxs[k], dy = _pys[k];
                int x = (int)Math.Round(cx + dx * per);
                int y = (int)Math.Round(cy - dy * per);

                int age = _frame - _pborn[k];
                if (age < 0) age = 0;
                else if (age > MaxPoints) age = MaxPoints;
                bool ok = (dx * dx + dy * dy) <= tol2;

                //轨迹线：连到上一个点，颜色和当前点同档，越旧越淡
                if (hasPrev) g.DrawLine(ok ? OkPen[age] : NgPen[age], prevX, prevY, x, y);
                prevX = x; prevY = y; hasPrev = true;

                float d = age == 0 ? 9F : 6F;      //最新那一帧放大
                g.FillEllipse(ok ? OkBrush[age] : NgBrush[age], x - d * 0.5F, y - d * 0.5F, d, d);

                lastX = x; lastY = y; lastOk = ok;
            }

            //5 帧均值：白底空心圈，画在散点之上
            for (int i = 0; i < _aCount; i++)
            {
                int k = (_aHead + i) % MaxAvgPoints;
                float ax = (float)(cx + _axs[k] * per);
                float ay = (float)(cy - _ays[k] * per);
                g.FillEllipse(AvgFill, ax - 4F, ay - 4F, 8F, 8F);
                g.DrawEllipse(AvgPen, ax - 4F, ay - 4F, 8F, 8F);
            }

            //最新点标注：只标一个，避免满屏数字互相压盖
            _sb.Length = 0;
            _sb.Append("最新 #").Append(_frame);
            float tx = lastX + 8F;
            float ty = lastY - 20F;
            if (tx > _plotLeft + side - 46) tx = _plotLeft + side - 46;
            if (ty < _plotTop) ty = _plotTop;
            g.DrawString(_sb.ToString(), LastFont, lastOk ? OkBrush[0] : NgBrush[0], tx, ty);

            g.SmoothingMode = oldSm;
        }

        private static void Txt(Graphics g, string s, int x, int y, int w, StringFormat sf)
        {
            g.DrawString(s, TickFont, TickBrush, new RectangleF(x, y, w, 16), sf);
        }

        private static StringFormat MakeTickFormat(StringAlignment align)
        {
            StringFormat sf = new StringFormat();
            sf.Alignment = align;
            sf.LineAlignment = StringAlignment.Center;   //在 16px 高的格子里垂直居中
            sf.FormatFlags = StringFormatFlags.NoWrap;
            return sf;
        }

        /// <summary>刻度值取整显示（-100 / -80 / … / 0 / … / 80 / 100，间隔由 PickTickStep 决定）</summary>
        private static string TickText(double v)
        {
            return ((int)Math.Round(v)).ToString();
        }

        /// <summary>预生成淡化调色板：下标 = 年龄 0..MaxPoints</summary>
        private static Color[] BuildFadePalette(Color c)
        {
            Color[] arr = new Color[MaxPoints + 1];
            for (int i = 0; i <= MaxPoints; i++)
            {
                double t = (double)i / MaxPoints * 0.85;   //最旧淡到 85%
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

        /// <summary>判定圆的笔：半透明黄 + 虚线，宽度 2</summary>
        private static Pen BuildCirclePen()
        {
            Pen p = new Pen(CircleColor, 2F);
            p.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            return p;
        }

        /// <summary>分格虚线笔：1px、3 实 3 空。DashPattern 的长度按 Pen.Width 缩放，所以这里就是 3px 一段</summary>
        private static Pen BuildDashPen(Color c)
        {
            Pen p = new Pen(c, 1F);
            p.DashStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            p.DashPattern = new float[] { 3F, 3F };
            p.Alignment = System.Drawing.Drawing2D.PenAlignment.Center;
            return p;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _gridBmp != null)
            {
                _gridBmp.Dispose();   //缓存的网格位图必须显式释放，Bitmap 走的是非托管内存
                _gridBmp = null;
            }
            base.Dispose(disposing);
        }

        private void ApplyTolerance()
        {
            if (_mode == OffsetChartMode.Trend)
            {
                ApplyToleranceBand(_areaX);
                ApplyToleranceBand(_areaY);
            }
            //散点模式：圆和点的颜色都是绘制时按 _tol 现算的，这里只要重画

            Repaint();
        }

        private void ApplyToleranceBand(ChartArea ca)
        {
            ca.AxisY.Minimum = -_range;
            ca.AxisY.Maximum = _range;
            ca.AxisY.StripLines.Clear();
            AddToleranceBand(ca.AxisY);
        }

        private void ApplyRange(ChartArea ca)
        {
            ca.AxisX.Minimum = -_range;
            ca.AxisX.Maximum = _range;
            ca.AxisY.Minimum = -_range;
            ca.AxisY.Maximum = _range;
            ca.AxisX.Interval = GridStep;     //每 10 一条分格线：-100/-90/.../0/.../90/100
            ca.AxisY.Interval = GridStep;
        }

        private void ApplyRangeAll()
        {
            if (_mode == OffsetChartMode.Trend)
            {
                SetTrendRange(_areaX);
                SetTrendRange(_areaY);
            }
            else
            {
                ApplyRange(_chart.ChartAreas[0]);   //刻度数字在 PostPaint 里按 _range 现算，不用重建
            }
            Repaint();
        }

        private void SetTrendRange(ChartArea ca)
        {
            ca.AxisY.Minimum = -_range;
            ca.AxisY.Maximum = _range;
            ca.AxisY.Interval = 20;
        }

        private void UpdateAxes()
        {
            double min = Math.Max(0, _frame - MaxPoints);
            double max = Math.Max(_frame + 1, MaxPoints);
            int interval = Math.Max(1, MaxPoints / 4);
            SetTrendAxisX(_areaX, min, max, interval);
            SetTrendAxisX(_areaY, min, max, interval);
        }

        private static void SetTrendAxisX(ChartArea ca, double min, double max, int interval)
        {
            ca.AxisX.Minimum = min;
            ca.AxisX.Maximum = max;
            ca.AxisX.Interval = interval;
        }

        private void TrimTrend()
        {
            double min = Math.Max(0, _frame - MaxPoints);
            while (_sx.Points.Count > 0 && _sx.Points[0].XValue < min) _sx.Points.RemoveAt(0);
            while (_sy.Points.Count > 0 && _sy.Points[0].XValue < min) _sy.Points.RemoveAt(0);
        }

        /// <summary>
        /// 刷新右侧数值文字。
        /// 人类看 25fps 的数字变化没意义，这里按 5Hz 节流；状态（OK/NG）一变化则立即刷新。
        /// 复用同一个 StringBuilder，避免每帧产生一堆临时字符串。
        /// </summary>
        private void UpdateLabel(bool force)
        {
            int now = Environment.TickCount;
            if (!force && _state == _lblState && unchecked(now - _lblTick) < LabelIntervalMs) return;
            _lblTick = now;
            _lblState = _state;

            if (_state == StWait)
            {
                PushInfo("等待数据...", Color.DimGray);
                return;
            }

            _sb.Length = 0;
            if (_mode == OffsetChartMode.Scatter)
            {
                //散点图：右侧竖排，便于对照正方形内的散点
                _sb.Append("当前\nX=").Append(_lastX.ToString("F2"))
                   .Append("\nY=").Append(_lastY.ToString("F2"))
                   .Append('\n').Append(StateText(_state));
                if (_hasAvg)
                {
                    _sb.Append("\n均值\nX=").Append(_lastAvgX.ToString("F2"))
                       .Append("\nY=").Append(_lastAvgY.ToString("F2"));
                }
            }
            else
            {
                _sb.Append("当前  X=").Append(_lastX.ToString("F3"))
                   .Append("  Y=").Append(_lastY.ToString("F3"))
                   .Append("  ").Append(StateText(_state));
                if (_hasAvg)
                {
                    _sb.Append("        ").Append("均值  X=").Append(_lastAvgX.ToString("F3"))
                       .Append("  Y=").Append(_lastAvgY.ToString("F3"));
                }
            }

            PushInfo(_sb.ToString(), _state == StOk ? OkColor : NgColor);
        }

        /// <summary>文字出口：优先推给设计器里的信息栏，没设才用控件内部叠加的标签</summary>
        private void PushInfo(string text, Color fore)
        {
            if (_infoSink != null) { _infoSink(text, fore); return; }
            if (!_lblInfo.Visible) _lblInfo.Visible = true;
            SetLabelText(text, fore);
            PlaceLabel();   //文字宽度变了，重新贴右边框（已被 5Hz 节流）
        }

        /// <summary>文本或颜色没变就不碰控件属性，省一次重绘</summary>
        private void SetLabelText(string text, Color fore)
        {
            if (_lblInfo.Text != text) _lblInfo.Text = text;
            if (_lblInfo.ForeColor.ToArgb() != fore.ToArgb()) _lblInfo.ForeColor = fore;
        }

        private static string StateText(int s)
        {
            switch (s)
            {
                case StOk: return "OK";
                case StNg: return "NG";
                case StOob: return "越界";
                default: return "等待数据...";
            }
        }

        private double Clamp(double v)
        {
            double lim = _range * 0.98;
            return v > lim ? lim : (v < -lim ? -lim : v);
        }
    }
}
