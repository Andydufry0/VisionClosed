using Xunit;

namespace VisionClosed.Tests
{
    public class MathUtilsTests
    {
        // ── double Clamp ──

        [Fact]
        public void ClampDouble_InRange_ReturnsValue()
        {
            Assert.Equal(5.0, MathUtils.Clamp(5.0, 0.0, 10.0));
        }

        [Fact]
        public void ClampDouble_BelowLow_ReturnsLow()
        {
            Assert.Equal(0.0, MathUtils.Clamp(-3.0, 0.0, 10.0));
        }

        [Fact]
        public void ClampDouble_AboveHigh_ReturnsHigh()
        {
            Assert.Equal(10.0, MathUtils.Clamp(15.0, 0.0, 10.0));
        }

        [Fact]
        public void ClampDouble_AtBoundary_ReturnsSame()
        {
            Assert.Equal(0.0, MathUtils.Clamp(0.0, 0.0, 10.0));
            Assert.Equal(10.0, MathUtils.Clamp(10.0, 0.0, 10.0));
        }

        [Fact]
        public void ClampDouble_NegativeRange()
        {
            Assert.Equal(-5.0, MathUtils.Clamp(-5.0, -10.0, -1.0));
            Assert.Equal(-1.0, MathUtils.Clamp(0.0, -10.0, -1.0));
            Assert.Equal(-10.0, MathUtils.Clamp(-15.0, -10.0, -1.0));
        }

        // ── int Clamp ──

        [Fact]
        public void ClampInt_InRange_ReturnsValue()
        {
            Assert.Equal(5, MathUtils.Clamp(5, 0, 10));
        }

        [Fact]
        public void ClampInt_BelowLow_ReturnsLow()
        {
            Assert.Equal(0, MathUtils.Clamp(-3, 0, 10));
        }

        [Fact]
        public void ClampInt_AboveHigh_ReturnsHigh()
        {
            Assert.Equal(10, MathUtils.Clamp(15, 0, 10));
        }

        [Fact]
        public void ClampInt_AtBoundary_ReturnsSame()
        {
            Assert.Equal(0, MathUtils.Clamp(0, 0, 10));
            Assert.Equal(10, MathUtils.Clamp(10, 0, 10));
        }
    }
}
