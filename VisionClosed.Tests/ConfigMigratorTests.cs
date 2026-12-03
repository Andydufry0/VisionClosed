using System.Collections.Generic;
using Xunit;

namespace VisionClosed.Tests
{
    public class ConfigMigratorTests
    {
        [Fact]
        public void MigrateLegacyKeys_MigratesChartSettings()
        {
            var kv = new Dictionary<string, string>
            {
                { "图表形式", "散点图" },
                { "显示范围", "10" },
                { "采样数量", "5" }
            };

            ConfigMigrator.MigrateLegacyKeys(kv);

            Assert.Equal("散点图", kv["P1_图表形式"]);
            Assert.Equal("散点图", kv["P2_图表形式"]);
            Assert.Equal("10", kv["P1_显示范围"]);
            Assert.Equal("10", kv["P2_显示范围"]);
            Assert.Equal("5", kv["P1_采样数量"]);
            Assert.Equal("5", kv["P2_采样数量"]);
        }

        [Fact]
        public void MigrateLegacyKeys_DoesNotOverwriteExisting()
        {
            var kv = new Dictionary<string, string>
            {
                { "图表形式", "旧值" },
                { "P1_图表形式", "已有值" }
            };

            ConfigMigrator.MigrateLegacyKeys(kv);

            Assert.Equal("已有值", kv["P1_图表形式"]); // 不被覆盖
            Assert.Equal("旧值", kv["P2_图表形式"]); // P2 被迁移
        }

        [Fact]
        public void MigrateLegacyKeys_MigratesCounters()
        {
            var kv = new Dictionary<string, string>
            {
                { "OK计数", "100" },
                { "NG计数", "5" }
            };

            ConfigMigrator.MigrateLegacyKeys(kv);

            Assert.Equal("100", kv["P1_OK计数"]);
            Assert.Equal("5", kv["P1_NG计数"]);
            Assert.False(kv.ContainsKey("P2_OK计数")); // 计数只给 P1
            Assert.False(kv.ContainsKey("P2_NG计数"));
        }

        [Fact]
        public void MigrateLegacyKeys_MigratesCompParams()
        {
            var kv = new Dictionary<string, string>
            {
                { "补偿死区", "0.1" },
                { "补偿系数X", "0.8" },
                { "补偿系数Y", "0.9" },
                { "补偿偏置X", "1.5" },
                { "补偿偏置Y", "-2.0" },
                { "单步上限", "5.0" },
                { "发送补偿", "True" },
                { "补偿方向", "False" }
            };

            ConfigMigrator.MigrateLegacyKeys(kv);

            Assert.Equal("0.1", kv["P1_死区"]);
            Assert.Equal("0.8", kv["P1_系数X"]);
            Assert.Equal("0.9", kv["P1_系数Y"]);
            Assert.Equal("1.5", kv["P1_偏置X"]);
            Assert.Equal("-2.0", kv["P1_偏置Y"]);
            Assert.Equal("5.0", kv["P1_单步限幅"]);
            Assert.Equal("True", kv["P1_发送补偿"]);
            Assert.Equal("False", kv["P1_方向"]);
        }

        [Fact]
        public void MigrateLegacyKeys_FallbackToGain()
        {
            var kv = new Dictionary<string, string>
            {
                { "补偿增益", "0.7" } // 旧键名
            };

            ConfigMigrator.MigrateLegacyKeys(kv);

            Assert.Equal("0.7", kv["P1_系数X"]); // 迁移到系数X
            Assert.Equal("0.7", kv["P1_系数Y"]); // 系数Y 复制系数X
        }

        [Fact]
        public void MigrateLegacyKeys_PrefersCoefficientOverGain()
        {
            var kv = new Dictionary<string, string>
            {
                { "补偿系数X", "0.8" },
                { "补偿增益", "0.7" }
            };

            ConfigMigrator.MigrateLegacyKeys(kv);

            Assert.Equal("0.8", kv["P1_系数X"]); // 优先用系数X
        }

        [Fact]
        public void MigrateLegacyKeys_EmptyDictionary_NoError()
        {
            var kv = new Dictionary<string, string>();
            ConfigMigrator.MigrateLegacyKeys(kv);
            // 不抛异常即可
        }

        [Fact]
        public void MigrateLegacyKeys_MigratesSmoothingParams()
        {
            var kv = new Dictionary<string, string>
            {
                { "补偿方法", "1" },
                { "平滑系数", "0.3" },
                { "限幅半径", "50" }
            };

            ConfigMigrator.MigrateLegacyKeys(kv);

            Assert.Equal("1", kv["P1_补偿方法"]);
            Assert.Equal("1", kv["P2_补偿方法"]);
            Assert.Equal("0.3", kv["P1_平滑系数"]);
            Assert.Equal("0.3", kv["P2_平滑系数"]);
            Assert.Equal("50", kv["P1_限幅半径"]);
            Assert.Equal("50", kv["P2_限幅半径"]);
        }
    }
}
