using System;
using System.Collections.Generic;

namespace VisionClosed
{
    /// <summary>二维点</summary>
    public struct Point2Df
    {
        public float X;
        public float Y;

        public Point2Df(float x, float y)
        {
            X = x;
            Y = y;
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

        // ── 角度通道：与 X/Y 完全同构的标量补偿（同批次、同方法、同参数语义）。
        // 收到的角度是实测值，永远正常参与计算；
        // 判定联动：XY 判 NG 的帧角度用 NaN 占位——帧照常占批次名额（与 XY 批次同帧完成），
        // 批内剔除不参与计算；算出的角度补偿值发不发由「发送角度补偿」勾选控制。──
        private readonly List<double> _angleWindow = new List<double>();
        private readonly List<double> _angleClean = new List<double>();  //复用，别每窗都分配
        private double _lastAngleOut;
        private bool _lastAngleValid;
        private double _lastAngleFiltered;
        private bool _lastAngleFilteredValid;

        /// <summary>当前补偿方法</summary>
        public CompMethod Method { get; set; } = CompMethod.ExpSmoothing;

        // ── 带校验的属性：赋值时自动 Clamp，防止外部写入非法值 ──

        private double _smoothAlpha = 0.3;
        /// <summary>平滑系数 α（0.1-1.0），越大越跟手，越小越平滑</summary>
        public double SmoothAlpha { get { return _smoothAlpha; } set { _smoothAlpha = MathUtils.Clamp(value, 0.1, 1.0); } }

        private double _limitRadius = 50.0;
        /// <summary>限幅半径：到原点距离超过它的突变点剔除；限幅平均还拿它做相邻跳变阈值</summary>
        public double LimitRadius { get { return _limitRadius; } set { _limitRadius = MathUtils.Clamp(value, 1.0, AppConstants.MaxParameterValue); } }

        private double _deadbandX;
        /// <summary>X 向死区：|X 偏差| ≤ 它就不补 X（该轴输出 0），避免追着噪声来回补。0 = 关</summary>
        public double DeadbandX { get { return _deadbandX; } set { _deadbandX = MathUtils.Clamp(value, 0.0, AppConstants.MaxParameterValue); } }

        private double _deadbandY;
        /// <summary>Y 向死区：同上，只管 Y 轴；两轴噪声水平不同就分别设。0 = 关</summary>
        public double DeadbandY { get { return _deadbandY; } set { _deadbandY = MathUtils.Clamp(value, 0.0, AppConstants.MaxParameterValue); } }

        private double _gainX = 1.0;
        /// <summary>补偿系数 X：输出 = 偏差 × 系数。小于 1 相当于阻尼，抑制过冲。1 = 不缩放</summary>
        public double GainX { get { return _gainX; } set { _gainX = MathUtils.Clamp(value, 0.2, 1.0); } }

        private double _gainY = 1.0;
        /// <summary>补偿系数 Y：同 GainX</summary>
        public double GainY { get { return _gainY; } set { _gainY = MathUtils.Clamp(value, 0.2, 1.0); } }

        private double _maxStep;
        /// <summary>单步上限：单次补偿向量的模长上限，防止一次补过冲。0 = 不限</summary>
        public double MaxStep { get { return _maxStep; } set { _maxStep = MathUtils.Clamp(value, 0.0, AppConstants.MaxParameterValue); } }

        private double _rejectX;
        /// <summary>
        /// 拦截阈值 X（mm）：|偏移x| 超过它，该帧本点位整路不接入计算。0 = 该轴不拦截
        /// </summary>
        public double RejectX { get { return _rejectX; } set { _rejectX = MathUtils.Clamp(value, 0.0, AppConstants.MaxParameterValue); } }

        private double _rejectY;
        /// <summary>拦截阈值 Y（mm）：同 RejectX</summary>
        public double RejectY { get { return _rejectY; } set { _rejectY = MathUtils.Clamp(value, 0.0, AppConstants.MaxParameterValue); } }

        private double _offsetX;
        /// <summary>附加偏置 X：限幅之后直接加到下发值上的固定修正。不受单步限幅约束</summary>
        public double OffsetX { get { return _offsetX; } set { _offsetX = MathUtils.Clamp(value, -AppConstants.MaxParameterValue, AppConstants.MaxParameterValue); } }

        private double _offsetY;
        /// <summary>附加偏置 Y：同 OffsetX</summary>
        public double OffsetY { get { return _offsetY; } set { _offsetY = MathUtils.Clamp(value, -AppConstants.MaxParameterValue, AppConstants.MaxParameterValue); } }

        // ── 角度通道独立参数 ──

        private double _angleDeadband;
        /// <summary>角度死区：滤波后角度偏差的绝对值 ≤ 它就不修正（输出 0）。0 = 关</summary>
        public double AngleDeadband { get { return _angleDeadband; } set { _angleDeadband = MathUtils.Clamp(value, 0.0, AppConstants.MaxParameterValue); } }

        private double _angleGain = 1.0;
        /// <summary>角度系数：角度输出 = 角度偏差 × 它</summary>
        public double AngleGain { get { return _angleGain; } set { _angleGain = MathUtils.Clamp(value, 0.2, 1.0); } }

        private double _angleOffset;
        /// <summary>角度附加偏置：直接加在角度输出上的固定修正，不受角度单步限幅约束</summary>
        public double AngleOffset { get { return _angleOffset; } set { _angleOffset = MathUtils.Clamp(value, -AppConstants.MaxParameterValue, AppConstants.MaxParameterValue); } }

        private double _angleMaxStep;
        /// <summary>角度单步上限：单次角度输出的绝对值上限。0 = 不限</summary>
        public double AngleMaxStep { get { return _angleMaxStep; } set { _angleMaxStep = MathUtils.Clamp(value, 0.0, AppConstants.MaxParameterValue); } }

        private double _angleReject;
        /// <summary>
        /// 拦截阈值（角度）：|实测角度| 超过它，判定本帧角度不可信（定位失败/野值），
        /// 该帧本点位角度按 NG 占位进批（占批次名额、批内剔除不参与计算，与 XY 判定联动同口径）。0 = 不拦截
        /// </summary>
        public double AngleReject { get { return _angleReject; } set { _angleReject = MathUtils.Clamp(value, 0.0, AppConstants.MaxParameterValue); } }

        /// <summary>方向反转：输出取 −偏差。机床要「修正量」而不是「偏差」时必须打开</summary>
        public bool Invert;

        /// <summary>本批全部点被剔除，没有可用样本：保持上一输出、不要发送</summary>
        public bool LastSuppressed { get; private set; }

        /// <summary>本批落在死区内：输出 0（明确不修正），可以发送</summary>
        public bool LastInDeadband { get; private set; }


        /// <summary>角度通道本批全部点被剔除：保持上一角度输出</summary>
        public bool LastAngleSuppressed { get; private set; }

        /// <summary>角度通道是否已有算出的输出（Reset 后为 false）</summary>
        public bool LastAngleValid { get { return _lastAngleValid; } }

        /// <summary>角度通道本批落在死区内：角度输出 0</summary>
        public bool LastAngleInDeadband { get; private set; }

        /// <summary>角度通道当前攒了多少个值（含 NG 占位帧，与 XY 的 Pending 同步增长）</summary>
        public int PendingAngle { get { return _angleWindow.Count; } }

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
            _angleWindow.Clear();
            _angleClean.Clear();
            _lastAngleOut = 0;
            _lastAngleValid = false;
            _lastAngleFiltered = 0;
            _lastAngleFilteredValid = false;
            LastAngleSuppressed = false;
            LastAngleInDeadband = false;
        }

