using Xunit;

namespace VisionClosed.Tests
{
    public class OffsetDataTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var data = new OffsetData();
            data.Add(1.0, 2.0);
            Assert.Equal(1, data.Count);
            data.Add(3.0, 4.0);
            Assert.Equal(2, data.Count);
        }

        [Fact]
        public void Add_IncrementsFrame()
        {
            var data = new OffsetData();
            data.Add(1.0, 2.0);
            Assert.Equal(1, data.Frame);
            data.Add(3.0, 4.0);
            Assert.Equal(2, data.Frame);
        }

        [Fact]
        public void Add_NaN_Ignored()
        {
            var data = new OffsetData();
            data.Add(double.NaN, 2.0);
            data.Add(1.0, double.NaN);
            Assert.Equal(0, data.Count);
        }

        [Fact]
        public void Add_Infinity_Ignored()
        {
            var data = new OffsetData();
            data.Add(double.PositiveInfinity, 2.0);
            data.Add(1.0, double.NegativeInfinity);
            Assert.Equal(0, data.Count);
        }

        [Fact]
        public void Add_ClampsToMaxAbs()
        {
            var data = new OffsetData();
            data.Add(20000.0, -20000.0);
            int idx = data.RingOf(0);
            Assert.Equal(10000.0, data.Xs[idx]);
            Assert.Equal(-10000.0, data.Ys[idx]);
        }

        [Fact]
        public void Add_RingBuffer_OverwritesOldest()
        {
            var data = new OffsetData();
            for (int i = 0; i < OffsetData.Capacity + 10; i++)
            {
                data.Add(i, i * 2);
            }
            Assert.Equal(OffsetData.Capacity, data.Count);
            int idx = data.RingOf(0);
            Assert.Equal(OffsetData.Capacity + 9, data.Xs[idx]);
        }

        [Fact]
        public void RingOf_Back0_ReturnsLatest()
        {
            var data = new OffsetData();
            data.Add(1.0, 2.0);
            data.Add(3.0, 4.0);
            int idx = data.RingOf(0);
            Assert.Equal(3.0, data.Xs[idx]);
            Assert.Equal(4.0, data.Ys[idx]);
        }

        [Fact]
        public void RingOf_Back1_ReturnsPrevious()
        {
            var data = new OffsetData();
            data.Add(1.0, 2.0);
            data.Add(3.0, 4.0);
            int idx = data.RingOf(1);
            Assert.Equal(1.0, data.Xs[idx]);
            Assert.Equal(2.0, data.Ys[idx]);
        }

        [Fact]
        public void AddAverage_IncreasesAvgCount()
        {
            var data = new OffsetData();
            data.AddAverage(1.0, 2.0);
            Assert.Equal(1, data.AvgCount);
        }

        [Fact]
        public void AddAverage_AcceptsZero()
        {
            var data = new OffsetData();
            data.AddAverage(0.0, 0.0);
            Assert.Equal(1, data.AvgCount);
            int idx = data.AvgRingOf(0);
            Assert.Equal(0.0, data.AvgXs[idx]);
        }

        [Fact]
        public void Clear_ResetsAllCounters()
        {
            var data = new OffsetData();
            data.Add(1.0, 2.0);
            data.AddAverage(3.0, 4.0);
            data.Clear();
            Assert.Equal(0, data.Count);
            Assert.Equal(0, data.AvgCount);
            Assert.Equal(0, data.Frame);
        }

        [Fact]
        public void Changed_EventFired()
        {
            var data = new OffsetData();
            int eventCount = 0;
            data.Changed += (s, e) => eventCount++;
            data.Add(1.0, 2.0);
            Assert.Equal(1, eventCount);
            data.AddAverage(3.0, 4.0);
            Assert.Equal(2, eventCount);
            data.Clear();
            Assert.Equal(3, eventCount);
        }
    }
}
