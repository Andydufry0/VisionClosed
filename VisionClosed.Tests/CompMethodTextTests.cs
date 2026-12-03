using Xunit;

namespace VisionClosed.Tests
{
    public class CompMethodTextTests
    {
        [Fact]
        public void Of_ValidMethods_ReturnsCorrectNames()
        {
            Assert.Equal("一阶滞后滤波", CompMethodText.Of(CompMethod.ExpSmoothing));
            Assert.Equal("限幅平均", CompMethodText.Of(CompMethod.LimitAverage));
            Assert.Equal("中位值平均", CompMethodText.Of(CompMethod.TrimMedian));
            Assert.Equal("递推平均", CompMethodText.Of(CompMethod.MovingAverage));
        }

        [Fact]
        public void Of_InvalidMethod_ReturnsEmpty()
        {
            Assert.Equal("", CompMethodText.Of((CompMethod)999));
            Assert.Equal("", CompMethodText.Of((CompMethod)(-1)));
        }

        [Fact]
        public void Names_HasFourElements()
        {
            Assert.Equal(4, CompMethodText.Names.Length);
        }

        [Theory]
        [InlineData(CompMethod.ExpSmoothing, 0)]
        [InlineData(CompMethod.LimitAverage, 1)]
        [InlineData(CompMethod.TrimMedian, 2)]
        [InlineData(CompMethod.MovingAverage, 3)]
        public void Of_MatchesArrayIndex(CompMethod method, int index)
        {
            Assert.Equal(CompMethodText.Names[index], CompMethodText.Of(method));
        }
    }
}
