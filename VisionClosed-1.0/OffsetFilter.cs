using System.Collections.Generic;

namespace VisionClosed
{
    /// <summary>二维点</summary>
    public struct Point2Df
    {
        public float x;
        public float y;

        public Point2Df(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }

    /// <summary>
    /// 补偿计算器：攒够「采样数量」个偏差算一次补偿值（批次补偿）。
    /// 所有方法先共用一道异常点剔除，再按选中的方法算。
    /// </summary>
    public class OffsetFilter
    {
        private readonly List<Point2Df> _window = new List<Point2Df>();
        private readonly List<Point2Df> _clean = new List<Point2Df>();   //复用，别每窗都分配

        // 上一次有效补偿输出：一阶滞后拿它做反馈，整窗越限时拿它兜底
        private Point2Df _lastOut = new Point2Df(0, 0);
        private bool _lastValid;

        /// <summary>当前补偿方法</summary>
        public CompMethod Method { get; set; } = CompMethod.ExpSmoothing;

        /// <summary>平滑系数 α（0.1-1.0），越大越跟手，越小越平滑</summary>
        public double SmoothAlpha = 0.3;

        /// <summary>限幅半径：到原点距离超过它的突变点剔除；限幅平均还拿它做相邻跳变阈值</summary>
        public double LimitRadius = 50.0;

        /// <summary>当前攒了多少个偏差</summary>
        public int Pending { get { return _window.Count; } }

        public void Reset()
        {
            _window.Clear();
            _clean.Clear();
            _lastOut = new Point2Df(0, 0);
            _lastValid = false;
        }

        /// <summary>送一个偏差值，攒满 windowSize 个返回 true 并给出补偿值。</summary>
        public bool TryAdd(Point2Df offset, int windowSize, out Point2Df comp)
        {
            comp = new Point2Df(0f, 0f);
            if (windowSize < 2) windowSize = 2;

            _window.Add(offset);
            if (_window.Count < windowSize) return false;

            comp = Compute(_window);
            _window.Clear();
            return true;
        }

        private Point2Df Compute(List<Point2Df> window)
        {
            // 统一前置：踢掉突变异常点，合法点一个不丢
            _clean.Clear();
            double limit2 = LimitRadius > 0 ? LimitRadius * LimitRadius : double.MaxValue;
            for (int i = 0; i < window.Count; i++)
            {
                double x = window[i].x, y = window[i].y;
                if (x * x + y * y > limit2) continue;
                _clean.Add(window[i]);
            }
            if (_clean.Count == 0) return _lastValid ? _lastOut : CompAlgorithms.Nearest(window);

            Point2Df result;
            switch (Method)
            {
                case CompMethod.ExpSmoothing:
                    result = CompAlgorithms.ExpSmoothing(CompAlgorithms.Mean(_clean), _lastOut, _lastValid, SmoothAlpha);
                    break;
                case CompMethod.LimitAverage:
                    result = CompAlgorithms.LimitAverage(_clean, LimitRadius);
                    break;
                case CompMethod.TrimMedian:
                    result = CompAlgorithms.TrimMedian(_clean);
                    break;
                default:
                    result = CompAlgorithms.MovingAverage(_clean);
                    break;
            }

            _lastOut = result;
            _lastValid = true;
            return result;
        }
    }
}
