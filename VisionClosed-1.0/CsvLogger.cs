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
        public bool Ok;             //最终判定：只按各点位 X/Y 范围本地判（出框 NG），报文标志 1/2 不参与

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
            "时间戳,X1,Y1,角度1,X2,Y2,角度2,判定,补偿X1,补偿Y1,补偿X2,补偿Y2,补偿方法1,补偿方法2";

        private StreamWriter _writer;
        private readonly object _lock = new object();
        private bool _disposed;
        private int _pending;
        private DateTime _lastFlush;

        /// <summary>是否正在记录</summary>
        public bool IsLogging { get; private set; }

        /// <summary>表头版本不匹配时被改名的旧文件名，供 UI 提示用；无改名则为 null。</summary>
        public string LegacyRenamed { get; private set; }

        /// <summary>开始记录到指定文件。文件已存在则追加，否则新建并写表头。</summary>
        public void Start(string filePath)
        {
            lock (_lock)
            {
                if (_disposed) throw new ObjectDisposedException(nameof(CsvLogger));
                Stop();

                if (string.IsNullOrEmpty(filePath))
                    throw new ArgumentException("文件路径不能为空", nameof(filePath));

                LegacyRenamed = null;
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
                        LegacyRenamed = RotateLegacy(filePath);
                    }
                }

                _writer = new StreamWriter(filePath, true, Encoding.UTF8);
                if (needHeader) _writer.WriteLine(Header);

                _pending = 0;
                _lastFlush = DateTime.Now;
                IsLogging = true;
            }
        }

        /// <summary>一帧只写一行：报文原格式 + 判定；算出补偿时行尾追加补偿值和算法名（没算出的点留空）。</summary>
        public void Log(CsvRow row)
        {
            lock (_lock)
            {
                if (!IsLogging || _writer == null) return;

                DateTime now = DateTime.Now;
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

                _writer.WriteLine(string.Join(",",
                    now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                    row.X1.ToString("F3", inv),
                    row.Y1.ToString("F3", inv),
                    row.A1.ToString("F3", inv),
                    x2, y2, a2,
                    row.Ok ? "OK" : "NG",
                    cx1, cy1, cx2, cy2,
                    m1, m2));

                // 高帧率按行数攒批、低帧率按时间兜底，两头都不卡 UI 线程也不长时间看不到数据
                if (++_pending >= FlushEvery || (now - _lastFlush).TotalSeconds >= 1)
                {
                    _writer.Flush();
                    _pending = 0;
                    _lastFlush = now;
                }
            }
        }

        /// <summary>停止记录</summary>
        public void Stop()
        {
            lock (_lock)
            {
                if (_writer != null)
                {
                    _writer.Flush();
                    _writer.Dispose();
                    _writer = null;
                }
                _pending = 0;
                IsLogging = false;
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
            catch
            {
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
                catch
                {
                    return null;
                }
            }
            return null;
        }
    }
}
