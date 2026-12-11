using System;
using System.IO;
using System.Text;

namespace VisionClosed
{
    /// <summary>
    /// 一帧的记录：按报文原格式落盘（时间戳,X1,Y1,角度1,X2,Y2,角度2,判定），
    /// 算出补偿时在行尾追加补偿值与补偿算法名（对应页面上各点位选择的方法）。
    /// </summary>
    public struct CsvRow
    {
        public float X1;            //点位 1 原始 X
        public float Y1;            //点位 1 原始 Y
        public float A1;            //报文角度 1（原样转存）
        public float X2;            //点位 2 原始 X（报文没带点位 2 时留空）
        public float Y2;            //点位 2 原始 Y
        public float A2;            //报文角度 2
        public bool HasPoint2;      //报文里有没有点位 2
        public bool HasJudge;       //本帧有没有可判定的点位（两路都被拦截时为 false，判定列留空）
        public bool Ok;             //最终判定：只按各点位 X/Y 范围本地判（出框 NG），报文标志 1/2 不参与
        public string Reject;       //被拦截的点位："" / "P1" / "P2" / "P1+P2"（偏移量超拦截阈值）

        public bool HasComp1;       //点位 1 本帧是否算出补偿（窗口攒满才有）
        public float CompX1;        //点位 1 补偿 X
        public float CompY1;        //点位 1 补偿 Y
        public string Method1;      //点位 1 补偿算法名（页面上选的）
        public bool HasComp2;       //点位 2 本帧是否算出补偿
        public float CompX2;        //点位 2 补偿 X
        public float CompY2;        //点位 2 补偿 Y
        public string Method2;      //点位 2 补偿算法名
    }

    /// <summary>
    /// CSV 日志记录器：一帧一行，按报文原格式落盘。
    /// 列顺序固定，新增列一律追加在末尾，方便老脚本按列号继续读。
    /// 文件格式：时间戳,X1,Y1,角度1,X2,Y2,角度2,判定（判定=OK/NG 文字）
    /// </summary>
    public class CsvLogger : IDisposable
    {
        private const int FlushEvery = 50;    //高帧率时攒够这么多行刷一次盘，别每帧都卡 UI 线程

        private const string Header =
            "时间戳,X1,Y1,角度1,X2,Y2,角度2,判定,补偿X1,补偿Y1,补偿X2,补偿Y2,补偿方法1,补偿方法2,拦截";

        private StreamWriter _writer;
        private readonly object _lock = new object();
        private bool _disposed;
        private int _pending;
        private DateTime _lastFlush;
        private string _logDir;         //日志目录（跨天自动切文件用）
        private DateTime _curDate;      //当前写入文件对应的日期

        /// <summary>是否正在记录</summary>
        public bool IsLogging { get; private set; }

        /// <summary>写入失败的原因；非 null 表示记录已被自动停止，需人工处理（盘满/文件被独占等）</summary>
        public string LastError { get; private set; }

        /// <summary>日志目录剩余空间（MB）；取不到返回 -1</summary>
        public static long FreeSpaceMB(string dir)
        {
            try
            {
                string root = Path.GetPathRoot(Path.GetFullPath(dir));
                if (string.IsNullOrEmpty(root)) return -1;
                var d = new DriveInfo(root);
                return d.AvailableFreeSpace / (1024 * 1024);
            }
            catch (Exception ex)
            {
                ErrorLog.Record("CsvLogger.FreeSpaceMB", ex);
                return -1;
            }
        }

        /// <summary>
        /// 清理超过保留天数的日志（只动本程序生成的两类文件名，别的一概不碰）。
        /// 返回删除的文件数。
        /// </summary>
        public static int PurgeOldLogs(string dir, int keepDays)
        {
            if (keepDays <= 0) return 0;
            int n = 0;
            try
            {
                if (!Directory.Exists(dir)) return 0;
                DateTime cutoff = DateTime.Now.AddDays(-keepDays);
                foreach (string f in Directory.GetFiles(dir, "*.csv"))
                {
                    string name = Path.GetFileName(f);
                    bool ours = name.StartsWith("offset_log_", StringComparison.OrdinalIgnoreCase)
                                || name.IndexOf("_旧格式", StringComparison.Ordinal) >= 0;
                    if (!ours) continue;
                    try
                    {
                        if (File.GetLastWriteTime(f) >= cutoff) continue;
                        File.Delete(f);
                        n++;
                    }
                    catch (Exception ex)
                    {
                        ErrorLog.RecordLite("CsvLogger.PurgeOldLogs.Delete", ex.Message);
                    }   //被 Excel 占着就跳过，下次再说
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Record("CsvLogger.PurgeOldLogs", ex);
            }
            return n;
        }

        /// <summary>
        /// 开始记录到指定目录（文件名按当天日期 offset_log_yyyyMMdd.csv）。
        /// 运行中跨天会自动关闭旧文件、切到新日期的文件继续写。
        /// </summary>
        public void Start(string logDir)
        {
            lock (_lock)
            {
                if (_disposed) throw new ObjectDisposedException(nameof(CsvLogger));
                Stop();
                LastError = null;

                if (string.IsNullOrEmpty(logDir))
                    throw new ArgumentException("日志目录不能为空", nameof(logDir));
                if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);

                _logDir = logDir;
                OpenForDate(DateTime.Now.Date);
            }
        }

