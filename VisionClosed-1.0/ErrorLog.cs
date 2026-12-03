using System;
using System.IO;

namespace VisionClosed
{
    /// <summary>
    /// 统一异常日志：所有被吞掉的异常都走这里留痕，方便排查。
    /// 写到 exe 同目录 Data\error.log，自身绝不抛异常。
    /// </summary>
    internal static class ErrorLog
    {
        private static readonly object _lock = new object();
        private const int MaxFileSize = 5 * 1024 * 1024; // 5MB 自动截断

        /// <summary>
        /// 记录一个被捕获的异常。context 写调用方位置（如 "CsvLogger.FreeSpaceMB"），
        /// 方便定位是哪个 catch 吞了它。
        /// </summary>
        public static void Record(string context, Exception ex)
        {
            if (ex == null) return;
            try
            {
                string dir = System.IO.Path.Combine(AppContext.BaseDirectory, "Data");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string path = System.IO.Path.Combine(dir, "error.log");

                // 文件过大时截断（保留后半段，最新的错误不丢）
                try
                {
                    var fi = new FileInfo(path);
                    if (fi.Exists && fi.Length > MaxFileSize)
                    {
                        string content = File.ReadAllText(path);
                        int cut = content.Length / 2;
                        int nl = content.IndexOf('\n', cut);
                        if (nl > 0) File.WriteAllText(path, content.Substring(nl + 1));
                    }
                }
                catch { }

                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")
                    + " [" + context + "] "
                    + ex.GetType().Name + ": " + ex.Message
                    + "\r\n  at " + (ex.StackTrace ?? "(无堆栈)").Replace("\r\n", "\r\n  at ")
                    + "\r\n\r\n";

                lock (_lock)
                {
                    File.AppendAllText(path, line);
                }
            }
            catch { } // 日志自身失败绝不能让程序崩
        }

        /// <summary>
        /// 轻量版：只记上下文和消息，不记堆栈。用于高频路径（如通讯超时）。
        /// </summary>
        public static void RecordLite(string context, string message)
        {
            try
            {
                string dir = System.IO.Path.Combine(AppContext.BaseDirectory, "Data");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string path = System.IO.Path.Combine(dir, "error.log");

                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")
                    + " [" + context + "] " + message + "\r\n";

                lock (_lock)
                {
                    File.AppendAllText(path, line);
                }
            }
            catch { }
        }
    }
}
