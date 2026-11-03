using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace RRD_Vision._1._0
{
    /// <summary>
    /// 偏移值 CSV 记录器，按天分文件写到 ./Data/dataoffset_yyyyMMdd.csv（和 Log.log 同目录）。
    /// 程序连续跑过零点会自动换新文件，不用重启。
    ///
    /// 为什么要单独做一个类：25fps 下每帧都要落一条记录，如果照 UserControl_Log 那样
    /// 每条 new StreamWriter + using 关掉，一天要开关文件两百多万次，是整条链路最大的开销。
    /// 这里保持一个 StreamWriter 常开，逐行写内存缓冲，攒够 FlushBatch 行才真正落盘。
    /// </summary>
    internal static class OffsetCsvLog
    {
        private const string CsvDir = "./Data";          // 与 Log.log 同目录
        private const string CsvPrefix = "dataoffset_";  // 拼成 dataoffset_20261028.csv
        private const int FlushBatch = 30;               // 约 1 秒的写入量（current 25 + offset 5）
        private const int FlushIntervalMs = 1000;        // 哪怕没攒够一批，最多 1 秒也必须落盘一次

        private static readonly object _lock = new object();
        private static readonly StringBuilder _sb = new StringBuilder(96);
        private static StreamWriter _sw;
        private static string _curDay;                   // 当前打开的是哪一天（yyyyMMdd）
        private static int _pending;
        private static int _lastFlushTick;               // 上次落盘的时刻（Environment.TickCount）

        /// <summary>写一行：类型填 current（当帧偏移）或 offset（平均偏移），值为 X、Y 偏移量和角度</summary>
        public static void Write(string type, double x, double y, double angle)
        {
            lock (_lock)
            {
                DateTime now = DateTime.Now;
                if (!EnsureOpen(now)) return;

                _sb.Length = 0;
                _sb.Append(now.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append(',')
                   .Append(type).Append(',')
                   .Append(x.ToString("F3", CultureInfo.InvariantCulture)).Append(',')
                   .Append(y.ToString("F3", CultureInfo.InvariantCulture)).Append(',')
                   .Append(angle.ToString("F3", CultureInfo.InvariantCulture));

                try
                {
                    _sw.WriteLine(_sb);
                    //攒够一批，或者距上次落盘超过 1 秒，就真正写到磁盘——
                    //不然数据全压在缓冲里，Excel 打开文件看到的是空的
                    _pending++;
                    int tick = Environment.TickCount;
                    if (_pending >= FlushBatch || unchecked(tick - _lastFlushTick) >= FlushIntervalMs)
                        FlushCore();
                }
                catch
                {
                    //磁盘满了/被占用之类，丢掉这一行继续跑，不能让日志拖垮检测流程
                    CloseCore();
                }
            }
        }

        /// <summary>把缓冲里的行落盘（掉电/异常退出前调用）</summary>
        public static void Flush()
        {
            lock (_lock) { FlushCore(); }
        }

        /// <summary>关闭文件（窗体退出时调用，之后再有写入会自动重新打开）</summary>
        public static void Close()
        {
            lock (_lock) { CloseCore(); }
        }

        /// <summary>每天一个文件：日期变了就把前一个收尾关掉，换当天的新文件</summary>
        private static bool EnsureOpen(DateTime now)
        {
            string day = now.ToString("yyyyMMdd");
            if (_sw != null && _curDay == day) return true;   //还是同一天，接着用
            if (_sw != null) CloseCore();                     //跨天了，昨天的先 flush + 关闭

            try
            {
                if (!Directory.Exists(CsvDir)) Directory.CreateDirectory(CsvDir);

                string path = Path.Combine(CsvDir, CsvPrefix + day + ".csv");
                bool isNew = !File.Exists(path) || new FileInfo(path).Length == 0;
                //FileShare.ReadWrite：Excel/记事本随时能打开看，不会报「文件正在使用」；
                //UTF8 带 BOM：不带的话 Excel 双击打开中文表头是乱码
                _sw = new StreamWriter(
                    new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite),
                    new UTF8Encoding(true));
                if (isNew) _sw.WriteLine("时间,类型,X,Y,角度");

                _curDay = day;
                _pending = 0;
                _lastFlushTick = Environment.TickCount;
                return true;
            }
            catch
            {
                _sw = null;
                _curDay = null;
                return false;
            }
        }

        private static void FlushCore()
        {
            if (_sw == null) return;
            try { _sw.Flush(); }
            catch { CloseCore(); return; }
            _pending = 0;
            _lastFlushTick = Environment.TickCount;
        }

        private static void CloseCore()
        {
            if (_sw == null) return;
            try { _sw.Flush(); _sw.Dispose(); }
            catch { }
            _sw = null;
            _curDay = null;
            _pending = 0;
        }
    }
}
