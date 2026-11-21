using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace VisionClosed
{
    /// <summary>
    /// OffsetChart 的其余五种画法。数据都在 OffsetData 里，这里只负责画。
    /// 趋势/柱状用直角坐标系（横轴 = 帧序，右新左旧），散点用正方形绘图区，CPK 表格用表格版式。
    /// Compact（小预览图）时所有文字都省掉，只看形状。
    /// </summary>
    public partial class OffsetChart
    {
        private int Count { get { return _data == null ? 0 : _data.Count; } }
        private int Frame { get { return _data == null ? 0 : _data.Frame; } }

        // ───────────── CPK ─────────────

        /// <summary>
        /// CPK：偏移距离的直方图 + 正态拟合曲线 + 规格线。
        /// 偏移距离是单边规格（LSL=0，USL=等效规格半径=公差框最远角模长），属「望小值越小越好」的质量特性。
        /// 工业口径（AIAG SPC 个体值）：
        ///   Cpu = (USL − μ) / (3σ_within)，σ_within 由相邻移动极差估计（MR̄/1.128，短期）；
        ///   Ppu = (USL − μ) / (3S)，S 为整体标准差（÷n，含组间漂移，长期）。
        /// 能力研究要求 n≥30（最好 100 以上），不足时明确标注「仅供参考」。
        /// 距离天然下界为 0、呈右偏（近似 Rayleigh），两个指数都只是参考，
        /// 主判据是合格率与 PPM（百万分之不良数）。正态曲线同理只示意均值位置。
        /// </summary>
        private void DrawCpkMode(Graphics g)
        {
            Rectangle r = MakeCartRect();
            if (r.IsEmpty) return;

            int n = Count;

            //统计全部缓存样本的偏移距离：均值、总标准差（除以 n）、最大值
            double mean = 0, sd = 0, maxR = 0;
            if (n > 0)
            {
                double sum = 0, sum2 = 0;
                for (int i = 0; i < n; i++)
                {
                    int k = _data.RingOf(i);
                    double dx = _data.Xs[k], dy = _data.Ys[k];
                    double d = Math.Sqrt(dx * dx + dy * dy);
                    sum += d;
                    sum2 += d * d;
                    if (d > maxR) maxR = d;
                }
                mean = sum / n;
                double variance = sum2 / n - mean * mean;
                if (n > 0 && variance > 1e-12)
                    sd = Math.Sqrt(variance);   //总标准差 S = 除以 n（单边 PPAP 口径）
            }

            double usl = _tol;
            double hi = Math.Max(maxR, usl) * 1.08 + 1e-9;    //横轴上限，规格线和最高柱都要放得下

            //格数按样本量定（Sturges）：n=20 时用 20 格大半是空的，看不出分布形状
            int bins = CpkBinCount(n);
            double binW = hi / bins;

            //先统计直方图：网格、柱子、正态曲线、Y 轴刻度全共用这一套比例
            int maxCnt = 1;
            Array.Clear(_cpkHist, 0, _cpkHist.Length);
            for (int i = 0; i < n; i++)
            {
                int k = _data.RingOf(i);
                double d = Math.Sqrt(_data.Xs[k] * _data.Xs[k] + _data.Ys[k] * _data.Ys[k]);
                int b = (int)(d / binW);
                if (b >= bins) b = bins - 1;
                _cpkHist[b]++;
            }
            for (int b = 0; b < bins; b++)
                if (_cpkHist[b] > maxCnt) maxCnt = _cpkHist[b];

            //柱高上限 80%，给正态曲线留视觉空间；曲线与柱共用同一比例才对得上
            double hScale = r.Height * 0.8 / maxCnt;

            //X 轴刻度。hi 不是整数，PickNiceStep 会退化成只剩 0 和 hi 两个标签，
            //这里按 1/2/5×10ⁿ 挑步长，保证能铺开一整排距离数值
            double xStep = PickCpkStep(hi, r.Width);

            //Y 轴是频数不是距离：通用背景的网格/刻度全关，按本图的距离、频数刻度自己画
            DrawCartBg(g, r, hi, false, false, false);
            DrawCpkGrid(g, r, hi, xStep, maxCnt, hScale);

            //规格线（先画线柱子才好判断谁超出）
            float uslX = (float)(r.Left + usl / hi * r.Width);

            if (n > 0)
            {
                g.SmoothingMode = SmoothingMode.None;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                for (int b = 0; b < bins; b++)
                {
                    if (_cpkHist[b] == 0) continue;
                    float x0 = (float)(r.Left + b * binW / hi * r.Width);
                    float x1 = (float)(r.Left + (b + 1) * binW / hi * r.Width);
                    float w = x1 - x0;
                    if (w < 1) w = 1;
                    // 柱子之间留 2 像素间隙
                    float gap = 2F;
                    float barW = w - gap;
                    if (barW < 1) barW = 1;
                    int h = (int)Math.Round(_cpkHist[b] * hScale);
                    if (h < 1) h = 1;
                    //整格落在规格线外算超差，红色
                    bool over = x0 >= uslX - 0.5F;
                    g.FillRectangle(over ? CpkNgBrush : CpkOkBrush, x0 + gap / 2, r.Bottom - h, barW, h);
                }

                //正态拟合曲线（按直方图计数尺度）
                if (sd > 0)
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    float prevX = 0, prevY = 0;
                    bool has = false;
                    for (int px = 0; px <= r.Width; px += 2)
                    {
                        double v = px / (double)r.Width * hi;
                        double t = (v - mean) / sd;
                        double cnt = Math.Exp(-t * t * 0.5) / (sd * Math.Sqrt(2 * Math.PI)) * binW * n;
                        float y = r.Bottom - (float)(cnt * hScale);
                        if (has) g.DrawLine(AvgPen, prevX, prevY, r.Left + px, y);
                        prevX = r.Left + px;
                        prevY = y;
                        has = true;
                    }
                    g.SmoothingMode = SmoothingMode.None;
                }
            }

            if (usl < hi)
            {
                g.SmoothingMode = SmoothingMode.None;
                g.DrawLine(UslPen, uslX, r.Top, uslX, r.Bottom);
                if (!_compact)
                {
                    _sb.Length = 0;
                    _sb.Append("USL ").Append(usl.ToString("0.##"));
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    g.DrawString(_sb.ToString(), HintFont, NgBrush[0], uslX + 4, r.Top + 3);
                }
            }

            DrawBorderRect(g, r);
            if (_compact) return;

            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            DrawCpkYTicks(g, r, maxCnt, hScale);
            //顶部空白留给大图的图表简介，Y 轴含义已写在简介和底部统计里

            //X 轴刻度（偏移距离值），放在绘图区内部底部
            for (int i = 0; i * xStep <= hi + 1e-9; i++)
            {
                double v = i * xStep;
                float x = (float)(r.Left + v / hi * r.Width);
                if (x < r.Left - 1 || x > r.Right + 1) continue;
                _sb.Length = 0;
                _sb.Append(v.ToString("0.#"));
                g.DrawString(_sb.ToString(), TickFont, TickBrush,
                             new RectangleF(x - 22, r.Bottom - 18, 44, 16), TickCenter);
            }

            if (n > 1 && sd > 0)
            {
                // 能力指数（单边规格：LSL=0、USL=等效规格半径）：
                //   Cpu 用组内 σ（由相邻移动极差估计，MR̄/1.128，AIAG 个体值口径，短期）
                //   Ppu 用整体标准差 S（÷n，含组间漂移，长期）
                // 距离是非负右偏的径向量，两个指数都只能当参考，合格率/PPM 才是主判据。
                double sumMr = 0;
                for (int i = 1; i < n; i++)
                {
                    int k0 = _data.RingOf(i - 1), k1 = _data.RingOf(i);
                    double d0 = Math.Sqrt(_data.Xs[k0] * _data.Xs[k0] + _data.Ys[k0] * _data.Ys[k0]);
                    double d1 = Math.Sqrt(_data.Xs[k1] * _data.Xs[k1] + _data.Ys[k1] * _data.Ys[k1]);
                    sumMr += Math.Abs(d1 - d0);
                }
                double mrBar = sumMr / (n - 1);
                double sWithin = mrBar / 1.128;        // d2(n=2) = 1.128
                if (!(sWithin > 1e-9)) sWithin = sd;   // 数据几乎不变时退回整体 σ，避免除零

                double cpu = (usl - mean) / (3 * sWithin);
                double ppu = (usl - mean) / (3 * sd);

                // 合格率与 PPM：按样本内超差比例直接统计，非正态时比能力指数更可靠
                int outCount = 0;
                for (int i = 0; i < n; i++)
                {
                    int k = _data.RingOf(i);
                    double dx = _data.Xs[k], dy = _data.Ys[k];
                    if (dx * dx + dy * dy > usl * usl) outCount++;
                }
                double yieldPct = (n - outCount) * 100.0 / n;      // 合格率 %
                double ppm = outCount * 1e6 / n;                    // 不良 PPM（样本估算）

                // 能力研究至少要 30 个样本（最好 100 以上），不够就不下结论
                bool enough = n >= 30;
                bool pass = enough && ppu >= 1.33;

                _sb.Length = 0;
                if (!enough) _sb.Append("样本不足(n<30，指数仅供参考) ");
                _sb.Append("n=").Append(n)
                   .Append("  μ=").Append(mean.ToString("0.00"))
                   .Append("  Cpu=").Append(cpu.ToString("0.00"))
                   .Append("  Ppu=").Append(ppu.ToString("0.00"))
                   .Append(enough ? (pass ? "  ✓" : "  ✗(<1.33)") : string.Empty)
                   .Append("  合格率=").Append(yieldPct.ToString("0.0")).Append("%")
                   .Append("  PPM=").Append(ppm.ToString("0"));
                g.DrawString(_sb.ToString(), HintFont, pass ? OkBrush[0] : NgBrush[0],
                             new RectangleF(r.Left, r.Bottom + 3, r.Width, 18), TickLeft);
            }
            else
            {
                _sb.Length = 0;
                _sb.Append("偏移距离 CPK · 样本 ").Append(n).Append(n < 2 ? "（不足）" : string.Empty);
                DrawHintBottom(g, r, _sb.ToString());
            }
        }

        /// <summary>CPK 网格：竖线落在 X 刻度上，横线落在频数刻度上，画在柱子底下</summary>
        private void DrawCpkGrid(Graphics g, Rectangle r, double hi, double xStep, int maxCnt, double hScale)
        {
            g.SmoothingMode = SmoothingMode.None;
            //每隔一个 X 刻度画一条，避免网格太密
            for (int i = 2; i * xStep <= hi + 1e-9; i += 2)
            {
                float x = (float)(r.Left + i * xStep / hi * r.Width);
                if (x >= r.Right) break;
                g.DrawLine(GridPen, x, r.Top, x, r.Bottom);
            }

            int step = (int)Math.Ceiling(maxCnt / 4.0);
            if (step < 1) step = 1;
            for (int c = step; c <= maxCnt; c += step)
            {
                float y = r.Bottom - (float)(c * hScale);
                if (y < r.Top) break;
                g.DrawLine(GridPen, r.Left, y, r.Right, y);
            }
        }

        /// <summary>CPK 的 Y 轴是样本频数，按柱高同一比例标 1…maxCnt，放绘图区外侧</summary>
        private void DrawCpkYTicks(Graphics g, Rectangle r, int maxCnt, double hScale)
        {
            if (_compact || maxCnt < 1 || !(hScale > 0)) return;
            g.SmoothingMode = SmoothingMode.None;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int step = (int)Math.Ceiling(maxCnt / 4.0);
            if (step < 1) step = 1;
            //不画 0：原点已经有 X 轴的 0，两个 0 挤在左下角会看成「00」
            for (int c = step; c <= maxCnt; c += step)
            {
                float y = r.Bottom - (float)(c * hScale);
                if (y < r.Top) break;
                _sb.Length = 0;
                _sb.Append(c);
                g.DrawString(_sb.ToString(), TickFont, TickBrush,
                             new RectangleF(r.Left - 48, y - 8, 44, 16), TickRight);
            }
        }

        /// <summary>
        /// 直方图格数：取 Sturges 规则 k=⌈1+3.322·log₁₀n⌉ 与平方根规则 k=⌈√n⌉ 的较大者，钳到 5..30。
        /// Sturges 在大样本时偏粗（n=120 只给 8 格，看不出分布形状），平方根规则在 n>100 时更合适，
        /// 两者取大兼顾小样本不空、大样本不糊。
        /// </summary>
        private static int CpkBinCount(int n)
        {
            if (n <= 1) return 5;
            int sturges = (int)Math.Ceiling(1 + 3.322 * Math.Log10(n));
            int sqrtRule = (int)Math.Ceiling(Math.Sqrt(n));
            int k = sturges > sqrtRule ? sturges : sqrtRule;
            if (k < 5) k = 5;
            if (k > CpkBins) k = CpkBins;
            return k;
        }

        /// <summary>CPK 横轴刻度步长：挑最小的 1/2/5×10ⁿ，使每格约 60 像素</summary>
        private static double PickCpkStep(double range, int pixels)
        {
            double want = range * 60.0 / Math.Max(pixels, 1);
            if (!(want > 1e-6)) want = 1e-6;
            double p = Math.Pow(10, Math.Floor(Math.Log10(want)));
            double[] m = { 1, 2, 5, 10 };
            for (int i = 0; i < m.Length; i++)
                if (m[i] * p >= want) return m[i] * p;
            return 10 * p;
        }

        // ───────────── 距离趋势 ─────────────

        private void DrawTrendRMode(Graphics g)
        {
            Rectangle r = MakeCartRect();
            if (r.IsEmpty) return;

            int n = Count < TrendShown ? Count : TrendShown;

            DrawCartBg(g, r, _range, false, true);

            //容差线和填充
            int ty = (int)Math.Round(ValueToY0(r, _tol, _range));
            if (ty >= r.Top && ty <= r.Bottom)
            {
                g.SmoothingMode = SmoothingMode.None;
                // 填充容差范围（从容差线到底部）
                g.FillRectangle(TolBandBrush, r.Left, ty, r.Width, r.Bottom - ty);
                // 画容差线
                g.DrawLine(TolPen, r.Left, ty, r.Right, ty);
                if (!_compact)
                {
                    _sb.Length = 0;
                _sb.Append("等效半径 ").Append(_tol.ToString("0.##"));
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    // Y 轴刻度画在绘图区内侧左边缘，标注再放左边就会压字，改放右端；
                    // 放在线下方（带内）是为了给曲线末点的数值标注（在线之上）让位
                    float tw = g.MeasureString(_sb.ToString(), HintFont).Width;
                    g.DrawString(_sb.ToString(), HintFont, TolTextBrush, r.Right - tw - 8, ty + 2);
                }
            }

            if (n > 0)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float px = 0, py = 0;
                bool hasPrev = false;
                bool prevOk = true;
                double lastD = 0;
                int over = 0;
                double overMax = 0;

                for (int i = 0; i < n; i++)
                {
                    int k = _data.RingOf(n - 1 - i);
                    double dx = _data.Xs[k], dy = _data.Ys[k];
                    double d = Math.Sqrt(dx * dx + dy * dy);
                    // 着色按实际判定（公差框）来：等效半径圆比框松，框外圆内的点
                    // 用距离判会误标 OK，必须用分量判（参考线只是框的最远角距离）
                    bool ok = InBox(dx, dy);

                    // 超出显示范围的点会被钳到顶边，必须单独计数并报最大值，
                    // 否则「严重超差」和「刚好压线」在图上长得一样
                    if (d > _range) { over++; if (d > overMax) overMax = d; }

                    float x = SeqToX(r, i, n);
                    float y = (float)ValueToY0(r, d > _range ? _range : d, _range);

                    if (hasPrev) g.DrawLine(prevOk && ok ? OkLinePen : NgLinePen, px, py, x, y);
                    px = x; py = y; prevOk = ok; lastD = d; hasPrev = true;
                }

                // 顶边提示：超范围点数 + 实际最大值
                if (over > 0 && !_compact)
                {
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    _sb.Length = 0;
                    _sb.Append("超出显示范围 ").Append(over).Append(" 点，最大 ")
                       .Append(overMax.ToString("0.0")).Append("（已钳顶）");
                    string t = _sb.ToString();
                    SizeF sz = g.MeasureString(t, CaptionFont);
                    // 用 MeasureString 的高度而不是 Font.Height：后者是 em 高，
                    // 比实际行高小，底板会短一截，钳顶的竖线就从字里透出来
                    g.FillRectangle(HintPlateBrush, r.Right - sz.Width - 8, r.Top + 1, sz.Width + 6, sz.Height + 2);
                    g.DrawString(t, CaptionFont, NgBrush[0], r.Right - sz.Width - 5, r.Top + 2);
                }

                g.FillEllipse(prevOk ? OkBrush[0] : NgBrush[0], px - 3.5F, py - 3.5F, 7F, 7F);

                if (!_compact)
                {
                    _sb.Length = 0;
                    _sb.Append(lastD.ToString("0.00"));
                    float tx = px - 42;
                    if (tx > r.Right - 44) tx = r.Right - 44;
                    if (tx < r.Left) tx = r.Left;
                    g.DrawString(_sb.ToString(), TickFont, prevOk ? OkBrush[0] : NgBrush[0], tx, py - 18);
                }

                g.SmoothingMode = SmoothingMode.None;
            }

            DrawBorderRect(g, r);
            if (_compact) return;

            DrawSeqXTicks(g, r, n);
            _sb.Length = 0;
            _sb.Append("偏移距离 · 最近 ").Append(n).Append(" 帧 · 参考线为等效半径，OK/NG 按公差框判定");
            DrawHintBottom(g, r, _sb.ToString());
        }

        // ───────────── 分量柱状 ─────────────

        private void DrawBarsMode(Graphics g)
        {
            Rectangle r = MakeCartRect();
            if (r.IsEmpty) return;

            int n = Count < BarShown ? Count : BarShown;

            DrawCartBg(g, r, _range, true, false);

            // 判定范围参考线：按 X/Y 范围各自画（X 用 X 色、Y 用 Y 色，偏移域坐标）
            if (!double.IsNaN(_xmin) && !double.IsNaN(_ymin))
            {
                g.SmoothingMode = SmoothingMode.None;
                DrawSpecLine(g, r, XSpecPen, XLineBrush, _xmax, true, "X");
                if (_xmin != _xmax) DrawSpecLine(g, r, XSpecPen, XLineBrush, _xmin, true, "X");
                DrawSpecLine(g, r, YSpecPen, YLineBrush, _ymax, false, "Y");
                if (_ymin != _ymax) DrawSpecLine(g, r, YSpecPen, YLineBrush, _ymin, false, "Y");
            }

            if (n == 0)
            {
                DrawBorderRect(g, r);
                return;
            }

            float zero = ValueToY(r, 0, _range);
            float slot = (float)r.Width / n;
            float bw = slot * 0.32F;
            if (bw < 2.5F) bw = 2.5F;

            g.SmoothingMode = SmoothingMode.None;

            for (int i = 0; i < n; i++)
            {
                int k = _data.RingOf(n - 1 - i);
                double vx = _data.Xs[k], vy = _data.Ys[k];
                bool ok = InBox(vx, vy);

                float x0 = r.Left + slot * i;
                if (!ok) g.FillRectangle(NgBandBrush, x0, r.Top, slot, r.Height);

                // 超出显示范围的分量钳到量程边，别让柱子画到绘图区外压住刻度
                if (vx > _range) vx = _range; else if (vx < -_range) vx = -_range;
                if (vy > _range) vy = _range; else if (vy < -_range) vy = -_range;

                float cx = x0 + slot * 0.5F;
                FillBar(g, cx - bw - 1.5F, bw, zero, ValueToY(r, vx, _range), XBarBrush);
                FillBar(g, cx + 1.5F, bw, zero, ValueToY(r, vy, _range), YBarBrush);
            }

            DrawBorderRect(g, r);
            if (_compact) return;

            DrawSeqXTicks(g, r, n, centerSlot: true);
            DrawLegendXy(g, r);
            _sb.Length = 0;
            _sb.Append("最近 ").Append(n).Append(" 帧分量");
            _sb.Append(" · 参考线为 X/Y 判定范围（偏移域），OK/NG 按公差框判定");
            DrawHintBottom(g, r, _sb.ToString());
        }

        /// <summary>分量柱状图的单条规格线：横向虚线，大图在右端标「X 0.6」这样的值</summary>
        private void DrawSpecLine(Graphics g, Rectangle r, Pen p, Brush textBrush, double v, bool labelAbove, string tag)
        {
            if (v < -_range || v > _range) return;   //超出显示范围不画，避免压住边框刻度
            float y = ValueToY(r, v, _range);
            g.DrawLine(p, r.Left, y, r.Right, y);
            if (_compact) return;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            _sb.Length = 0;
            _sb.Append(tag).Append(' ').Append(v.ToString("0.##"));
            int ty = labelAbove ? (int)y - HintFont.Height - 1 : (int)y + 1;
            g.DrawString(_sb.ToString(), HintFont, textBrush, r.Right - 46, ty);
        }

        private static void FillBar(Graphics g, float x, float w, float y0, float y1, Brush b)
        {
            float top = Math.Min(y0, y1);
            float h = Math.Abs(y1 - y0);
            if (h < 1F) h = 1F;
            g.FillRectangle(b, x, top, w, h);
        }

        // ───────────── 极坐标 ─────────────

        /// <summary>
        /// 散点图 + X/Y 边缘直方图。中间是散点，上方是 X 分布，右侧是 Y 分布。
        /// 和散点图共用同一套坐标映射，读数一致。
        /// </summary>
        // ───────────── I-MR 控制图 ─────────────

        /// <summary>
        /// I-MR 控制图（Individual-Moving Range）：SPC 标准工具。
        /// 监控对象是 X、Y 两个偏移分量（各自可正可负、近似正态），
        /// 而不是合成距离 —— 距离非负右偏，套正态控制限 ±2.66×MR̄ 不成立，
        /// 会低估超差、高估下限。逐分量监控才能分别捕捉两个方向的漂移与突变。
        /// 上半部分 I 图：中心线=分量均值，控制限=均值 ± 2.66×MR̄；
        /// 下半部分 MR 图：移动极差，中心线=MR̄，上控制限=3.267×MR̄。
        /// X 用蓝色、Y 用橙色（与分量柱状图一致）。
        /// </summary>
        private void DrawIMRMode(Graphics g)
        {
            Rectangle r = MakeCartRect();
            if (r.IsEmpty) return;

            int n = Count;
            if (n < 2)
            {
                DrawBorderRect(g, r);
                if (!_compact)
                {
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    _sb.Length = 0;
                    _sb.Append("I-MR 控制图 · 样本不足（至少 2 个）");
                    DrawHintBottom(g, r, _sb.ToString());
                }
                return;
            }

            // X、Y 分量分别计算移动极差与统计量
            double sumX = 0, sumY = 0, sumMrX = 0, sumMrY = 0;
            int mrCount = n - 1;
            for (int i = 0; i < n; i++)
            {
                int k = _data.RingOf(i);
                double x = _data.Xs[k], y = _data.Ys[k];
                sumX += x;
                sumY += y;
                if (i > 0)
                {
                    int kPrev = _data.RingOf(i - 1);
                    sumMrX += Math.Abs(x - _data.Xs[kPrev]);
                    sumMrY += Math.Abs(y - _data.Ys[kPrev]);
                }
            }
            double meanX = sumX / n;
            double meanY = sumY / n;
            double mrBarX = mrCount > 0 ? sumMrX / mrCount : 0;
            double mrBarY = mrCount > 0 ? sumMrY / mrCount : 0;

            double uclIX = meanX + 2.66 * mrBarX;
            double lclIX = meanX - 2.66 * mrBarX;
            double uclMrX = 3.267 * mrBarX;

            double uclIY = meanY + 2.66 * mrBarY;
            double lclIY = meanY - 2.66 * mrBarY;
            double uclMrY = 3.267 * mrBarY;

            // 上下分区：I 图占 65%，MR 图占 35%
            int iTop = r.Top;
            int iBottom = r.Top + (int)(r.Height * 0.65);
            int mrTop = iBottom + 8;
            int mrBottom = r.Bottom;
            int iHeight = iBottom - iTop;
            int mrHeight = mrBottom - mrTop;

            // X、Y 分量可正可负，I 图量程取两个分量控制限的并集，上下对称
            double iAbs = Math.Max(
                Math.Max(Math.Abs(uclIX), Math.Abs(lclIX)),
                Math.Max(Math.Abs(uclIY), Math.Abs(lclIY)));
            double iMax = Math.Max(iAbs * 1.15, Math.Max(Math.Abs(meanX), Math.Abs(meanY)) * 1.2);
            double iMin = -iMax;
            if (!(iMax > 1e-6) || double.IsNaN(iMax) || double.IsInfinity(iMax))
                iMax = 1.0;

            // MR 图量程取两个分量 MR 上限的并集（MR 非负，下限 0）
            double mrMax = Math.Max(uclMrX, uclMrY);
            mrMax = Math.Max(mrMax, Math.Max(mrBarX, mrBarY) * 1.5) * 1.1;
            if (!(mrMax > 1e-6) || double.IsNaN(mrMax) || double.IsInfinity(mrMax))
                mrMax = Math.Max(Math.Max(Math.Abs(mrBarX), Math.Abs(mrBarY)), 1.0) * 0.2;

            // 画 I 图（X、Y 分量各画一条，同坐标系），顺带累计越界点数
            int ooc = 0;
            ooc += DrawIMRChart(g, r.Left, iTop, r.Width, iHeight, n,
                meanX, uclIX, lclIX, iMin, iMax, ComponentX, true);
            ooc += DrawIMRChart(g, r.Left, iTop, r.Width, iHeight, n,
                meanY, uclIY, lclIY, iMin, iMax, ComponentY, true);

            // 画 MR 图（X、Y 各画一条移动极差）
            ooc += DrawIMRChart(g, r.Left, mrTop, r.Width, mrHeight, mrCount,
                mrBarX, uclMrX, 0, 0, mrMax, ComponentX, false);
            ooc += DrawIMRChart(g, r.Left, mrTop, r.Width, mrHeight, mrCount,
                mrBarY, uclMrY, 0, 0, mrMax, ComponentY, false);

            DrawBorderRect(g, r);
            DrawLegendXy(g, r);     //顶部右侧 X/Y 色块图例：蓝=X 橙=Y（含各自的 CL 与 UCL/LCL 虚线）

            if (_compact) return;

            DrawSeqXTicks(g, r, n);
            g.SmoothingMode = SmoothingMode.None;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            _sb.Length = 0;
            _sb.Append("I-MR 分量控制图 · n=").Append(n)
               .Append("  X̄=").Append(meanX.ToString("0.00"))
               .Append("  Ȳ=").Append(meanY.ToString("0.00"))
               .Append("  MR̄x=").Append(mrBarX.ToString("0.00"))
               .Append("  MR̄y=").Append(mrBarY.ToString("0.00"))
               .Append("  越界=").Append(ooc);
            if (n < 25) _sb.Append("（n<25 控制限暂定）");
            g.DrawString(_sb.ToString(), HintFont, ooc > 0 ? NgBrush[0] : HintBrush,
                         new RectangleF(r.Left, r.Bottom + 3, r.Width, 18), TickRight);
        }

        /// <summary>
        /// 绘制 I 图或 MR 图的单个子图。component 指定监控 X 或 Y 分量，
        /// isIChart 明确区分：true = I 图（画分量值，n = 样本数），
        /// false = MR 图（画相邻移动极差，n = 移动极差个数）。X 用蓝色、Y 用橙色区分。
        /// 返回越界点数（超出 UCL / LCL），供调用方汇总报警。
        /// 边框和 Y 轴刻度只在画 X 分量时画一次，否则 X/Y 两次调用会叠印。
        /// </summary>
        private int DrawIMRChart(Graphics g, int x, int y, int w, int h, int n,
            double center, double ucl, double lcl, double yMin, double yMax, int component, bool isIChart)
        {
            int ooc = 0;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            // 分量颜色：X 蓝、Y 橙（与分量柱状图 XBar/YBar 一致）
            Color lineColor = component == ComponentX ? XColor : YColor;
            Brush pointBrush = component == ComponentX ? XLineBrush : YLineBrush;

            // 量程再兜一次底：保证分母为正，且所有像素坐标都是有限值、落在绘图区附近
            double span = yMax - yMin;
            if (!(span > 1e-9) || double.IsNaN(span) || double.IsInfinity(span)) span = 1.0;
            float yUCL = MapImrY(ucl, y, h, yMin, span);
            float yCL = MapImrY(center, y, h, yMin, span);
            float yLCL = MapImrY(lcl, y, h, yMin, span);

            // UCL / LCL 虚线用分量色（X 蓝、Y 橙）：两根限线叠在同一子图里，
            // 以前都是红虚线根本分不清归属；红色只留给越界报警点
            using (var uclPen = new Pen(lineColor, 1) { DashStyle = DashStyle.Dash })
                g.DrawLine(uclPen, x, yUCL, x + w, yUCL);

            // LCL 虚线（仅 I 图；分量可正可负，LCL 恰好为 0 也要画）
            if (isIChart)
            {
                using (var lclPen = new Pen(lineColor, 1) { DashStyle = DashStyle.Dash })
                    g.DrawLine(lclPen, x, yLCL, x + w, yLCL);
            }

            // CL 实线（分量色，区分 X/Y）
            using (var clPen = new Pen(lineColor, 1.5F))
                g.DrawLine(clPen, x, yCL, x + w, yCL);

            // 边框和 Y 轴刻度只画一次：X、Y 两次调用叠印会让刻度字发粗
            // I 图去掉最底下那个刻度、MR 图去掉最上面那个，否则两张图交界处两个数字叠在一起
            if (component == ComponentX)
            {
                g.DrawRectangle(BorderPen, x, y, w - 1, h - 1);
                DrawImrYTicks(g, x, y, h, yMin, yMax, isIChart, isIChart ? false : true);
            }

            // 数据折线：I 图画分量值，MR 图画相邻移动极差
            int raw = isIChart ? n : n + 1;
            if (n > 0 && Count >= raw)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var linePen = new Pen(lineColor, 1.8F))
                {
                    float px = 0, py = 0;
                    bool has = false;
                    double prevV = 0;
                    int plotted = 0;
                    for (int i = 0; i < raw; i++)
                    {
                        int k = _data.RingOf(raw - 1 - i);
                        double v = component == ComponentX ? _data.Xs[k] : _data.Ys[k];
                        if (!isIChart && i == 0) { prevV = v; continue; }
                        if (!isIChart) { double t = v; v = Math.Abs(v - prevV); prevV = t; }

                        float vx = n <= 1 ? x + w - 1
                            : (float)(x + (double)plotted / (n - 1) * (w - 1));
                        float vy = MapImrY(v, y, h, yMin, span);
                        if (has) g.DrawLine(linePen, px, py, vx, vy);

                        // 越出控制限的点标红加大：SPC 图的价值就在这一眼
                        bool beyond = v > ucl + 1e-9 || (isIChart && v < lcl - 1e-9);
                        if (beyond)
                        {
                            ooc++;
                            g.FillEllipse(NgBrush[0], vx - 3F, vy - 3F, 6F, 6F);
                        }
                        else
                        {
                            g.FillEllipse(pointBrush, vx - 2F, vy - 2F, 4F, 4F);
                        }
                        px = vx; py = vy; has = true; plotted++;
                    }
                }
                g.SmoothingMode = SmoothingMode.None;
            }

            // 标签（非紧凑模式）：只给第一条分量（X）标 UCL/CL/LCL，避免 X/Y 重叠；归属看线色
            if (!_compact && component == ComponentX)
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                _sb.Length = 0;
                _sb.Append("UCLx=").Append(ucl.ToString("0.00"));
                g.DrawString(_sb.ToString(), CaptionFont, NgBrush[0], x + 4, yUCL - 12);

                _sb.Length = 0;
                _sb.Append("CLx=").Append(center.ToString("0.00"));
                g.DrawString(_sb.ToString(), CaptionFont, OkBrush[0], x + 4, yCL - 12);

                if (isIChart)
                {
                    _sb.Length = 0;
                    _sb.Append("LCLx=").Append(lcl.ToString("0.00"));
                    g.DrawString(_sb.ToString(), CaptionFont, NgBrush[0], x + 4, yLCL + 2);
                }
            }

            return ooc;
        }

        /// <summary>数值 → 像素 Y，钳到绘图区附近，杜绝 NaN / Infinity 传进 GDI+。</summary>
        private static float MapImrY(double v, int y, int h, double yMin, double span)
        {
            if (double.IsNaN(v) || double.IsInfinity(v)) v = yMin;
            double py = y + h - (v - yMin) / span * h;
            if (double.IsNaN(py)) py = y + h;
            if (py < y - 4) py = y - 4;
            else if (py > y + h + 4) py = y + h + 4;
            return (float)py;
        }

        private double PickRingStep(double per)
        {
            double[] cand = { 5, 10, 20, 25, 50, 100, 200, 250, 500, 1000 };
            for (int i = 0; i < cand.Length; i++)
            {
                if (cand[i] > _range) break;
                if (cand[i] * per >= 34) return cand[i];
            }
            return _range;
        }

        // ───────────── 产品 CPK 统计表 ─────────────

        /// <summary>CPK 表格一行的统计量（雨进 CPK 报告模板口径）</summary>
        private struct CpkRowStat
        {
            public string Name;      //项目名
            public bool Valid;       //n≥2 才能估 σ，否则整行显示 —
            public int N;
            public double Lsl, Usl;  //规格下限/上限
            public bool TwoSided;    //双边规格才有 Ca/Cp
            public double Max, Min;  //样本最大/最小
            public double Mean, Sw, S;   //均值、组内 σ（MR̄/1.128）、整体 σ（÷n）
            public double Ca, Cp, Cpk, Ppk;
            public double YieldPct;  //合格率 %
            public double Ppm;       //百万分之不良（样本估算）
            public bool Enough;      //n≥30 才给判定
        }

        /// <summary>
        /// 产品 CPK 统计表（照雨进 CPK 报告模板的版式，一页塞满数据）：
        /// 上块统计表：X 分量 / Y 分量 / 偏移距离逐项 USL、LSL、n、最大、最小、μ、σ、Ca、Cp、Cpk、Ppk、合格率、PPM、判定；
        /// 下块样本数据表：最近各帧的原始样本值按序排开，宽度装得下几列就显示几列（最大化更多），NG 样本标红。
        /// X/Y 按判定范围上下限做双边 Cpk；偏移距离按等效规格半径做单边 Cpu；
        /// σ 一律用相邻移动极差估计（MR̄/1.128，AIAG 个体值口径），与 CPK 直方图同一套算法。
        /// </summary>
        private void DrawCpkTableMode(Graphics g)
        {
            CpkRowStat[] rows = { ComputeCpkRow(true), ComputeCpkRow(false), ComputeCpkRowDistance() };

            if (_compact) { DrawCpkTableCompact(g, rows); return; }

            g.SmoothingMode = SmoothingMode.None;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int left = 8, top = 26;
            int right = ClientSize.Width - 8, bottom = ClientSize.Height - 8;
            if (right - left < 300 || bottom - top < 120) return;
            int width = right - left;

            // ───────── 上块：统计表 ─────────
            string[] head =
            {
                "项目", "USL", "LSL", "n", "最大", "最小", "μ", "σ(组内)", "Ca", "Cp", "Cpk", "Ppk", "合格率", "PPM", "判定"
            };
            //列边界（第一列放项目名、最后一列放判定，都加宽；中间 13 列均分）
            float nameW = Math.Max(64f, width * 0.10f);
            float judgeW = Math.Max(54f, width * 0.06f);
            float colW = (width - nameW - judgeW) / (head.Length - 2);
            int rowH = 26;
            int statBottom = top + rowH * 4;

            float[] cx = new float[head.Length + 1];
            cx[0] = left;
            cx[1] = left + nameW;
            for (int i = 2; i <= head.Length - 1; i++) cx[i] = cx[1] + (i - 1) * colW;
            cx[head.Length] = right;

            //窄面板下表头用缩写，避免「σ(组内)」被裁
            string sigmaHead = colW < 42f ? "σ" : "σ(组内)";

            using (SolidBrush hb = new SolidBrush(Color.FromArgb(238, 238, 238)))
                g.FillRectangle(hb, left, top, width, rowH);

            for (int i = 0; i <= 4; i++)
                g.DrawLine(GridPen, left, top + i * rowH, right, top + i * rowH);
            for (int i = 1; i < head.Length; i++)
                g.DrawLine(GridPen, cx[i], top, cx[i], statBottom);
            g.DrawRectangle(BorderPen, left, top, width, rowH * 4);

            Font tf = CaptionFont;
            for (int i = 0; i < head.Length; i++)
                g.DrawString(i == 7 ? sigmaHead : head[i], tf, TickBrush,
                    new RectangleF(cx[i] + 2, top + (rowH - tf.Height) / 2f, cx[i + 1] - cx[i] - 4, rowH),
                    i == 0 ? TickLeft : TickCenter);

            for (int r = 0; r < rows.Length; r++)
            {
                int y = top + (r + 1) * rowH;
                CpkRowStat st = rows[r];

                g.DrawString(st.Name, tf, TickBrush,
                    new RectangleF(cx[0] + 4, y + (rowH - tf.Height) / 2f, cx[1] - cx[0] - 8, rowH), TickLeft);

                string[] vals =
                {
                    st.Valid ? st.Usl.ToString("0.###") : "—",
                    st.Valid ? st.Lsl.ToString("0.###") : "—",
                    st.Valid ? st.N.ToString() : "—",
                    st.Valid ? st.Max.ToString("0.###") : "—",
                    st.Valid ? st.Min.ToString("0.###") : "—",
                    st.Valid ? st.Mean.ToString("0.###") : "—",
                    st.Valid ? st.Sw.ToString("0.###") : "—",
                    st.Valid && st.TwoSided ? st.Ca.ToString("0.00") : "—",
                    st.Valid && st.TwoSided ? st.Cp.ToString("0.00") : "—",
                    st.Valid ? st.Cpk.ToString("0.00") : "—",
                    st.Valid ? st.Ppk.ToString("0.00") : "—",
                    st.Valid ? st.YieldPct.ToString("0.0") + "%" : "—",
                    st.Valid ? st.Ppm.ToString("0") : "—"
                };
                for (int i = 0; i < vals.Length; i++)
                    g.DrawString(vals[i], tf, TickBrush,
                        new RectangleF(cx[i + 1] + 1, y + (rowH - tf.Height) / 2f, cx[i + 2] - cx[i + 1] - 2, rowH),
                        TickCenter);

                //判定：绿 ✓ 合格 / 红 ✗ / 灰 样本不足
                Brush jb;
                string jt;
                if (!st.Valid || !st.Enough) { jb = HintBrush; jt = "样本不足"; }
                else if (st.Cpk >= 1.33) { jb = OkBrush[0]; jt = "✓ 合格"; }
                else { jb = NgBrush[0]; jt = "✗(<1.33)"; }
                g.DrawString(jt, tf, jb,
                    new RectangleF(cx[head.Length - 1] + 1, y + (rowH - tf.Height) / 2f, cx[head.Length] - cx[head.Length - 1] - 2, rowH),
                    TickCenter);
            }

            // ───────── 下块：样本数据表（宽度定每块列数、高度定块数，数据循环铺满整页；不按采样数量截） ─────────
            int gap = 14;
            int sy = statBottom + gap;

            float sNameW = nameW;
            float sCellW = Math.Max(26f, width * 0.03f);
            int k = (int)((width - sNameW - 2) / sCellW);       //每块列数，只随页面宽度变
            int total = Count;
            if (k > OffsetData.Capacity) k = OffsetData.Capacity;
            if (total > 0 && k > total) k = total;

            int sRowH = 20;
            int blockH = sRowH * 4;                             //列头 + X/Y/距离 3 行

            //高度能塞几块（至少 1 块；底部说明两行留 38px）
            int avail = bottom - sy - 16 - 38;
            int blocks = total == 0 ? 1 : Math.Max(1, avail / (blockH + 8));
            int need = (total + k - 1) / k;
            if (need > 0 && blocks > need) blocks = need;
            int shown = Math.Min(total, blocks * k);            //实际显示的样本数

            _sb.Length = 0;
            _sb.Append("样本数据（左旧右新，红=超出规格）· 共 ").Append(total)
               .Append(" 帧，显示最近 ").Append(shown).Append(" 帧");
            g.DrawString(_sb.ToString(), tf, HintBrush, left, sy - 2);
            sy += 16;

            int sBottom = sy;
            for (int b = 0; b < blocks; b++)
            {
                //块 0 在最上面放最新一段，往下依次铺更旧的数据
                int used = Math.Min(k, shown - b * k);
                if (used <= 0) break;
                int topY = sy + b * (blockH + 8);
                int botY = topY + blockH;
                sBottom = botY;
                int tblW = (int)(sNameW + used * sCellW);

                using (SolidBrush hb2 = new SolidBrush(Color.FromArgb(238, 238, 238)))
                    g.FillRectangle(hb2, left, topY, tblW, sRowH);

                for (int i = 0; i <= 4; i++)
                    g.DrawLine(GridPen, left, topY + i * sRowH, left + tblW, topY + i * sRowH);

                g.DrawString("样本", tf, TickBrush,
                    new RectangleF(left + 4, topY + (sRowH - tf.Height) / 2f, sNameW - 8, sRowH), TickLeft);
                for (int j = 0; j < used; j++)
                {
                    float x0 = left + sNameW + j * sCellW;
                    g.DrawLine(GridPen, x0, topY, x0, botY);
                    //列号整表连续编 1..shown；块 0 是最新一段
                    int ordinal = shown - b * k - used + j + 1;
                    g.DrawString(ordinal.ToString(), tf, TickBrush,
                        new RectangleF(x0, topY + (sRowH - tf.Height) / 2f, sCellW, sRowH), TickCenter);
                }
                g.DrawRectangle(BorderPen, left, topY, tblW, blockH);

                for (int r = 0; r < 3; r++)
                {
                    int y = topY + (r + 1) * sRowH;
                    CpkRowStat st = rows[r];

                    g.DrawString(st.Name, tf, TickBrush,
                        new RectangleF(left + 4, y + (sRowH - tf.Height) / 2f, sNameW - 8, sRowH), TickLeft);

                    for (int j = 0; j < used; j++)
                    {
                        float x0 = left + sNameW + j * sCellW;
                        int idx = total - b * k - used + j;     //块内从旧到新
                        int p = _data.RingOf(idx);
                        double v;
                        bool ng;
                        if (r == 0) { v = _data.Xs[p]; ng = v < st.Lsl || v > st.Usl; }
                        else if (r == 1) { v = _data.Ys[p]; ng = v < st.Lsl || v > st.Usl; }
                        else { v = Math.Sqrt(_data.Xs[p] * _data.Xs[p] + _data.Ys[p] * _data.Ys[p]); ng = v > st.Usl; }

                        g.DrawString(v.ToString("0.###"), tf, ng ? NgBrush[0] : TickBrush,
                            new RectangleF(x0, y + (sRowH - tf.Height) / 2f, sCellW, sRowH), TickCenter);
                    }
                }
            }

            //底部说明：判定规则（两行短句，窄面板也不会截断）
            g.DrawString("判定：n≥30 且 Cpk≥1.33 合格  ·  σ(组内)=MR̄/1.128（AIAG 个体值口径）  ·  合格率/PPM 为主要判据",
                tf, HintBrush, new RectangleF(left, sBottom + 3, width, 16), TickLeft);
            g.DrawString("距离为单边规格（USL=等效规格半径）；X/Y 为双边规格（判定范围上下限）  ·  红=该样本超出规格",
                tf, HintBrush, new RectangleF(left, sBottom + 19, width, 16), TickLeft);
        }

        /// <summary>小预览图：迷你表，只留 项目 / Cpk / 判定 三列</summary>
        private void DrawCpkTableCompact(Graphics g, CpkRowStat[] rows)
        {
            g.SmoothingMode = SmoothingMode.None;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int side = Math.Min(ClientSize.Width, ClientSize.Height) - 8;
            if (side < 40) return;
            int left = (ClientSize.Width - side) / 2;
            int top = (ClientSize.Height - side) / 2;
            int rowH = side / 3;

            for (int r = 0; r < rows.Length; r++)
            {
                CpkRowStat st = rows[r];
                int y = top + r * rowH;

                if (r > 0) g.DrawLine(GridPen, left, y, left + side, y);

                string name = st.Name.Substring(0, 1);           //X / Y / 偏
                string val = st.Valid ? st.Cpk.ToString("0.00") : "—";
                Brush jb = !st.Enough ? HintBrush : (st.Cpk >= 1.33 ? OkBrush[0] : NgBrush[0]);
                string jt = !st.Enough ? "" : (st.Cpk >= 1.33 ? "✓" : "✗");

                g.DrawString(name, CaptionFont, TickBrush, left + 4, y + (rowH - CaptionFont.Height) / 2f);
                g.DrawString(val, CaptionFont, TickBrush, left + side * 0.30f, y + (rowH - CaptionFont.Height) / 2f);
                if (jt.Length > 0)
                    g.DrawString(jt, CaptionFont, jb, left + side - 18, y + (rowH - CaptionFont.Height) / 2f);
            }
            g.DrawRectangle(BorderPen, left, top, side - 1, side - 1);
        }

        /// <summary>按分量（X 或 Y）算一行 CPK 统计：判定范围上下限做双边 Cpk</summary>
        private CpkRowStat ComputeCpkRow(bool isX)
        {
            CpkRowStat st;
            st.Name = isX ? "X 分量" : "Y 分量";
            st.Valid = false; st.N = 0;
            st.Lsl = st.Usl = st.Max = st.Min = 0;
            st.TwoSided = true;
            st.Mean = st.Sw = st.S = st.Ca = st.Cp = st.Cpk = st.Ppk = st.YieldPct = st.Ppm = 0;
            st.Enough = false;

            int n = Count;
            if (n < 2) return st;

            st.Lsl = isX ? (double.IsNaN(_xmin) ? -_tol : _xmin) : (double.IsNaN(_ymin) ? -_tol : _ymin);
            st.Usl = isX ? (double.IsNaN(_xmax) ? _tol : _xmax) : (double.IsNaN(_ymax) ? _tol : _ymax);

            double sum = 0, sumSq = 0, sumMr = 0, outCnt = 0, vPrev = 0, vMax = double.MinValue, vMin = double.MaxValue;
            for (int i = 0; i < n; i++)
            {
                int k = _data.RingOf(i);
                double v = isX ? _data.Xs[k] : _data.Ys[k];
                sum += v; sumSq += v * v;
                if (v > vMax) vMax = v;
                if (v < vMin) vMin = v;
                if (v < st.Lsl || v > st.Usl) outCnt++;
                if (i > 0) sumMr += Math.Abs(v - vPrev);
                vPrev = v;
            }
            st.Max = vMax; st.Min = vMin;
            return FinishCpkRow(ref st, n, sum, sumSq, sumMr, outCnt);
        }

        /// <summary>偏移距离一行：单边规格 USL=等效规格半径（与 CPK 直方图同一口径）</summary>
        private CpkRowStat ComputeCpkRowDistance()
        {
            CpkRowStat st;
            st.Name = "偏移距离";
            st.Valid = false; st.N = 0;
            st.Lsl = st.Usl = st.Max = st.Min = 0;
            st.TwoSided = false;
            st.Mean = st.Sw = st.S = st.Ca = st.Cp = st.Cpk = st.Ppk = st.YieldPct = st.Ppm = 0;
            st.Enough = false;

            int n = Count;
            if (n < 2) return st;

            st.Lsl = 0;
            st.Usl = _tol;

            double sum = 0, sumSq = 0, sumMr = 0, outCnt = 0, vPrev = 0, vMax = double.MinValue, vMin = double.MaxValue;
            for (int i = 0; i < n; i++)
            {
                int k = _data.RingOf(i);
                double dx = _data.Xs[k], dy = _data.Ys[k];
                double v = Math.Sqrt(dx * dx + dy * dy);
                sum += v; sumSq += v * v;
                if (v > vMax) vMax = v;
                if (v < vMin) vMin = v;
                if (v > _tol) outCnt++;
                if (i > 0) sumMr += Math.Abs(v - vPrev);
                vPrev = v;
            }
            st.Max = vMax; st.Min = vMin;
            return FinishCpkRow(ref st, n, sum, sumSq, sumMr, outCnt);
        }

        /// <summary>
        /// 由和/平方和/移动极差和收尾（雨进模板口径）：
        /// μ、σ组内=MR̄/1.128、整体 σ=÷n、Ca/Cp（仅双边）、Cpk、Ppk、合格率、PPM。
        /// 与 CPK 直方图同一算法。
        /// </summary>
        private CpkRowStat FinishCpkRow(ref CpkRowStat st, int n, double sum, double sumSq, double sumMr, double outCnt)
        {
            st.N = n;
            st.Valid = true;
            st.Enough = n >= 30;

            double mean = sum / n;
            double sd = Math.Sqrt(Math.Max(0, sumSq / n - mean * mean));
            double sw = (sumMr / (n - 1)) / 1.128;         //d2(n=2)=1.128
            if (!(sw > 1e-9)) sw = sd;                     //数据几乎不变时退回整体 σ
            st.Mean = mean;
            st.Sw = sw;
            st.S = sd;

            double cpu = (st.Usl - mean) / (3 * sw);
            double cpl = (mean - st.Lsl) / (3 * sw);
            st.Cpk = st.TwoSided ? Math.Min(cpu, cpl) : cpu;

            //Ca 偏心度 / Cp 潜在能力：只对双边规格有意义
            double halfT = (st.Usl - st.Lsl) / 2;
            if (st.TwoSided && halfT > 1e-9)
            {
                st.Ca = (mean - (st.Usl + st.Lsl) / 2) / halfT;
                st.Cp = (st.Usl - st.Lsl) / (6 * sw);
            }

            //Ppk：用整体 σ（÷n，含组间漂移，长期）
            double ppu = (st.Usl - mean) / (3 * sd);
            st.Ppk = st.TwoSided ? Math.Min(ppu, (mean - st.Lsl) / (3 * sd)) : ppu;

            st.YieldPct = (n - outCnt) * 100.0 / n;
            st.Ppm = outCnt * 1e6 / n;
            return st;
        }

        // ───────────── 直角坐标系公共部分 ─────────────

        private Rectangle MakeCartRect()
        {
            //小预览图：和散点一样画同一个居中正方形，六个小图大小才统一
            if (_compact)
            {
                int side = Math.Min(ClientSize.Width, ClientSize.Height) - 2;
                if (side < 40) return Rectangle.Empty;
                side -= (side % 2);
                int l = (ClientSize.Width - side) / 2;
                int t = (ClientSize.Height - side) / 2;
                return new Rectangle(l, t, side, side);
            }

            int ll = 52;
            int rr = ClientSize.Width - 12;
            int tt = 30;
            int b = ClientSize.Height - 26;
            if (rr - ll < 40 || b - tt < 40) return Rectangle.Empty;
            return Rectangle.FromLTRB(ll, tt, rr, b);
        }

        private void DrawCartBg(Graphics g, Rectangle r, double range, bool zeroCentered, bool vGrid, bool showYLabels = true)
        {
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            double step = PickNiceStep(range, r.Height);
            int n = (int)Math.Floor(range / step + 1e-9);
            if (n < 1) n = 1;

            if (vGrid)
            {
                for (int i = 1; i < 6; i++)
                {
                    float x = r.Left + r.Width * i / 6F;
                    g.DrawLine(GridPen, x, r.Top, x, r.Bottom);
                }
            }

            //CPK 的 Y 轴是频数不是距离，横向网格和刻度一起关掉，改由 DrawCpkYTicks 画
            if (showYLabels)
            {
                for (int i = zeroCentered ? -n : 1; i <= n; i++)
                {
                    double v = i * step;
                    float y = zeroCentered ? ValueToY(r, v, range) : ValueToY0(r, v, range);
                    if (y <= r.Top + 1 || y >= r.Bottom - 1) continue;
                    g.DrawLine(GridPen, r.Left, y, r.Right, y);
                }
            }

            float zy = zeroCentered ? ValueToY(r, 0, range) : r.Bottom;
            g.DrawLine(GridZeroPen, r.Left, zy, r.Right, zy);

            if (_compact) return;   //小图不标数

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            if (!showYLabels) return;
            for (int i = zeroCentered ? -n : 0; i <= n; i++)
            {
                double v = i * step;
                float y = zeroCentered ? ValueToY(r, v, range) : ValueToY0(r, v, range);
                if (y < r.Top - 1 || y > r.Bottom + 1) continue;
                _sb.Length = 0;
                //步长小于 1 时刻度带小数（0.1 级量程），标签不能再取整，否则 0.5 全显示成 0
                _sb.Append(v.ToString(step < 1 ? "0.##" : "0.#"));
                float ly = y - 8;
                if (ly > r.Bottom - 26) ly = r.Bottom - 26;   //给底边那行 X 轴数值让位
                g.DrawString(_sb.ToString(), TickFont, TickBrush,
                             new RectangleF(r.Left + 2, ly, 44, 16), TickLeft);
            }
        }

        /// <summary>
        /// 时序图的 X 轴数值：把最近 n 帧标成绝对帧号，画在绘图区内部底边。
        /// 左下角 clamp 到 r.Left+2，避开 Y 轴 0 标签。
        /// </summary>
        private void DrawSeqXTicks(Graphics g, Rectangle r, int n, bool centerSlot = false)
        {
            if (_compact || n < 1) return;
            g.SmoothingMode = SmoothingMode.None;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int ticks = n < 5 ? n : 5;
            for (int i = 0; i < ticks; i++)
            {
                int seq = ticks <= 1 ? 0 : (int)Math.Round((double)i / (ticks - 1) * (n - 1));
                float x = centerSlot
                    ? (float)(r.Left + r.Width * (seq + 0.5) / n)
                    : SeqToX(r, seq, n);
                int frameNo = Frame - n + 1 + seq;
                if (frameNo < 0) frameNo = 0;

                _sb.Length = 0;
                _sb.Append('#').Append(frameNo);
                float tx = x - 26F;
                if (tx < r.Left + 2) tx = r.Left + 2;
                if (tx > r.Right - 54) tx = r.Right - 54;
                g.DrawString(_sb.ToString(), TickFont, TickBrush,
                             new RectangleF(tx, r.Bottom - 17, 52, 15), TickCenter);
            }
        }

        /// <summary>
        /// I-MR 子图左侧 Y 轴数值刻度（0 / ¼ / ½ / ¾ / 满量程）。
        /// skipFirst / skipLast 用来消掉 I 图底部与 MR 图顶部撞在一起的那个刻度。
        /// </summary>
        private void DrawImrYTicks(Graphics g, int x, int y, int h, double yMin, double yMax,
                                   bool skipFirst = false, bool skipLast = false)
        {
            if (_compact) return;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            double span = yMax - yMin;
            if (!(span > 1e-9)) return;
            for (int i = 0; i <= 4; i++)
            {
                if (i == 0 && skipFirst) continue;
                if (i == 4 && skipLast) continue;
                double v = yMin + span * i / 4.0;
                float py = MapImrY(v, y, h, yMin, span);
                _sb.Length = 0;
                _sb.Append(v.ToString("0.#"));
                g.DrawString(_sb.ToString(), TickFont, TickBrush,
                             new RectangleF(x - 48, py - 8, 44, 16), TickRight);
            }
        }

        private void DrawBorderRect(Graphics g, Rectangle r)
        {
            g.SmoothingMode = SmoothingMode.None;
            g.DrawRectangle(BorderPen, r.Left, r.Top, r.Width - 1, r.Height - 1);
        }

        /// <summary>X / Y 图例摆在顶边空白的右侧，左边让给大图的图表简介</summary>
        private void DrawLegendXy(Graphics g, Rectangle r)
        {
            g.SmoothingMode = SmoothingMode.None;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int x = r.Right - 100;
            int y = 6;
            g.FillRectangle(XLineBrush, x, y + 6, 16, 3);
            g.DrawString("X", TickFont, XLineBrush, x + 19, y - 2);
            g.FillRectangle(YLineBrush, x + 48, y + 6, 16, 3);
            g.DrawString("Y", TickFont, YLineBrush, x + 67, y - 2);
        }

        /// <summary>
        /// 直角坐标图：说明文字放绘图区下方空白里，右对齐。
        /// 先垫一块白底再写字 —— 说明文字一长就会压到右边最后几个帧号上。
        /// </summary>
        private void DrawHintBottom(Graphics g, Rectangle r, string text)
        {
            g.SmoothingMode = SmoothingMode.None;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            float w = g.MeasureString(text, HintFont).Width;
            float x = r.Right - w;
            g.FillRectangle(HintPlateBrush, x - 3, r.Bottom, w + 6, HintFont.Height + 6);
            g.DrawString(text, HintFont, HintBrush,
                         new RectangleF(r.Left, r.Bottom + 3, r.Width, 18), TickRight);
        }

        /// <summary>
        /// 正方形图：说明文字压在白底片上。四个角里挑没被刻度占的那个——
        /// 左侧一列是 Y 刻度、底边一行是 X 刻度，所以只能走右上 / 右下。
        /// </summary>
        private void DrawHintPlate(Graphics g, string text, bool bottomRight = false)
        {
            g.SmoothingMode = SmoothingMode.None;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float w = g.MeasureString(text, HintFont).Width;
            float x = ClientSize.Width - w - 13;
            //右下要往上让开底边那行 X 刻度（bottom-18），否则数字会被白底片盖住
            float y = bottomRight ? ClientSize.Height - 46 : 5;
            g.FillRectangle(HintPlateBrush, x, y, w + 10, 19);
            g.DrawString(text, HintFont, HintBrush, x + 5, y + 2);
        }

        /// <summary>半高 ±range 映射到 r.Bottom..r.Top</summary>
        private static float ValueToY(Rectangle r, double v, double range)
        {
            return (float)(r.Top + (range - v) / (2.0 * range) * r.Height);
        }

        /// <summary>0..range 映射到 r.Bottom..r.Top</summary>
        private static float ValueToY0(Rectangle r, double v, double range)
        {
            if (range <= 0) return r.Bottom;
            return (float)(r.Bottom - v / range * r.Height);
        }

        /// <summary>第 seq 个点（0 = 窗口里最老的）的横坐标，最新在最右</summary>
        private static float SeqToX(Rectangle r, int seq, int n)
        {
            if (n <= 1) return r.Right - 1;
            return (float)(r.Left + (double)seq / (n - 1) * (r.Width - 1));
        }

        /// <summary>挑一个让标签不挤的格距：从候选里找最小且像素间距 ≥30 的</summary>
        private static double PickNiceStep(double range, int pixels)
        {
            double per = pixels / (2.0 * range);
            double[] cand = { 0.1, 0.2, 0.25, 0.5, 1, 2, 5, 10, 20, 25, 50, 100, 200, 250, 500, 1000, 2000, 5000 };
            for (int i = 0; i < cand.Length; i++)
            {
                if (cand[i] > range) break;
                // 和 PickTickStep 一致：步长必须能整除 range，保证刻度落在整数位置
                if (Math.Abs(range / cand[i] - Math.Round(range / cand[i])) > 1e-6) continue;
                if (cand[i] * per >= 30) return cand[i];
            }
            return range;
        }
    }
}
