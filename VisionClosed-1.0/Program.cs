using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace VisionClosed
{
    internal static class Program
    {
        //单实例：现场双击两次会抢同一份 config.ini 和 CSV，计数互相覆盖
        private static Mutex _single;

        [STAThread]
        private static void Main()
        {
            bool created;
            _single = new Mutex(true, "Local\\VisionClosed.SingleInstance", out created);
            if (!created)
            {
                //已有实例在跑：静默退出（不弹模态框，否则看门狗反复拉起时会卡在这里）
                WriteLog("重复启动", "已有实例在运行，本次启动退出。");
                return;
            }

            // VC_EXLOG=1：记录所有异常（含被 catch 吞掉的），用于核对 VS 里弹的「异常已引发」到底是什么（临时调试）
            string exLog = Environment.GetEnvironmentVariable("VC_EXLOG");
            if (!string.IsNullOrEmpty(exLog))
            {
                int n = 0;
                AppDomain.CurrentDomain.FirstChanceException += (s, e) =>
                {
                    if (n++ > 300) return;
                    var ex = e.Exception;
                    try
                    {
                        File.AppendAllText(exLog,
                            DateTime.Now.ToString("HH:mm:ss.fff") + " " + ex.GetType().FullName + ": " + ex.Message
                            + "\r\n  at " + (ex.StackTrace ?? "(无堆栈，可能由外部代码抛出)").Replace("\r\n", "\r\n  at ") + "\r\n\r\n");
                    }
                    catch { }
                };
            }

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                WriteLog("UnhandledException", e.ExceptionObject.ToString());
            };
            Application.ThreadException += (s, e) =>
            {
                WriteLog("ThreadException", e.Exception.ToString());
            };
            try
            {
                ApplicationConfiguration.Initialize();
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                ErrorLog.Record("Program.Main", ex);
                WriteLog("Main catch", ex.ToString());
                try
                {
                    MessageBox.Show(ex.ToString(), "启动崩溃", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex2)
                {
                    ErrorLog.RecordLite("Program.Main.MessageBox", ex2.Message);
                }
            }
            finally
            {
                try { if (_single != null) _single.ReleaseMutex(); } catch (Exception ex) { ErrorLog.RecordLite("Program.Main.ReleaseMutex", ex.Message); }
                GC.KeepAlive(_single);
            }
        }

        /// <summary>
        /// 崩溃/重复启动记录。写到 exe 同目录 Data\crash.log（原来写相对路径，
        /// 装在 Program Files 下会因无写权限而二次崩溃）；那里也写不了才退到临时目录。
        /// 本方法自身绝不抛异常。
        /// </summary>
        private static void WriteLog(string tag, string body)
        {
            string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " [" + tag + "]\r\n" + body + "\r\n\r\n";
            try
            {
                string dir = Path.Combine(AppContext.BaseDirectory, "Data");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir, "crash.log"), text);
                return;
            }
            catch { }

            try
            {
                File.AppendAllText(Path.Combine(Path.GetTempPath(), "VisionClosed_crash.log"), text);
            }
            catch { }
        }
    }
}
