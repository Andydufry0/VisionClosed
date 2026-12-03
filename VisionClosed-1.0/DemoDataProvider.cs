using System;

namespace VisionClosed
{
    /// <summary>
    /// 演示数据生成器：根据两个点位的判定范围生成模拟报文。
    /// 独立出来避免 MainForm 膨胀，且演示逻辑集中便于调整。
    /// </summary>
    internal class DemoDataProvider
    {
        private const int IntervalMs = 300;
        private const double SpreadRatio = 0.6;       // 散布占判定范围的 60%
        private const double NgOutRatio = 0.8;        // NG 注入时偏移量占散布的 80%
        private const int NgPercent1 = 8;             // 点位 1 NG 注入概率 8%
        private const int NgPercent2 = 12;            // 点位 2 NG 注入概率 12%
        private const int NoProductPerMille = 15;     // 无产品帧概率 15‰
        private const int ExtremePerMille = 20;       // 极限值帧概率 20‰
        private const double AngleRange1 = 1.2;       // 点位 1 演示角度范围 ±0.6°
        private const double AngleRange2 = 1.5;       // 点位 2 演示角度范围 ±0.75°

        private readonly Random _rnd = new Random(12345);
        private readonly PointPanel[] _pts;

        public DemoDataProvider(PointPanel[] pts)
        {
            _pts = pts;
        }

        /// <summary>定时器间隔</summary>
        public static int Interval { get { return IntervalMs; } }

        /// <summary>生成一帧演示数据</summary>
        public VisionFrame Generate()
        {
            double cx0 = (_pts[0].XLower + _pts[0].XUpper) / 2;
            double cy0 = (_pts[0].YLower + _pts[0].YUpper) / 2;
            double sx0 = (_pts[0].XUpper - _pts[0].XLower) * SpreadRatio;
            double sy0 = (_pts[0].YUpper - _pts[0].YLower) * SpreadRatio;

            double cx1 = (_pts[1].XLower + _pts[1].XUpper) / 2;
            double cy1 = (_pts[1].YLower + _pts[1].YUpper) / 2;
            double sx1 = (_pts[1].XUpper - _pts[1].XLower) * SpreadRatio;
            double sy1 = (_pts[1].YUpper - _pts[1].YLower) * SpreadRatio;

            VisionFrame f = new VisionFrame();
            f.X1 = (float)(cx0 + (_rnd.NextDouble() - 0.5) * sx0);
            f.Y1 = (float)(cy0 + (_rnd.NextDouble() - 0.5) * sy0);
            f.X2 = (float)(cx1 + (_rnd.NextDouble() - 0.5) * sx1);
            f.Y2 = (float)(cy1 + (_rnd.NextDouble() - 0.5) * sy1);
            f.HasPoint2 = true;
            f.A1 = (float)((_rnd.NextDouble() - 0.5) * AngleRange1);
            f.A2 = (float)((_rnd.NextDouble() - 0.5) * AngleRange2);

            // 注入少量 NG 帧
            if (_rnd.Next(100) < NgPercent1)
            {
                f.X1 += (float)(sx0 * NgOutRatio);
                f.Y1 += (float)(sy0 * NgOutRatio);
            }
            if (_rnd.Next(100) < NgPercent2)
            {
                f.X2 += (float)(sx1 * NgOutRatio);
                f.Y2 += (float)(sy1 * NgOutRatio);
            }

            bool ok1 = _pts[0].InXyRange(f.X1, f.Y1);
            bool ok2 = _pts[1].InXyRange(f.X2, f.Y2);

            // 偶尔无产品帧
            if (_rnd.Next(1000) < NoProductPerMille)
                f.Flag = 3;
            else
                f.Flag = (ok1 && ok2) ? 1 : 2;

            // 偶尔极限值（验证哨兵值过滤）
            if (_rnd.Next(1000) < ExtremePerMille)
            {
                if (_rnd.Next(2) == 0) { f.X1 = -99999999f; f.Y1 = -AppConstants.InvalidValueThreshold; }
                else { f.X1 = AppConstants.InvalidValueThreshold; f.Y1 = 99999999f; }
                if (_rnd.Next(2) == 0) { f.X2 = -9999f; f.Y2 = -99999999f; }
                f.Flag = 0;
            }

            return f;
        }
    }
}
