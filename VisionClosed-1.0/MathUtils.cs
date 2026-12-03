namespace VisionClosed
{
    /// <summary>
    /// 数学工具：限幅等纯函数。消除 MainForm / PointPanel / OffsetChart 里的重复 Clamp。
    /// </summary>
    internal static class MathUtils
    {
        public static double Clamp(double v, double lo, double hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }

        public static int Clamp(int v, int lo, int hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }
    }
}