        /// <summary>打开某一天的日志文件（已存在则追加，旧版格式改名留档）。调用方需持有 _lock。</summary>
        private void OpenForDate(DateTime date)
        {
            string filePath = Path.Combine(_logDir,
                string.Format("offset_log_{0:yyyyMMdd}.csv", date));

            bool needHeader = true;

            if (File.Exists(filePath))
            {
                // 同一天多次启动会追加到同一个文件。表头不一致说明是旧版格式，
                // 直接追加会让同文件里出现两种列数，Excel 里整列错位，
                // 所以把旧文件改名留档，本次重新建一个干净的。
                string firstLine = ReadFirstLine(filePath);
                if (firstLine == null || firstLine == Header)
                {
                    needHeader = firstLine == null;      //空文件要补表头
                }
                else
                {
                    //表头不一致 = 旧版格式，改名留档，本次重新建干净文件
                    RotateLegacy(filePath);
                }
            }

            _writer = new StreamWriter(filePath, true, Encoding.UTF8);
            if (needHeader) _writer.WriteLine(Header);

            _curDate = date;
            _pending = 0;
            _lastFlush = DateTime.Now;
            IsLogging = true;
        }

        /// <summary>一帧只写一行：报文原格式 + 判定；算出补偿时行尾追加补偿值和算法名（没算出的点留空）。</summary>
        public void Log(CsvRow row)
        {
            lock (_lock)
            {
                if (!IsLogging || _writer == null) return;

                //写盘失败（盘满、文件被 Excel 独占、U 盘掉了）绝不能把异常抛回通讯线程，
                //否则每来一帧炸一次，接收会直接停摆。这里就地停记录并留下原因。
                try
                {
                    DateTime now = DateTime.Now;

                    //跨天自动切文件：先刷净并关掉昨天的，再按新日期开新文件写表头。
                    //开新文件失败（盘满等）就地停记录并留下原因，与写失败同一套保护。
                    if (now.Date != _curDate)
                    {
                        try { _writer.Flush(); } catch (Exception ex) { ErrorLog.RecordLite("CsvLogger.Rollover.Flush", ex.Message); }
                        try { _writer.Dispose(); } catch (Exception ex) { ErrorLog.RecordLite("CsvLogger.Rollover.Dispose", ex.Message); }
                        _writer = null;
                        OpenForDate(now.Date);
                    }

                    var inv = System.Globalization.CultureInfo.InvariantCulture;
                    string x2 = row.HasPoint2 ? row.X2.ToString("F3", inv) : "";
                    string y2 = row.HasPoint2 ? row.Y2.ToString("F3", inv) : "";
                    string a2 = row.HasPoint2 ? row.A2.ToString("F3", inv) : "";
                    string cx1 = row.HasComp1 ? row.CompX1.ToString("F3", inv) : "";
                    string cy1 = row.HasComp1 ? row.CompY1.ToString("F3", inv) : "";
                    string cx2 = row.HasComp2 ? row.CompX2.ToString("F3", inv) : "";
                    string cy2 = row.HasComp2 ? row.CompY2.ToString("F3", inv) : "";
                    string m1 = (row.Method1 ?? "").Replace(',', ' ');
                    string m2 = (row.Method2 ?? "").Replace(',', ' ');
                    string judge = row.HasJudge ? (row.Ok ? "OK" : "NG") : "";

                    _writer.WriteLine(string.Join(",",
                        now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                        row.X1.ToString("F3", inv),
                        row.Y1.ToString("F3", inv),
                        row.A1.ToString("F3", inv),
                        x2, y2, a2,
                        judge,
                        cx1, cy1, cx2, cy2,
                        m1, m2,
                        row.Reject ?? ""));

                    // 高帧率按行数攒批、低帧率按时间兜底，两头都不卡 UI 线程也不长时间看不到数据
                    if (++_pending >= FlushEvery || (now - _lastFlush).TotalSeconds >= 1)
                    {
                        _writer.Flush();
                        _pending = 0;
                        _lastFlush = now;
                    }
                }
                catch (Exception ex)
                {
                    LastError = ex.Message;
                    SafeClose();
                }
            }
        }

        /// <summary>出错时关掉写入器，自身绝不再抛（Stop 也会走这里）</summary>
        private void SafeClose()
        {
            try { if (_writer != null) _writer.Flush(); } catch (Exception ex) { ErrorLog.RecordLite("CsvLogger.SafeClose.Flush", ex.Message); }
            try { if (_writer != null) _writer.Dispose(); } catch (Exception ex) { ErrorLog.RecordLite("CsvLogger.SafeClose.Dispose", ex.Message); }
            _writer = null;
            _pending = 0;
            IsLogging = false;
        }

        /// <summary>停止记录</summary>
        public void Stop()
        {
            lock (_lock)
            {
                SafeClose();
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            Stop();
            _disposed = true;
        }

        // ------------------------------------------------------------------

        private static string ReadFirstLine(string path)
        {
            try
            {
                using (var sr = new StreamReader(path, Encoding.UTF8, true))
                {
                    string line = sr.ReadLine();
                    if (line == null) return null;
                    //UTF8 BOM 会被 StreamReader 吃掉，但手工建的带 BOM 文件仍可能留 0xFEFF
                    return line.TrimStart('\uFEFF').Trim();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.RecordLite("CsvLogger.ReadFirstLine", ex.Message);
                return null;
            }
        }

        /// <summary>把旧格式文件改名留档，返回新文件名。改名失败则返回 null（调用方照常追加）。</summary>
        private static string RotateLegacy(string path)
        {
            string dir = Path.GetDirectoryName(path);
            string name = Path.GetFileNameWithoutExtension(path);
            string ext = Path.GetExtension(path);
            for (int i = 1; i <= 99; i++)
            {
                string candidate = Path.Combine(dir, string.Format("{0}_旧格式{1}{2}", name, i, ext));
                if (File.Exists(candidate)) continue;
                try
                {
                    File.Move(path, candidate);
                    return candidate;
                }
                catch (Exception ex)
                {
                    ErrorLog.RecordLite("CsvLogger.RotateLegacy", ex.Message);
                    return null;
                }
            }
            return null;
        }
    }
}
