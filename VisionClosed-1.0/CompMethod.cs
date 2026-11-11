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

            double x = alpha * current.x + (1 - alpha) * prev.x;
            double y = alpha * current.y + (1 - alpha) * prev.y;
            return new Point2Df((float)x, (float)y);
        }

        /// <summary>
        /// 限幅平均：窗口内相邻两点跳变超过 Δ 时，后一点沿用前一点（限幅滤波），
        /// 再对处理后的序列取算术平均。Δ 复用限幅半径，不另加参数。
        /// </summary>
        public static Point2Df LimitAverage(List<Point2Df> window, double limitRadius)
        {
            if (window.Count == 0) return new Point2Df(0, 0);

            double limit2 = limitRadius > 0 ? limitRadius * limitRadius : double.MaxValue;
            double sx = window[0].x, sy = window[0].y;
            double px = sx, py = sy;
            for (int i = 1; i < window.Count; i++)
            {
                double x = window[i].x, y = window[i].y;
                double dx = x - px, dy = y - py;
                if (dx * dx + dy * dy > limit2) { x = px; y = py; }   //跳变过大，按前一点限幅
                sx += x;
                sy += y;
                px = x;
                py = y;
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
            for (int i = 0; i < n; i++) { xs[i] = window[i].x; ys[i] = window[i].y; }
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
            for (int i = 0; i < n; i++) { sx += window[i].x; sy += window[i].y; }
            return new Point2Df((float)(sx / n), (float)(sy / n));
        }

        /// <summary>取窗口内离原点最近的点，全越限时兜底</summary>
        internal static Point2Df Nearest(List<Point2Df> window)
        {
            Point2Df best = window[0];
            double best2 = (double)best.x * best.x + (double)best.y * best.y;
            for (int i = 1; i < window.Count; i++)
            {
                double d2 = (double)window[i].x * window[i].x + (double)window[i].y * window[i].y;
                if (d2 < best2) { best2 = d2; best = window[i]; }
            }
            return best;
        }
    }
}
