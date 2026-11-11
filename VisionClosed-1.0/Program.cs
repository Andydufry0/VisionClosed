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
