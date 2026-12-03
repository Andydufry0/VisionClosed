using Xunit;

namespace VisionClosed.Tests
{
    public class VisionFrameTests
    {
        [Fact]
        public void NoProduct_FlagIs3_ReturnsTrue()
        {
            var frame = new VisionFrame { Flag = 3 };
            Assert.True(frame.NoProduct);
        }

        [Fact]
        public void NoProduct_FlagIs1_ReturnsFalse()
        {
            var frame = new VisionFrame { Flag = 1 };
            Assert.False(frame.NoProduct);
        }

        [Fact]
        public void NoProduct_FlagIs2_ReturnsFalse()
        {
            var frame = new VisionFrame { Flag = 2 };
            Assert.False(frame.NoProduct);
        }

        [Fact]
        public void NoProduct_FlagIs0_ReturnsFalse()
        {
            var frame = new VisionFrame { Flag = 0 };
            Assert.False(frame.NoProduct);
        }

        [Fact]
        public void DefaultConstructor_AllFieldsZero()
        {
            var frame = new VisionFrame();
            Assert.Equal(0f, frame.X1);
            Assert.Equal(0f, frame.Y1);
            Assert.Equal(0f, frame.A1);
            Assert.Equal(0f, frame.X2);
            Assert.Equal(0f, frame.Y2);
            Assert.Equal(0f, frame.A2);
            Assert.Equal(0, frame.Flag);
            Assert.False(frame.HasPoint2);
        }
    }

    public class Point2DfTests
    {
        [Fact]
        public void Constructor_SetsXY()
        {
            var p = new Point2Df(3.5f, 7.2f);
            Assert.Equal(3.5f, p.X);
            Assert.Equal(7.2f, p.Y);
        }

        [Fact]
        public void DefaultConstructor_ZeroValues()
        {
            var p = new Point2Df();
            Assert.Equal(0f, p.X);
            Assert.Equal(0f, p.Y);
        }

        [Fact]
        public void NegativeValues_Accepted()
        {
            var p = new Point2Df(-5.5f, -10.3f);
            Assert.Equal(-5.5f, p.X);
            Assert.Equal(-10.3f, p.Y);
        }
    }
}