        /// <summary>送一个偏差值，攒满 windowSize 个返回 true 并给出补偿值（默认按有效点处理，兼容旧调用）。</summary>
        public bool TryAdd(Point2Df offset, int windowSize, out Point2Df comp)
        {
            return TryAdd(offset, true, windowSize, out comp);
        }

        /// <summary>
        /// 送一个偏差值，攒满 windowSize 个返回 true 并给出补偿值。
        /// 判定联动：valid=false（XY 判 NG）的帧用 NaN 占位——帧照常占批次名额，保证与角度批次
        /// 同一帧完成；批内剔除不参与计算（NG 点数照记，只是不污染补偿值）。
        /// </summary>
        public bool TryAdd(Point2Df offset, bool valid, int windowSize, out Point2Df comp)
        {
            comp = new Point2Df(0f, 0f);
            if (windowSize < 2) windowSize = 2;

            _window.Add(valid ? offset : new Point2Df(float.NaN, float.NaN));
            if (_window.Count < windowSize) return false;

            comp = Compute(_window);
            _window.Clear();
            return true;
        }

        /// <summary>
        /// 送一个角度值，攒满 windowSize 个返回 true 并给出角度补偿值。
        /// 与 X/Y 同批次（同一采样数量）、同补偿方法、同一道「死区→增益→反向→单步限幅→偏置」出口；
        /// 死区/系数/偏置/单步限幅用角度自己的参数（AngleDeadband/AngleGain/AngleOffset/AngleMaxStep）。
        /// 判定联动：valid=false（XY 判 NG）的角度用 NaN 占位——帧照常占批次名额，保证与 XY 批次
        /// 同一帧完成；批内剔除不参与计算。
        /// </summary>
        public bool TryAddAngle(double angle, bool valid, int windowSize, out double comp)
        {
            comp = 0;
            if (windowSize < 2) windowSize = 2;

            _angleWindow.Add(valid ? angle : double.NaN);
            if (_angleWindow.Count < windowSize) return false;

            comp = ComputeAngle(_angleWindow);
            _angleWindow.Clear();
            return true;
        }

