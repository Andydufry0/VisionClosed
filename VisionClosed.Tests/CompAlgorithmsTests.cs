using System;
using System.Collections.Generic;
using Xunit;

namespace VisionClosed.Tests
{
    public class CompAlgorithmsTests
    {
        // ── Mean ──

        [Fact]
        public void Mean_EmptyList_ReturnsZero()
        {
            var list = new List<Point2Df>();
            var result = CompAlgorithms.Mean(list);
            Assert.Equal(0f, result.X);
            Assert.Equal(0f, result.Y);
        }

        [Fact]
        public void Mean_SinglePoint_ReturnsSamePoint()
        {
            var list = new List<Point2Df> { new Point2Df(3f, 4f) };
            var result = CompAlgorithms.Mean(list);
            Assert.Equal(3f, result.X);
            Assert.Equal(4f, result.Y);
        }

        [Fact]
        public void Mean_MultiplePoints_ReturnsAverage()
        {
            var list = new List<Point2Df>
            {
                new Point2Df(1f, 2f),
                new Point2Df(3f, 4f),
                new Point2Df(5f, 6f)
            };
            var result = CompAlgorithms.Mean(list);
            Assert.Equal(3f, result.X); // (1+3+5)/3
            Assert.Equal(4f, result.Y); // (2+4+6)/3
        }

        // ── ExpSmoothing ──

        [Fact]
        public void ExpSmoothing_NoPrevious_ReturnsCurrent()
        {
            var current = new Point2Df(5f, 10f);
            var prev = new Point2Df(0f, 0f);
            var result = CompAlgorithms.ExpSmoothing(current, prev, hasPrev: false, alpha: 0.3);
            Assert.Equal(5f, result.X);
            Assert.Equal(10f, result.Y);
        }

        [Fact]
        public void ExpSmoothing_AlphaOne_ReturnsCurrent()
        {
            var current = new Point2Df(5f, 10f);
            var prev = new Point2Df(1f, 2f);
            var result = CompAlgorithms.ExpSmoothing(current, prev, hasPrev: true, alpha: 1.0);
            Assert.Equal(5f, result.X); // 1.0*5 + 0.0*1 = 5
            Assert.Equal(10f, result.Y);
        }

        [Fact]
        public void ExpSmoothing_AlphaZero_ReturnsPrevious()
        {
            var current = new Point2Df(5f, 10f);
            var prev = new Point2Df(1f, 2f);
            var result = CompAlgorithms.ExpSmoothing(current, prev, hasPrev: true, alpha: 0.01); // 被钳位到 0.01
            // 0.01*5 + 0.99*1 = 0.05 + 0.99 = 1.04
            Assert.InRange(result.X, 1.0f, 1.1f);
        }

        [Fact]
        public void ExpSmoothing_AlphaHalf_AveragesCorrectly()
        {
            var current = new Point2Df(10f, 20f);
            var prev = new Point2Df(6f, 8f);
            var result = CompAlgorithms.ExpSmoothing(current, prev, hasPrev: true, alpha: 0.5);
            Assert.Equal(8f, result.X);  // 0.5*10 + 0.5*6 = 8
            Assert.Equal(14f, result.Y); // 0.5*20 + 0.5*8 = 14
        }

        // ── LimitAverage ──

        [Fact]
        public void LimitAverage_EmptyList_ReturnsZero()
        {
            var list = new List<Point2Df>();
            var result = CompAlgorithms.LimitAverage(list, 5.0);
            Assert.Equal(0f, result.X);
            Assert.Equal(0f, result.Y);
        }

        [Fact]
        public void LimitAverage_NoJumps_ReturnsMean()
        {
            var list = new List<Point2Df>
            {
                new Point2Df(1f, 1f),
                new Point2Df(2f, 2f),
                new Point2Df(3f, 3f)
            };
            var result = CompAlgorithms.LimitAverage(list, 5.0);
            Assert.Equal(2f, result.X);
            Assert.Equal(2f, result.Y);
        }

        [Fact]
        public void LimitAverage_WithJump_ClampsToPrevious()
        {
            var list = new List<Point2Df>
            {
                new Point2Df(1f, 1f),
                new Point2Df(2f, 2f),
                new Point2Df(100f, 100f), // 跳变过大，被钳回 (2,2)
                new Point2Df(3f, 3f)      // 比较原始前一点 (100,100)，也被钳回 (100,100)
            };
            var result = CompAlgorithms.LimitAverage(list, 5.0);
            // 序列变为: (1,1), (2,2), (2,2), (100,100) -> 平均 (26.25, 26.25)
            // 注意：判定基准用原始前一点，避免级联粘滞
            Assert.Equal(26.25f, result.X);
            Assert.Equal(26.25f, result.Y);
        }

