using System;
using System.Collections.Generic;
using Xunit;

namespace VisionClosed.Tests
{
    public class OffsetFilterTests
    {
        // ── 基本行为 ──

        [Fact]
        public void TryAdd_NotEnoughSamples_ReturnsFalse()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            bool result = filter.TryAdd(new Point2Df(1f, 2f), windowSize: 3, out var comp);
            Assert.False(result);
            Assert.Equal(1, filter.Pending);
        }

        [Fact]
        public void TryAdd_EnoughSamples_ReturnsTrue()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.TryAdd(new Point2Df(1f, 2f), windowSize: 2, out _);
            bool result = filter.TryAdd(new Point2Df(3f, 4f), windowSize: 2, out var comp);
            Assert.True(result);
            Assert.Equal(0, filter.Pending); // 窗口已清空
        }

        [Fact]
        public void TryAdd_MovingAverage_ReturnsMean()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.GainX = 1.0;
            filter.GainY = 1.0;
            filter.TryAdd(new Point2Df(2f, 4f), windowSize: 2, out _);
            filter.TryAdd(new Point2Df(6f, 8f), windowSize: 2, out var comp);
            Assert.Equal(4f, comp.X); // (2+6)/2
            Assert.Equal(6f, comp.Y); // (4+8)/2
        }

        // ── 属性 Clamp 校验 ──

        [Fact]
        public void SmoothAlpha_ClampedToRange()
        {
            var filter = new OffsetFilter();
            filter.SmoothAlpha = 0.05; // 低于下限 0.1
            Assert.Equal(0.1, filter.SmoothAlpha);
            filter.SmoothAlpha = 1.5; // 高于上限 1.0
            Assert.Equal(1.0, filter.SmoothAlpha);
            filter.SmoothAlpha = 0.5; // 正常值
            Assert.Equal(0.5, filter.SmoothAlpha);
        }

        [Fact]
        public void GainX_ClampedToRange()
        {
            var filter = new OffsetFilter();
            filter.GainX = 0.1; // 低于下限 0.2
            Assert.Equal(0.2, filter.GainX);
            filter.GainX = 1.5; // 高于上限 1.0
            Assert.Equal(1.0, filter.GainX);
            filter.GainX = 0.7; // 正常值
            Assert.Equal(0.7, filter.GainX);
        }

        [Fact]
        public void GainY_ClampedToRange()
        {
            var filter = new OffsetFilter();
            filter.GainY = 0.1;
            Assert.Equal(0.2, filter.GainY);
            filter.GainY = 1.5;
            Assert.Equal(1.0, filter.GainY);
        }

        [Fact]
        public void LimitRadius_ClampedToRange()
        {
            var filter = new OffsetFilter();
            filter.LimitRadius = 0.5; // 低于下限 1.0
            Assert.Equal(1.0, filter.LimitRadius);
            filter.LimitRadius = 20000; // 高于上限 10000
            Assert.Equal(10000.0, filter.LimitRadius);
        }

        [Fact]
        public void DeadbandX_ClampedToRange()
        {
            var filter = new OffsetFilter();
            filter.DeadbandX = -1.0; // 低于下限 0.0
            Assert.Equal(0.0, filter.DeadbandX);
            filter.DeadbandX = 20000; // 高于上限 10000
            Assert.Equal(10000.0, filter.DeadbandX);
        }

        [Fact]
        public void MaxStep_ClampedToRange()
        {
            var filter = new OffsetFilter();
            filter.MaxStep = -1.0;
            Assert.Equal(0.0, filter.MaxStep);
            filter.MaxStep = 20000;
            Assert.Equal(10000.0, filter.MaxStep);
        }

        [Fact]
        public void AngleGain_ClampedToRange()
        {
            var filter = new OffsetFilter();
            filter.AngleGain = 0.1;
            Assert.Equal(0.2, filter.AngleGain);
            filter.AngleGain = 1.5;
            Assert.Equal(1.0, filter.AngleGain);
        }

        // ── 死区 ──

        [Fact]
        public void Deadband_BothAxesInDeadband_SetsLastInDeadband()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.DeadbandX = 10.0;
            filter.DeadbandY = 10.0;
            filter.GainX = 1.0;
            filter.GainY = 1.0;

            filter.TryAdd(new Point2Df(1f, 2f), windowSize: 2, out _);
            filter.TryAdd(new Point2Df(3f, 4f), windowSize: 2, out var comp); // 均值 (2,3) 在死区内

            Assert.True(filter.LastInDeadband);
            Assert.Equal(0f, comp.X); // 死区内输出 0
            Assert.Equal(0f, comp.Y);
        }

        [Fact]
        public void Deadband_XOutOfDeadband_XCompensated()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.DeadbandX = 1.0; // X 死区很小
            filter.DeadbandY = 100.0; // Y 死区很大
            filter.GainX = 1.0;
            filter.GainY = 1.0;

            filter.TryAdd(new Point2Df(5f, 2f), windowSize: 2, out _);
            filter.TryAdd(new Point2Df(5f, 2f), windowSize: 2, out var comp); // 均值 (5,2)

            Assert.False(filter.LastInDeadband); // X 超出死区
            Assert.Equal(5f, comp.X); // X 补偿
            Assert.Equal(0f, comp.Y); // Y 在死区内，输出 0
        }

        // ── 增益 ──

        [Fact]
        public void Gain_HalfReducesOutput()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.GainX = 0.5;
            filter.GainY = 0.5;

            filter.TryAdd(new Point2Df(10f, 20f), windowSize: 2, out _);
            filter.TryAdd(new Point2Df(10f, 20f), windowSize: 2, out var comp);

            Assert.Equal(5f, comp.X);  // 10 * 0.5
            Assert.Equal(10f, comp.Y); // 20 * 0.5
        }

        // ── 方向反转 ──

        [Fact]
        public void Invert_NegatesOutput()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.GainX = 1.0;
            filter.GainY = 1.0;
            filter.Invert = true;

            filter.TryAdd(new Point2Df(5f, 10f), windowSize: 2, out _);
            filter.TryAdd(new Point2Df(5f, 10f), windowSize: 2, out var comp);

            Assert.Equal(-5f, comp.X);
            Assert.Equal(-10f, comp.Y);
        }

        // ── 单步限幅 ──

        [Fact]
        public void MaxStep_ClampsVectorMagnitude()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.GainX = 1.0;
            filter.GainY = 1.0;
            filter.MaxStep = 5.0; // 限制模长为 5

            filter.TryAdd(new Point2Df(10f, 0f), windowSize: 2, out _);
            filter.TryAdd(new Point2Df(10f, 0f), windowSize: 2, out var comp);

            // 原始 (10,0) 模长 10，被限幅到 5
            double magnitude = Math.Sqrt(comp.X * comp.X + comp.Y * comp.Y);
            Assert.InRange(magnitude, 4.9, 5.1);
        }

        // ── 偏置 ──

        [Fact]
        public void Offset_AddedToOutput()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.GainX = 1.0;
            filter.GainY = 1.0;
            filter.OffsetX = 1.5;
            filter.OffsetY = -2.0;

            filter.TryAdd(new Point2Df(5f, 10f), windowSize: 2, out _);
            filter.TryAdd(new Point2Df(5f, 10f), windowSize: 2, out var comp);

            Assert.Equal(6.5f, comp.X);  // 5 + 1.5
            Assert.Equal(8.0f, comp.Y);  // 10 + (-2)
        }

        // ── 异常点剔除 ──

        [Fact]
        public void LimitRadius_RejectsOutliers()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.LimitRadius = 5.0;
            filter.GainX = 1.0;
            filter.GainY = 1.0;

            // 三个点：(1,1), (2,2), (100,100) - 第三个被剔除
            filter.TryAdd(new Point2Df(1f, 1f), windowSize: 3, out _);
            filter.TryAdd(new Point2Df(2f, 2f), windowSize: 3, out _);
            filter.TryAdd(new Point2Df(100f, 100f), windowSize: 3, out var comp);

            // 只剩 (1,1) 和 (2,2)，均值 (1.5, 1.5)
            Assert.Equal(1.5f, comp.X);
            Assert.Equal(1.5f, comp.Y);
        }

        [Fact]
        public void AllPointsRejected_SuppressesOutput()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.LimitRadius = 1.0;

            filter.TryAdd(new Point2Df(100f, 100f), windowSize: 2, out _);
            filter.TryAdd(new Point2Df(200f, 200f), windowSize: 2, out var comp);

            Assert.True(filter.LastSuppressed);
            Assert.Equal(0f, comp.X);
            Assert.Equal(0f, comp.Y);
        }

        // ── Reset ──

        [Fact]
        public void Reset_ClearsState()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.TryAdd(new Point2Df(5f, 10f), windowSize: 2, out _);
            Assert.Equal(1, filter.Pending);

            filter.Reset();
            Assert.Equal(0, filter.Pending);
            Assert.False(filter.LastSuppressed);
            Assert.False(filter.LastInDeadband);
        }

        // ── 角度通道 ──

        [Fact]
        public void TryAddAngle_NotEnoughSamples_ReturnsFalse()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            bool result = filter.TryAddAngle(1.0, valid: true, windowSize: 3, out double comp);
            Assert.False(result);
            Assert.Equal(1, filter.PendingAngle);
        }

        [Fact]
        public void TryAddAngle_EnoughSamples_ReturnsTrue()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.AngleGain = 1.0;
            filter.TryAddAngle(1.0, valid: true, windowSize: 2, out _);
            bool result = filter.TryAddAngle(3.0, valid: true, windowSize: 2, out double comp);
            Assert.True(result);
            Assert.Equal(2.0, comp); // (1+3)/2
        }

        [Fact]
        public void TryAddAngle_InvalidFrame_UsesNaN()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.AngleGain = 1.0;
            filter.TryAddAngle(0.0, valid: false, windowSize: 2, out _); // NaN 占位
            filter.TryAddAngle(4.0, valid: true, windowSize: 2, out double comp);
            // NaN 被剔除，只剩 4.0
            Assert.Equal(4.0, comp);
        }

        [Fact]
        public void TryAddAngle_Deadband_SetsLastAngleInDeadband()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.AngleDeadband = 5.0;
            filter.AngleGain = 1.0;
            filter.TryAddAngle(1.0, valid: true, windowSize: 2, out _);
            filter.TryAddAngle(2.0, valid: true, windowSize: 2, out double comp);
            // 均值 1.5，在死区 5.0 内
            Assert.True(filter.LastAngleInDeadband);
            Assert.Equal(filter.AngleOffset, comp); // 死区内输出偏置
        }

        [Fact]
        public void TryAddAngle_Invert_NegatesOutput()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.AngleGain = 1.0;
            filter.Invert = true;
            filter.TryAddAngle(4.0, valid: true, windowSize: 2, out _);
            filter.TryAddAngle(4.0, valid: true, windowSize: 2, out double comp);
            Assert.Equal(-4.0, comp);
        }

        [Fact]
        public void TryAddAngle_MaxStep_ClampsMagnitude()
        {
            var filter = new OffsetFilter();
            filter.Method = CompMethod.MovingAverage;
            filter.AngleGain = 1.0;
            filter.AngleMaxStep = 2.0;
            filter.TryAddAngle(10.0, valid: true, windowSize: 2, out _);
            filter.TryAddAngle(10.0, valid: true, windowSize: 2, out double comp);
            Assert.Equal(2.0, comp); // 被限幅到 2.0
        }

        [Fact]
        public void Reset_ClearsAngleState()
        {
            var filter = new OffsetFilter();
            filter.TryAddAngle(1.0, valid: true, windowSize: 2, out _);
            Assert.Equal(1, filter.PendingAngle);

            filter.Reset();
            Assert.Equal(0, filter.PendingAngle);
            Assert.False(filter.LastAngleValid);
            Assert.False(filter.LastAngleSuppressed);
        }

        // ── NG 占位（2026-12-08 用户口径：NG 点计计数、不参与计算）──

        [Fact]
        public void TryAdd_InvalidPoint_ExcludedFromAverage()
        {
            var filter = new OffsetFilter();
            filter.GainX = 1.0;
            filter.GainY = 1.0;

            filter.TryAdd(new Point2Df(10f, 20f), valid: true, windowSize: 3, out _);
            filter.TryAdd(new Point2Df(10f, 20f), valid: false, windowSize: 3, out _);   //NG 占位
            bool result = filter.TryAdd(new Point2Df(10f, 20f), valid: true, windowSize: 3, out var comp);

            Assert.True(result);
            // NG 点被剔除，均值只用两个有效点 (10,20)
            Assert.Equal(10f, comp.X, 3);
            Assert.Equal(20f, comp.Y, 3);
        }

        [Fact]
        public void TryAdd_AllInvalid_KeepsLastOutputAndSuppresses()
        {
            var filter = new OffsetFilter();
            filter.GainX = 1.0;
            filter.GainY = 1.0;

            // 第一批：两个有效点，攒满算出 (4,8)
            filter.TryAdd(new Point2Df(4f, 8f), valid: true, windowSize: 2, out _);
            filter.TryAdd(new Point2Df(4f, 8f), valid: true, windowSize: 2, out var first);

            // 第二批：两个全是 NG 占位
            filter.TryAdd(new Point2Df(100f, 200f), valid: false, windowSize: 2, out _);
            bool result = filter.TryAdd(new Point2Df(100f, 200f), valid: false, windowSize: 2, out var comp);

            // 整批全是 NG：保持上一输出并抑制下发
            Assert.True(result);
            Assert.Equal(first.X, comp.X, 3);
            Assert.Equal(first.Y, comp.Y, 3);
            Assert.True(filter.LastSuppressed);
        }

        [Fact]
        public void TryAdd_PendingCountsPlaceholderFrames()
        {
            var filter = new OffsetFilter();
            filter.TryAdd(new Point2Df(1f, 1f), valid: false, windowSize: 3, out _);
            Assert.Equal(1, filter.Pending);   //占位帧照常占批次名额
        }

        // ── 四种补偿方法 ──

        [Theory]
        [InlineData(CompMethod.ExpSmoothing)]
        [InlineData(CompMethod.LimitAverage)]
        [InlineData(CompMethod.TrimMedian)]
        [InlineData(CompMethod.MovingAverage)]
        public void AllMethods_ProduceOutput(CompMethod method)
        {
            var filter = new OffsetFilter();
            filter.Method = method;
            filter.GainX = 1.0;
            filter.GainY = 1.0;
            filter.SmoothAlpha = 0.5;

            filter.TryAdd(new Point2Df(5f, 10f), windowSize: 3, out _);
            filter.TryAdd(new Point2Df(5f, 10f), windowSize: 3, out _);
            bool result = filter.TryAdd(new Point2Df(5f, 10f), windowSize: 3, out var comp);

            Assert.True(result);
            Assert.False(filter.LastSuppressed);
        }
    }
}
