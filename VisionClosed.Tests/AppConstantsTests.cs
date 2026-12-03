using Xunit;

namespace VisionClosed.Tests
{
    public class AppConstantsTests
    {
        [Fact]
        public void PointCount_IsTwo()
        {
            Assert.Equal(2, AppConstants.PointCount);
        }

        [Fact]
        public void LogKeepDays_IsPositive()
        {
            Assert.True(AppConstants.LogKeepDays > 0);
        }

        [Fact]
        public void LogFreeWarnMB_IsPositive()
        {
            Assert.True(AppConstants.LogFreeWarnMB > 0);
        }

        [Fact]
        public void InvalidValueThreshold_Is999()
        {
            Assert.Equal(999f, AppConstants.InvalidValueThreshold);
        }

        [Fact]
        public void ConfigKeys_AreNotEmpty()
        {
            Assert.False(string.IsNullOrEmpty(AppConstants.ConfigKeyDemo));
            Assert.False(string.IsNullOrEmpty(AppConstants.ConfigKeyXPrefix));
            Assert.False(string.IsNullOrEmpty(AppConstants.ConfigKeySep));
            Assert.False(string.IsNullOrEmpty(AppConstants.ConfigKeySuffix));
            Assert.False(string.IsNullOrEmpty(AppConstants.ConfigKeyStrict));
            Assert.False(string.IsNullOrEmpty(AppConstants.ConfigKeyDecimals));
            Assert.False(string.IsNullOrEmpty(AppConstants.ConfigKeyEnder));
        }

        [Fact]
        public void Timeouts_ArePositive()
        {
            Assert.True(AppConstants.RejectLogIntervalMs > 0);
            Assert.True(AppConstants.SendFailLogIntervalMs > 0);
            Assert.True(AppConstants.NoProductLogIntervalMs > 0);
            Assert.True(AppConstants.SentinelLogIntervalMs > 0);
            Assert.True(AppConstants.CommStatusPollIntervalMs > 0);
            Assert.True(AppConstants.DemoTimerIntervalMs > 0);
            Assert.True(AppConstants.UiIntervalMs > 0);
        }
    }
}
