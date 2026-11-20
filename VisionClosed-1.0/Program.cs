using System;
using System.IO;
using System.Windows.Forms;

namespace VisionClosed
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // VC_EXLOG=1：记录所有异常（含被 catch 吞掉的），用于核对 VS 里弹的「异常已引发」到底是什么（临时调试）
            string exLog = Environment.GetEnvironmentVariable("VC_EXLOG");
            if (!string.IsNullOrEmpty(exLog))
            {
                int n = 0;
                AppDomain.CurrentDomain.FirstChanceException += (s, e) =>
                {
                    if (n++ > 300) return;
                    var ex = e.Exception;
                    File.AppendAllText(exLog,
                        DateTime.Now.ToString("HH:mm:ss.fff") + " " + ex.GetType().FullName + ": " + ex.Message
                        + "\r\n  at " + (ex.StackTrace ?? "(无堆栈，可能由外部代码抛出)").Replace("\r\n", "\r\n  at ") + "\r\n\r\n");
                };
            }

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                File.AppendAllText("crash.log", DateTime.Now + " UnhandledException:\r\n" + e.ExceptionObject + "\r\n\r\n");
            };
            Application.ThreadException += (s, e) =>
            {
                File.AppendAllText("crash.log", DateTime.Now + " ThreadException:\r\n" + e.Exception + "\r\n\r\n");
            };
            try
            {
                ApplicationConfiguration.Initialize();
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                File.AppendAllText("crash.log", DateTime.Now + " Main catch:\r\n" + ex + "\r\n\r\n");
                MessageBox.Show(ex.ToString(), "启动崩溃", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
