using System;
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
    /// 所有方法先共用一道异常点剔除，再按选中的方法算，最后统一过「死区 → 增益 → 方向 → 单步限幅」。
    /// 工业闭环的三件套（死区/增益/单步上限）放在公共出口，而不是分散在各滤波方法里。
    /// </summary>
    public class OffsetFilter
    {
        private readonly List<Point2Df> _window = new List<Point2Df>();
        private readonly List<Point2Df> _clean = new List<Point2Df>();   //复用，别每窗都分配

        // 上一次实际发出的补偿值（已过增益/方向/限幅）：整窗全越限时拿它兜底
        private Point2Df _lastOut = new Point2Df(0, 0);
        private bool _lastValid;

        // 滤波器自身的反馈状态（测量域：未乘增益、未反转）。
        // 一阶滞后必须用它做反馈，不能拿 _lastOut —— 否则开了反向或增益后
        // y[n] = αx + (1-α)(−y[n-1]) 会自己来回振荡。
        private Point2Df _lastFiltered;
        private bool _lastFilteredValid;

        /// <summary>当前补偿方法</summary>
        public CompMethod Method { get; set; } = CompMethod.ExpSmoothing;

        /// <summary>平滑系数 α（0.1-1.0），越大越跟手，越小越平滑</summary>
        public double SmoothAlpha = 0.3;

        /// <summary>限幅半径：到原点距离超过它的突变点剔除；限幅平均还拿它做相邻跳变阈值</summary>
        public double LimitRadius = 50.0;

        /// <summary>死区：滤波后偏差的模长 ≤ 它就不修正（输出 0），避免追着噪声来回补。0 = 关</summary>
        public double Deadband;

        /// <summary>补偿系数：输出 = 偏差 × 系数，X、Y 各自独立。小于 1 相当于阻尼，抑制过冲。1 = 不缩放</summary>
        public double GainX = 1.0;
        public double GainY = 1.0;

        /// <summary>单步上限：单次补偿向量的模长上限，防止一次补过冲。0 = 不限</summary>
        public double MaxStep;

        /// <summary>附加偏置：限幅之后直接加到下发值上的固定修正，用来消除标定残留的零点偏差。不受单步限幅约束</summary>
        public double OffsetX;
        public double OffsetY;

        /// <summary>方向反转：输出取 −偏差。机床要「修正量」而不是「偏差」时必须打开</summary>
        public bool Invert;

        /// <summary>本批全部点被剔除，没有可用样本：保持上一输出、不要发送</summary>
        public bool LastSuppressed { get; private set; }

        /// <summary>本批落在死区内：输出 0（明确不修正），可以发送</summary>
        public bool LastInDeadband { get; private set; }

        /// <summary>当前攒了多少个偏差</summary>
        public int Pending { get { return _window.Count; } }

        public void Reset()
        {
            _window.Clear();
            _clean.Clear();
            _lastOut = new Point2Df(0, 0);
            _lastValid = false;
            _lastFiltered = new Point2Df(0, 0);
            _lastFilteredValid = false;
            LastSuppressed = false;
            LastInDeadband = false;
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
            LastSuppressed = false;
            LastInDeadband = false;

            // 统一前置：踢掉突变异常点
            _clean.Clear();
            double limit2 = LimitRadius > 0 ? LimitRadius * LimitRadius : double.MaxValue;
            for (int i = 0; i < window.Count; i++)
            {
                double x = window[i].x, y = window[i].y;
                double d2 = x * x + y * y;
                if (d2 > limit2) continue;
                _clean.Add(window[i]);
            }

            // 一个可用样本都没有：保持上一输出并且不发送，别拿越差点当补偿值发出去
            if (_clean.Count == 0)
            {
                LastSuppressed = true;
                return _lastValid ? _lastOut : new Point2Df(0f, 0f);
            }

            Point2Df raw;
            switch (Method)
            {
                case CompMethod.ExpSmoothing:
                    // 反馈用测量域状态 _lastFiltered，不是已过增益/反向的 _lastOut
                    raw = CompAlgorithms.ExpSmoothing(CompAlgorithms.Mean(_clean),
                                                      _lastFiltered, _lastFilteredValid, SmoothAlpha);
                    break;
                case CompMethod.LimitAverage:
                    raw = CompAlgorithms.LimitAverage(_clean, LimitRadius);
                    break;
                case CompMethod.TrimMedian:
                    raw = CompAlgorithms.TrimMedian(_clean);
                    break;
                default:
                    raw = CompAlgorithms.MovingAverage(_clean);
                    break;
            }
            _lastFiltered = raw;
            _lastFilteredValid = true;

            // 死区：偏差小到没有工艺意义，本批不做动态修正，只发固定偏置（若有）
            double mag = Math.Sqrt((double)raw.x * raw.x + (double)raw.y * raw.y);
            if (Deadband > 0 && mag <= Deadband)
            {
                LastInDeadband = true;
                _lastOut = new Point2Df((float)OffsetX, (float)OffsetY);
                _lastValid = true;
                return _lastOut;
            }

            double gx = raw.x * GainX;
            double gy = raw.y * GainY;
            if (Invert) { gx = -gx; gy = -gy; }

            // 单步限幅：按向量模长等比缩放，方向不变；只限动态补偿，附加偏置不受限
            if (MaxStep > 0)
            {
                double m2 = Math.Sqrt(gx * gx + gy * gy);
                if (m2 > MaxStep && m2 > 1e-12)
                {
                    double k = MaxStep / m2;
                    gx *= k;
                    gy *= k;
                }
            }

            // 附加偏置：最后直接加上，作为零点残差的固定修正
            gx += OffsetX;
            gy += OffsetY;

            _lastOut = new Point2Df((float)gx, (float)gy);
            _lastValid = true;
            return _lastOut;
        }
    }
}