        /// <summary>角度通道计算：与 Compute 逐段对应。</summary>
        private double ComputeAngle(List<double> window)
        {
            LastAngleSuppressed = false;
            LastAngleInDeadband = false;

            // 统一前置：踢掉异常点
            FilterScalarOutliers(window, _angleClean, LimitRadius);

            // 一个可用样本都没有：保持上一角度输出
            if (_angleClean.Count == 0)
            {
                LastAngleSuppressed = true;
                return _lastAngleValid ? _lastAngleOut : 0;
            }

            double raw;
            switch (Method)
            {
                case CompMethod.ExpSmoothing:
                    raw = CompAlgorithms.ExpSmoothingS(CompAlgorithms.MeanS(_angleClean),
                                                       _lastAngleFiltered, _lastAngleFilteredValid, SmoothAlpha);
                    break;
                case CompMethod.LimitAverage:
                    raw = CompAlgorithms.LimitAverageS(_angleClean, LimitRadius);
                    break;
                case CompMethod.TrimMedian:
                    raw = CompAlgorithms.TrimMedianS(_angleClean);
                    break;
                default:
                    raw = CompAlgorithms.MovingAverageS(_angleClean);
                    break;
            }
            _lastAngleFiltered = raw;
            _lastAngleFilteredValid = true;

            // 使用公共输出管线
            double a = ApplyScalarPipeline(raw, AngleDeadband, AngleGain, AngleMaxStep, AngleOffset, out bool inDeadband);
            LastAngleInDeadband = inDeadband;

            _lastAngleOut = a;
            _lastAngleValid = true;
            return a;
        }

        /// <summary>
        /// 标量输出管线：死区 → 增益 → 反向 → 单步限幅 → 偏置。
        /// 角度通道专用（XY 通道有向量逻辑，不走这里）。
        /// </summary>
        private double ApplyScalarPipeline(double raw, double deadband, double gain,
            double maxStep, double offset, out bool inDeadband)
        {
            inDeadband = false;

            // 死区
            if (deadband > 0 && Math.Abs(raw) <= deadband)
            {
                inDeadband = true;
                return offset; // 死区内只输出偏置
            }

            // 增益
            double result = raw * gain;

            // 反向
            if (Invert) result = -result;

            // 单步限幅
            if (maxStep > 0 && Math.Abs(result) > maxStep)
                result = Math.Sign(result) * maxStep;

            // 偏置
            result += offset;

            return result;
        }

        /// <summary>
        /// 过滤标量窗口中的异常值：移除 NaN 和超过限幅半径的值。
        /// </summary>
        private void FilterScalarOutliers(List<double> window, List<double> clean, double limit)
        {
            clean.Clear();
            for (int i = 0; i < window.Count; i++)
            {
                double v = window[i];
                if (double.IsNaN(v)) continue;
                if (Math.Abs(v) > limit) continue;
                clean.Add(v);
            }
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
                double x = window[i].X, y = window[i].Y;
                if (float.IsNaN(window[i].X) || float.IsNaN(window[i].Y)) continue;   //NG 占位帧，剔除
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

            // 死区：X、Y 各自独立判（两轴噪声通常不一样，用合成模长会互相牵连）
            // 两轴都进死区 → 本批不做动态修正，只发固定偏置；单轴进死区 → 该轴补 0，另一轴照补
            bool dbX = DeadbandX > 0 && Math.Abs(raw.X) <= DeadbandX;
            bool dbY = DeadbandY > 0 && Math.Abs(raw.Y) <= DeadbandY;
            if (dbX && dbY)
            {
                LastInDeadband = true;
                _lastOut = new Point2Df((float)OffsetX, (float)OffsetY);
                _lastValid = true;
                return _lastOut;
            }

            double gx = (dbX ? 0 : raw.X) * GainX;
            double gy = (dbY ? 0 : raw.Y) * GainY;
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