        // ── TrimMedian ──

        [Fact]
        public void TrimMedian_EmptyList_ReturnsZero()
        {
            var list = new List<Point2Df>();
            var result = CompAlgorithms.TrimMedian(list);
            Assert.Equal(0f, result.X);
            Assert.Equal(0f, result.Y);
        }

        [Fact]
        public void TrimMedian_TwoPoints_ReturnsMean()
        {
            var list = new List<Point2Df>
            {
                new Point2Df(2f, 4f),
                new Point2Df(6f, 8f)
            };
            var result = CompAlgorithms.TrimMedian(list);
            Assert.Equal(4f, result.X); // (2+6)/2
            Assert.Equal(6f, result.Y); // (4+8)/2
        }

        [Fact]
        public void TrimMedian_FourPoints_RemovesMinMax()
        {
            var list = new List<Point2Df>
            {
                new Point2Df(1f, 10f),  // min X
                new Point2Df(5f, 5f),
                new Point2Df(5f, 5f),
                new Point2Df(10f, 1f)   // max X, min Y
            };
            var result = CompAlgorithms.TrimMedian(list);
            // X: 去 1 和 10，余 5,5 -> 5
            // Y: 去 1 和 10，余 5,5 -> 5
            Assert.Equal(5f, result.X);
            Assert.Equal(5f, result.Y);
        }

        // ── MovingAverage ──

        [Fact]
        public void MovingAverage_SameAsMean()
        {
            var list = new List<Point2Df>
            {
                new Point2Df(1f, 2f),
                new Point2Df(3f, 4f),
                new Point2Df(5f, 6f)
            };
            var ma = CompAlgorithms.MovingAverage(list);
            var mean = CompAlgorithms.Mean(list);
            Assert.Equal(mean.X, ma.X);
            Assert.Equal(mean.Y, ma.Y);
        }

        // ── 标量（角度）版本 ──

        [Fact]
        public void MeanS_EmptyList_ReturnsZero()
        {
            var list = new List<double>();
            Assert.Equal(0.0, CompAlgorithms.MeanS(list));
        }

        [Fact]
        public void MeanS_MultipleValues_ReturnsAverage()
        {
            var list = new List<double> { 1.0, 2.0, 3.0, 4.0 };
            Assert.Equal(2.5, CompAlgorithms.MeanS(list));
        }

        [Fact]
        public void ExpSmoothingS_NoPrevious_ReturnsCurrent()
        {
            Assert.Equal(5.0, CompAlgorithms.ExpSmoothingS(5.0, 1.0, hasPrev: false, alpha: 0.3));
        }

        [Fact]
        public void ExpSmoothingS_AlphaHalf_AveragesCorrectly()
        {
            // 0.5*10 + 0.5*6 = 8
            Assert.Equal(8.0, CompAlgorithms.ExpSmoothingS(10.0, 6.0, hasPrev: true, alpha: 0.5));
        }

        [Fact]
        public void LimitAverageS_NoJumps_ReturnsMean()
        {
            var list = new List<double> { 1.0, 2.0, 3.0 };
            Assert.Equal(2.0, CompAlgorithms.LimitAverageS(list, 5.0));
        }

        [Fact]
        public void LimitAverageS_WithJump_ClampsToPrevious()
        {
            var list = new List<double> { 1.0, 2.0, 100.0, 3.0 }; // 100 被钳回 2, 3 比较原始 100 也被钳回 100
            // 序列变为: 1, 2, 2, 100 -> 平均 26.25
            Assert.Equal(26.25, CompAlgorithms.LimitAverageS(list, 5.0));
        }

        [Fact]
        public void TrimMedianS_FourValues_RemovesMinMax()
        {
            var list = new List<double> { 1.0, 5.0, 5.0, 10.0 };
            // 去 1 和 10，余 5,5 -> 5
            Assert.Equal(5.0, CompAlgorithms.TrimMedianS(list));
        }

        [Fact]
        public void MovingAverageS_SameAsMeanS()
        {
            var list = new List<double> { 1.0, 2.0, 3.0 };
            Assert.Equal(CompAlgorithms.MeanS(list), CompAlgorithms.MovingAverageS(list));
        }
    }
}
