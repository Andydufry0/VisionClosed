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

namespace RRD_Vision._1._0
{
    public partial class UserControl_Log : UserControl
    {
        private static readonly object _logLock = new object(); // 静态锁，所有实例共享
        private string _logPath;

        public UserControl_Log()
        {
            _logPath = "./Data/Log.log";
            InitializeComponent();
            this.Dock = DockStyle.Fill;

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
                }
            }
        }

        /// <summary>
        /// 输出日志
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="color"></param>
        /// 
        public void LogMsg(string msg, System.Drawing.Color color = default)
        {

            if (richTextBox1.InvokeRequired)
            {
                richTextBox1.Invoke(new Action(() => LogMsg(msg, color)));
                return;
            }

            // 删除最早行（当超过限制时）
            if (this.richTextBox1.Lines.Length >= 100)
            {
                int firstLineEnd = this.richTextBox1.GetFirstCharIndexFromLine(1);
                if (firstLineEnd >= 0) // 确保找到第二行
                {
                    this.richTextBox1.Select(0, firstLineEnd);
                    this.richTextBox1.SelectedText = "";
                }
            }

            // 添加新日志（保留格式）
            this.richTextBox1.SelectionStart = this.richTextBox1.TextLength;
            this.richTextBox1.SelectionColor = color == default ? System.Drawing.Color.Black : color;
            string logmsg = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} ▶ {msg}{Environment.NewLine}";
            this.richTextBox1.AppendText(logmsg);
            this.richTextBox1.ScrollToCaret();

            Task.Run(() => SaveLogToLocal(logmsg));
        }
        /// <summary>
        /// 保存日志
        /// </summary>
        /// <param name="logmsg"></param>

        private void SaveLogToLocal(string logmsg)
        {
            // 确保目录存在
            string dir = Path.GetDirectoryName(_logPath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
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
        }

    }
}
