using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionClosed
{
    public partial class UserControl_Log : UserControl
    {
        private static readonly object _logLock = new object(); // 静态锁，所有实例共享

        private const int MaxLines = 200;    // 文本框最多保留行数
        private const int TrimBatch = 100;   // 超限时一次裁掉的行数（批量裁，避免每帧都重排）

        private readonly Action<string, Color, bool> _logAct;  // 跨线程投递用的委托，建一次复用
        private string _logPath;
        private int _lineCount;              // 自己数行，避免每帧读 richTextBox.Lines
        private volatile bool _dirReady;     // 目录建过一次就不用再问系统（CreateDirectory 是系统调用）

        public UserControl_Log()
        {
            _logPath = System.IO.Path.Combine(AppContext.BaseDirectory, "Data", "Log.log");
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            richTextBox1.ForeColor = LogForeColor;
            _logAct = LogMsg;
        }

        /// <summary>按背景明暗给出默认文字色：浅底黑字、深底浅字。</summary>
        private Color LogForeColor =>
            Luminance(richTextBox1.BackColor) < 128 ? Color.Gainsboro : Color.Black;

        private static int Luminance(Color c) => (c.R * 299 + c.G * 587 + c.B * 114) / 1000;

        /// <summary>
        /// 传入的颜色若和背景太接近（例如白底上的 LightGray），回退成默认文字色，
        /// 避免日志"输出了却看不见"。语义色（红/绿等）对比度够时原样保留。
        /// </summary>
        private Color EnsureReadable(Color c)
        {
            if (c == default) return LogForeColor;
            int back = Luminance(richTextBox1.BackColor);
            return Math.Abs(Luminance(c) - back) < 80 ? LogForeColor : c;
        }


        [Description("日志文件保存路径"), Category("自定义")]
        public string LogPath
        {
            get => _logPath;
            set
            {
                // 可选：添加路径验证逻辑
                if (!string.IsNullOrEmpty(value))
                {
                    _logPath = value;
                    _dirReady = false;
                }
            }
        }

        /// <summary>
        /// 输出日志
        /// </summary>
        /// <param name="msg">内容</param>
        /// <param name="color">文字颜色</param>
        /// <param name="saveFile">false 时只显示到界面、不落 Log.log（高频数据走自己的 CSV）</param>
        public void LogMsg(string msg, System.Drawing.Color color = default, bool saveFile = true)
        {

            if (richTextBox1.InvokeRequired)
            {
                richTextBox1.Invoke(_logAct, msg, color, saveFile);
                return;
            }

            // 超过上限才批量裁一次。
            // 原来每帧判断 richTextBox1.Lines.Length：这个属性会把整段文本按行拆成 string[]，
            // 25fps 下每秒产生几千个临时字符串；这里改成自己维护行计数。
            if (_lineCount >= MaxLines)
            {
                int cut = this.richTextBox1.GetFirstCharIndexFromLine(TrimBatch);
                if (cut > 0)
                {
                    this.richTextBox1.Select(0, cut);
                    this.richTextBox1.SelectedText = "";
                    _lineCount -= TrimBatch;
                }
                else
                {
                    this.richTextBox1.Clear();
                    _lineCount = 0;
                }
            }

            // 添加新日志（保留格式）
            this.richTextBox1.SelectionStart = this.richTextBox1.TextLength;
            this.richTextBox1.SelectionColor = EnsureReadable(color);
            string logmsg = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} ▶ {msg}{Environment.NewLine}";
            this.richTextBox1.AppendText(logmsg);
            this.richTextBox1.ScrollToCaret();
            _lineCount++;

            if (saveFile) Task.Run(() => SaveLogToLocal(logmsg));
        }
        /// <summary>
        /// 保存日志
        /// </summary>
        /// <param name="logmsg"></param>

        private void SaveLogToLocal(string logmsg)
        {
            // 确保目录存在（只问一次，别每条日志都调 CreateDirectory）
            if (!_dirReady)
            {
                string dir = Path.GetDirectoryName(_logPath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                _dirReady = true;
            }

            lock (_logLock)
            {
                using (var sw = new StreamWriter(_logPath, true, Encoding.UTF8))
                {
                    sw.Write(logmsg);
                }
            }
        }        /// <summary>
                 /// 清空log
                 /// </summary>
        public void ClearLog()
        {
            this.richTextBox1.Clear();
            _lineCount = 0;
        }

    }
}
