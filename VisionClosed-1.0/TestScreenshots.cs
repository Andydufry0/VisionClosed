using System.Text;
using System.Windows.Forms;

namespace VisionClosed
{
    /// <summary>
    /// 测试截图辅助方法：Dump 控件树、菜单结构。
    /// 从 MainForm 拆出，用于 VC_SHOT/VC_DIALOG/VC_COMM 等环境变量触发的自动化测试。
    /// </summary>
    internal static class TestScreenshots
    {
        /// <summary>递归 Dump 控件树到 StringBuilder</summary>
        public static void Dump(Control parent, int depth, StringBuilder sb)
        {
            for (int i = 0; i < parent.Controls.Count; i++)
            {
                Control c = parent.Controls[i];
                string txt = c.Text == null ? "" : c.Text.Replace("\r", " ").Replace("\n", " ");
                if (txt.Length > 22) txt = txt.Substring(0, 22);
                sb.Append(new string(' ', depth * 2))
                  .Append(c.GetType().Name).Append(" [").Append(c.Name).Append("] ")
                  .Append(c.Left).Append(',').Append(c.Top).Append(' ')
                  .Append(c.Width).Append('x').Append(c.Height)
                  .Append("  \"").Append(txt).Append("\"").AppendLine();
                Dump(c, depth + 1, sb);
            }
        }

        /// <summary>Dump 菜单栏结构</summary>
        public static void DumpMenu(MenuStrip strip, int depth, StringBuilder sb)
        {
            if (strip == null) return;
            foreach (ToolStripItem it in strip.Items)
                DumpMenuItem(it, depth, sb);
        }

        private static void DumpMenuItem(ToolStripItem it, int depth, StringBuilder sb)
        {
            string pad = new string(' ', depth * 2);
            sb.Append(pad).Append("- ").Append(it.GetType().Name).Append(" [").Append(it.Name).Append("] \"")
              .Append(it.Text).Append('"').AppendLine();
            var mi = it as ToolStripMenuItem;
            if (mi != null)
                foreach (ToolStripItem sub in mi.DropDownItems)
                    DumpMenuItem(sub, depth + 1, sb);
        }
    }
}
