using System;
using System.IO;
using System.Text;

namespace VisionClosed
{
    /// <summary>一帧的完整记录：原始值、判定、补偿结果与当时的工艺参数。</summary>
    public struct CsvRow
    {
        public string Point;        //点位名（点位 1 / 点位 2），一帧两行各占一行
        public float RawX;          //原始 DX
        public float RawY;          //原始 DY
        public float Angle;         //报文里的角度（A1 / A2），仅记录不下发
        public int Flag;            //报文标志：1=OK 2=NG 3=无产品 0=未带
        public bool LocalOk;        //本地圆判定（只看这一路的 X/Y 是否在判定圆内）
        public double Radius;       //原始偏差模长
        public bool Ok;             //最终判定：报文标志优先
        public double Tol;          //判定半径
        public bool HasComp;        //本帧是否算出了补偿（批次末帧）
        public float CompX;         //补偿 DX（无补偿时为 0）
        public float CompY;         //补偿 DY
        public bool Sent;           //补偿值是否真的下发给了机床
        public int Samples;         //采样数量（本批应采点数）
        public int MethodIndex;     //补偿方法序号
        public string MethodName;   //补偿方法名
        public string Remark;       //备注：全越限保持 / 死区 / 空
    }

    /// <summary>
    /// CSV 日志记录器：一帧一行，记录原始坐标、判定结果、补偿值和当时的工艺参数。
    /// 列顺序固定，新增列一律追加在末尾，方便老脚本按列号继续读。
    /// 文件格式（一帧两行，每行一个点位）：
    /// 时间戳,点位,原始X,原始Y,角度,报文标志,本地判定,补偿X,补偿Y,是否有补偿,半径,判定,判定半径,
    /// 采样数量,补偿方法序号,补偿方法,是否发送,备注
    /// </summary>
    public class CsvLogger : IDisposable
    {
        private const int FlushEvery = 50;    //高帧率时攒够这么多行刷一次盘，别每帧都卡 UI 线程

        private const string Header =
            "时间戳,点位,原始X,原始Y,角度,报文标志,本地判定,补偿X,补偿Y,是否有补偿,半径,判定,判定半径,采样数量,补偿方法序号,补偿方法,是否发送,备注";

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

        /// <summary>一帧只写一行：这一帧所在批次算出了补偿就带值，否则补偿列留空。</summary>
        public void Log(CsvRow row)
        {
            lock (_lock)
            {
                if (!IsLogging || _writer == null) return;

                DateTime now = DateTime.Now;
                string method = row.MethodName ?? "";
                if (method.IndexOf(',') >= 0) method = method.Replace(',', ' ');   //别让方法名破坏列
                string remark = row.Remark ?? "";
                string point = row.Point ?? "";

                _writer.WriteLine(
                    "{0:yyyy-MM-dd HH:mm:ss.fff},{1},{2:F3},{3:F3},{4:F3},{5},{6},{7:F3},{8:F3},{9},{10:F3},{11},{12:F3},{13},{14},{15},{16},{17}",
                    now,
                    point,
                    row.RawX, row.RawY,
                    row.Angle,
                    row.Flag,
                    row.LocalOk ? "圆内" : "圆外",
                    row.CompX, row.CompY,
                    row.HasComp ? 1 : 0,
                    row.Radius,
                    row.Ok ? "OK" : "NG",
                    row.Tol,
                    row.Samples,
                    row.MethodIndex,
                    method,
                    row.Sent ? 1 : 0,
                    remark);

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
