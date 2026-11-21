using System;

namespace VisionClosed
{
    /// <summary>
    /// 偏移点环形缓冲。左边大图和右边那几张小预览图共用同一份数据：
    /// 加一个点只存一次，各图自己重绘，不各自留一份历史。
    /// </summary>
    public class OffsetData
    {
        public const int Capacity = 240;        //历史长度，趋势和 CPK 表格都从这里取
        private const int AvgCapacity = 10;     //均值标记上限

        private readonly double[] _xs = new double[Capacity];
        private readonly double[] _ys = new double[Capacity];
        private readonly int[] _born = new int[Capacity];
        private int _head;
        private int _count;
        private int _frame;

        private readonly double[] _axs = new double[AvgCapacity];
        private readonly double[] _ays = new double[AvgCapacity];
        private int _aHead;
        private int _aCount;

        /// <summary>数据变了，各图自己重绘</summary>
        public event EventHandler Changed;

        public double[] Xs { get { return _xs; } }
        public double[] Ys { get { return _ys; } }
        public int[] Born { get { return _born; } }
        public double[] AvgXs { get { return _axs; } }
        public double[] AvgYs { get { return _ays; } }

        public int Count { get { return _count; } }
        public int AvgCount { get { return _aCount; } }
        public int Frame { get { return _frame; } }

        /// <summary>距最新点 back 步的环形下标（back = 0 就是最新）</summary>
        public int RingOf(int back)
        {
            return (_head - 1 - back + Capacity * 2) % Capacity;
        }

        /// <summary>均值点的环形下标</summary>
        public int AvgRingOf(int back)
        {
            return (_aHead - 1 - back + AvgCapacity * 2) % AvgCapacity;
        }

        /// <summary>坐标绝对上限：显示范围最大 ±10000，再大的点画到边界即可，
        /// 不钳住会让 GDI+ 收到超范围坐标直接抛 OverflowException。</summary>
        private const double MaxAbs = 10000.0;

        public void Add(double x, double y)
        {
            if (double.IsNaN(x) || double.IsInfinity(x) || double.IsNaN(y) || double.IsInfinity(y)) return;
            if (x > MaxAbs) x = MaxAbs; else if (x < -MaxAbs) x = -MaxAbs;
            if (y > MaxAbs) y = MaxAbs; else if (y < -MaxAbs) y = -MaxAbs;

            _xs[_head] = x;
            _ys[_head] = y;
            _born[_head] = _frame;
            _head = (_head + 1) % Capacity;
            if (_count < Capacity) _count++;
            _frame++;
            Raise();
        }

        public void AddAverage(double x, double y)
        {
            // (0,0) 是合法补偿值，调用方只在批次算出补偿时才进来，不再拿它当无效标记
            _axs[_aHead] = x;
            _ays[_aHead] = y;
            _aHead = (_aHead + 1) % AvgCapacity;
            if (_aCount < AvgCapacity) _aCount++;
            Raise();
        }

        public void Clear()
        {
            _count = 0;
            _head = 0;
            _aCount = 0;
            _aHead = 0;
            _frame = 0;
            Raise();
        }

        private void Raise()
        {
            EventHandler h = Changed;
            if (h != null) h(this, EventArgs.Empty);
        }
    }
}
