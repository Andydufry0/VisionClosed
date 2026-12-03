namespace VisionClosed
{
    /// <summary>
    /// 应用程序常量定义，集中管理所有配置参数和阈值。
    /// </summary>
    internal static class AppConstants
    {
        #region UI 相关
        /// <summary>UI 刷新间隔（毫秒）</summary>
        public const int UiIntervalMs = 100;
        
        /// <summary>点数（双点位系统）</summary>
        public const int PointCount = 2;
        #endregion

        #region 日志相关
        /// <summary>日志保留天数</summary>
        public const int LogKeepDays = 30;
        
        /// <summary>日志磁盘剩余空间告警阈值（MB）</summary>
        public const long LogFreeWarnMB = 512;
        
        /// <summary>拦截日志限速（毫秒）</summary>
        public const int RejectLogIntervalMs = 2000;
        
        /// <summary>发送失败日志限速（毫秒）</summary>
        public const int SendFailLogIntervalMs = 2000;
        
        /// <summary>无产品日志限速（毫秒）</summary>
        public const int NoProductLogIntervalMs = 2000;
        
        /// <summary>无效值日志限速（毫秒）</summary>
        public const int SentinelLogIntervalMs = 2000;
        #endregion

        #region 数据处理相关
        /// <summary>无效值判定阈值（绝对值 >= 999 视为无效）</summary>
        public const float InvalidValueThreshold = 999f;
        
        /// <summary>参数值上限（补偿参数、死区、偏置等的最大绝对值）</summary>
        public const double MaxParameterValue = 10000.0;
        
        /// <summary>演示模式定时器间隔（毫秒）</summary>
        public const int DemoTimerIntervalMs = 300;
        
        /// <summary>演示模式 NG 注入概率（百分比）</summary>
        public const int DemoNgInjectPercent = 5;
        
        /// <summary>演示模式极限值注入概率（千分比）</summary>
        public const int DemoExtremeValuePerMille = 10;
        #endregion

        #region 通讯相关
        /// <summary>通讯状态轮询间隔（毫秒）</summary>
        public const int CommStatusPollIntervalMs = 1000;
        #endregion

        #region 配置键名
        /// <summary>演示模式配置键</summary>
        public const string ConfigKeyDemo = "演示模式";
        
        /// <summary>解析 X 前缀配置键</summary>
        public const string ConfigKeyXPrefix = "解析X前缀";
        
        /// <summary>解析分隔符配置键</summary>
        public const string ConfigKeySep = "解析分隔符";
        
        /// <summary>解析后缀配置键</summary>
        public const string ConfigKeySuffix = "解析后缀";
        
        /// <summary>严格模式配置键</summary>
        public const string ConfigKeyStrict = "严格模式";
        
        /// <summary>下发小数位配置键</summary>
        public const string ConfigKeyDecimals = "下发小数位";
        
        /// <summary>下发结束符配置键</summary>
        public const string ConfigKeyEnder = "下发结束符";
        #endregion
    }
}
