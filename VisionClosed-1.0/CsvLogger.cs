using System;
using System.IO;
using System.Text;

namespace VisionClosed
{
    /// <summary>
    /// CSV 日志记录器：一帧一行，记录原始坐标、时间戳和（本批次产生时）补偿值。
    /// 文件格式：时间戳,原始X,原始Y,补偿X,补偿Y,是否有补偿
    /// </summary>
    public class CsvLogger : IDisposable
    {
        private const int FlushEvery = 50;    //高帧率时攒够这么多行刷一次盘，别每帧都卡 UI 线程

        private StreamWriter _writer;
        private readonly object _lock = new object();
        private bool _disposed;
        private int _pending;
        private DateTime _lastFlush;

        /// <summary>是否正在记录</summary>
        public bool IsLogging { get; private set; }

        /// <summary>开始记录到指定文件。文件已存在则追加，否则新建并写表头。</summary>
        public void Start(string filePath)
        {
            lock (_lock)
            {
                if (_disposed) throw new ObjectDisposedException(nameof(CsvLogger));
                Stop();

                if (string.IsNullOrEmpty(filePath))
                    throw new ArgumentException("文件路径不能为空", nameof(filePath));

                bool fileExists = File.Exists(filePath);
                _writer = new StreamWriter(filePath, true, Encoding.UTF8);
                if (!fileExists) _writer.WriteLine("时间戳,原始X,原始Y,补偿X,补偿Y,是否有补偿");

                _pending = 0;
                _lastFlush = DateTime.Now;
                IsLogging = true;
            }
        }

        /// <summary>一帧只写一行：这一帧所在批次算出了补偿就带值，否则补偿列留空。</summary>
        public void Log(float rawX, float rawY, bool hasComp, float compX, float compY)
        {
            lock (_lock)
            {
                if (!IsLogging || _writer == null) return;

                DateTime now = DateTime.Now;
                if (hasComp)
                    _writer.WriteLine("{0:yyyy-MM-dd HH:mm:ss.fff},{1:F3},{2:F3},{3:F3},{4:F3},1",
                        now, rawX, rawY, compX, compY);
                else
                    _writer.WriteLine("{0:yyyy-MM-dd HH:mm:ss.fff},{1:F3},{2:F3},,,0",
                        now, rawX, rawY);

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
    }
}
