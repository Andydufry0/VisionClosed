using System;
using System.Collections.Generic;

namespace VisionClosed
{
    /// <summary>补偿方法枚举：工控经典的十种软件滤波法里挑的四条</summary>
    public enum CompMethod
    {
        /// <summary>一阶滞后滤波（惯性滤波）：y[n] = α*x[n] + (1-α)*y[n-1]，α 越大越跟手</summary>
        ExpSmoothing = 0,
        /// <summary>限幅平均滤波：剔除越限点后，相邻跳变过大的点按前一点限幅，再取平均</summary>
        LimitAverage = 1,
        /// <summary>中位值平均滤波（防脉冲干扰平均滤波）：X、Y 各去一个最大一个最小，余点平均</summary>
        TrimMedian = 2,
        /// <summary>递推平均滤波：窗口内算术平均，每批输出一次</summary>
        MovingAverage = 3,
    }

    /// <summary>
    /// 补偿算法集合。每个方法接收窗口内的偏差值序列，返回滤波后的补偿值。
    /// 窗口都很短（几个到几十个点），全部当场算，不留额外缓冲。
    /// </summary>
    public static class CompAlgorithms
    {
        /// <summary>
        /// 一阶滞后（惯性）滤波：y[n] = α * x[n] + (1-α) * y[n-1]
        /// α 越大越跟手，越小越平滑。首帧 hasPrev=false 时直接用输入，避免从原点慢慢爬。
        /// </summary>
        public static Point2Df ExpSmoothing(Point2Df current, Point2Df prev, bool hasPrev, double alpha)
        {
            if (alpha < 0.01) alpha = 0.01;
            if (alpha > 1.0) alpha = 1.0;
            if (!hasPrev) return current;

            double x = alpha * current.X + (1 - alpha) * prev.X;
            double y = alpha * current.Y + (1 - alpha) * prev.Y;
            return new Point2Df((float)x, (float)y);
        }

        /// <summary>
        /// 限幅平均：窗口内相邻两点（相对各自「原始前一点」）跳变超过 Δ 时，该点钳回前值，
        /// 再对处理后的序列取算术平均。Δ 复用限幅半径，不另加参数。
        /// 判定基准用原始前一点而不是已限幅的点，否则一个离群点会把后面整串拖住（级联粘滞）。
        /// </summary>
        public static Point2Df LimitAverage(List<Point2Df> window, double limitRadius)
        {
            if (window.Count == 0) return new Point2Df(0, 0);

            double limit2 = limitRadius > 0 ? limitRadius * limitRadius : double.MaxValue;
            double sx = window[0].X, sy = window[0].Y;
            for (int i = 1; i < window.Count; i++)
            {
                double x = window[i].X, y = window[i].Y;
                double dx = x - window[i - 1].X, dy = y - window[i - 1].Y;
                if (dx * dx + dy * dy > limit2)   //相对原始前一点跳变过大，钳回前值
                {
                    x = window[i - 1].X;
                    y = window[i - 1].Y;
                }
                sx += x;
                sy += y;
            }
            return new Point2Df((float)(sx / window.Count), (float)(sy / window.Count));
        }

        /// <summary>
        /// 中位值平均（防脉冲干扰平均滤波）：X、Y 分量各自排序，去掉一个最大、一个最小，
        /// 余下的求平均。点太少（≤2）去极值没意义，直接算术平均。
        /// </summary>
        public static Point2Df TrimMedian(List<Point2Df> window)
        {
            int n = window.Count;
            if (n == 0) return new Point2Df(0, 0);
            if (n <= 2) return Mean(window);

            double[] xs = new double[n];
            double[] ys = new double[n];
            for (int i = 0; i < n; i++) { xs[i] = window[i].X; ys[i] = window[i].Y; }
            Array.Sort(xs);
            Array.Sort(ys);

            double sx = 0, sy = 0;
            for (int i = 1; i < n - 1; i++) { sx += xs[i]; sy += ys[i]; }
            int count = n - 2;
            return new Point2Df((float)(sx / count), (float)(sy / count));
        }

        /// <summary>递推平均：窗口内简单算术平均，每批输出一次。</summary>
        public static Point2Df MovingAverage(List<Point2Df> window)
        {
            return Mean(window);
        }

        /// <summary>算术平均</summary>
        public static Point2Df Mean(List<Point2Df> window)
        {
            int n = window.Count;
            if (n == 0) return new Point2Df(0, 0);
            double sx = 0, sy = 0;
            for (int i = 0; i < n; i++) { sx += window[i].X; sy += window[i].Y; }
            return new Point2Df((float)(sx / n), (float)(sy / n));
        }

        // ── 标量（角度）版本：与上面 Point2Df 版本一一对应，同一套方法同一条管线 ──

        /// <summary>一阶滞后滤波（角度）：y[n] = α*x[n] + (1-α)*y[n-1]</summary>
        public static double ExpSmoothingS(double current, double prev, bool hasPrev, double alpha)
        {
            if (alpha < 0.01) alpha = 0.01;
            if (alpha > 1.0) alpha = 1.0;
            if (!hasPrev) return current;
            return alpha * current + (1 - alpha) * prev;
        }

        /// <summary>
        /// 限幅平均滤波（角度）：相邻两点相对各自「原始前一点」跳变超过 Δ 时钳回前值，再取平均。
        /// 判定基准用原始前一点而不是已限幅的点，与 X/Y 版本同一口径。
        /// </summary>
        public static double LimitAverageS(List<double> window, double limitRadius)
        {
            if (window.Count == 0) return 0;

            double limit = limitRadius > 0 ? limitRadius : double.MaxValue;
            double s = window[0];
            for (int i = 1; i < window.Count; i++)
            {
                double a = window[i];
                if (Math.Abs(a - window[i - 1]) > limit)   //相对原始前一点跳变过大，钳回前值
                    a = window[i - 1];
                s += a;
            }
            return s / window.Count;
        }

        /// <summary>中位值平均滤波（角度）：排序后去一个最大一个最小，余点平均；点太少直接算术平均。</summary>
        public static double TrimMedianS(List<double> window)
        {
            int n = window.Count;
            if (n == 0) return 0;
            if (n <= 2) return MeanS(window);

            double[] vs = new double[n];
            for (int i = 0; i < n; i++) vs[i] = window[i];
            Array.Sort(vs);

            double s = 0;
            for (int i = 1; i < n - 1; i++) s += vs[i];
            return s / (n - 2);
        }

        /// <summary>递推平均滤波（角度）：窗口内算术平均，每批输出一次。</summary>
        public static double MovingAverageS(List<double> window)
        {
            return MeanS(window);
        }

        /// <summary>算术平均（角度）</summary>
        public static double MeanS(List<double> window)
        {
            int n = window.Count;
            if (n == 0) return 0;
            double s = 0;
            for (int i = 0; i < n; i++) s += window[i];
            return s / n;
        }
    }

    /// <summary>补偿方法的展示名（CSV 日志与参数弹窗共用这一份，改名字只改这里）</summary>
    public static class CompMethodText
    {
        public static readonly string[] Names =
        {
            "一阶滞后滤波", "限幅平均", "中位值平均", "递推平均"
        };

        public static string Of(CompMethod m)
        {
            int i = (int)m;
            return i >= 0 && i < Names.Length ? Names[i] : "";
        }
    }
}
