using System.Collections.Generic;

namespace VisionClosed
{
    /// <summary>
    /// 配置迁移：旧版只有一路参数（键名无 P1_ 前缀），拆成双点位后需要无痛搬迁。
    /// 独立出来避免 MainForm 膨胀，且迁移逻辑集中便于维护。
    /// </summary>
    internal static class ConfigMigrator
    {
        /// <summary>
        /// 把旧版单路参数键搬到 P1_/P2_ 前缀。
        /// 旧的整机公共参数（两路同值）同时铺给两路，别让两路起点不一样。
        /// </summary>
        public static void MigrateLegacyKeys(Dictionary<string, string> kv)
        {
            // 这几项以前是整机公共的，现在分点位：旧值同时铺给两路
            MigrateBoth(kv, "图表形式");
            MigrateBoth(kv, "显示范围");
            MigrateBoth(kv, "采样数量");
            MigrateBoth(kv, "补偿方法");
            MigrateBoth(kv, "平滑系数");
            MigrateBoth(kv, "限幅半径");

            // 计数是累计量，拆不了两份，全部算给点位 1
            Migrate(kv, "OK计数", "P1_OK计数");
            Migrate(kv, "NG计数", "P1_NG计数");

            Migrate(kv, "补偿死区", "P1_死区");
            Migrate(kv, "补偿系数X", "P1_系数X");
            if (!kv.ContainsKey("P1_系数X")) Migrate(kv, "补偿增益", "P1_系数X");
            Migrate(kv, "补偿系数Y", "P1_系数Y");
            if (!kv.ContainsKey("P1_系数Y")) Migrate(kv, "P1_系数X", "P1_系数Y");
            Migrate(kv, "补偿偏置X", "P1_偏置X");
            Migrate(kv, "补偿偏置Y", "P1_偏置Y");
            Migrate(kv, "单步上限", "P1_单步限幅");
            Migrate(kv, "发送补偿", "P1_发送补偿");
            Migrate(kv, "补偿方向", "P1_方向");
        }

        private static void Migrate(Dictionary<string, string> kv, string from, string to)
        {
            string v;
            if (kv.ContainsKey(to)) return;
            if (kv.TryGetValue(from, out v) && v.Length > 0) kv[to] = v;
        }

        /// <summary>旧的整机公共参数铺给两个点位</summary>
        private static void MigrateBoth(Dictionary<string, string> kv, string key)
        {
            Migrate(kv, key, "P1_" + key);
            Migrate(kv, key, "P2_" + key);
        }
    }
}
