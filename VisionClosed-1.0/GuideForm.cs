using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace VisionClosed
{
    /// <summary>
    /// 界面「说明」按钮弹出的速查表窗口。
    /// 只读一份 Markdown（图表与补偿速查表.md），把里面的表格渲染成 HTML 显示；
    /// 程序里不写死表格内容，改 md 文件就等于改说明。
    /// 文件先由 csproj 复制到 exe 同目录，找不到时再向上回溯源码目录（开发时也能用）。
    /// 界面（控件与布局）全部在 GuideForm.Designer.cs 搭建，这里只写逻辑。
    /// </summary>
    public partial class GuideForm : Form
    {
        private const string FileName = "图表与补偿速查表.md";

        private readonly string _path;

        public GuideForm()
        {
            InitializeComponent();

            // 窗口尺寸按屏幕自适应（业务规则，不走设计器定值）
            Rectangle area = Screen.PrimaryScreen.WorkingArea;
            Size = new Size(Math.Min(1500, area.Width - 60), Math.Min(940, area.Height - 60));

            _path = FindGuideFile();
            lblSource.Text = _path == null ? "找不到速查表文件：" + FileName : "数据源：" + FileName;
            tip.SetToolTip(lblSource, _path ?? "文件未找到，请检查 exe 同目录");
            btnOpen.Enabled = _path != null;

            btnOpen.Click += OpenFile_Click;
            btnClose.Click += delegate { Close(); };
            Load += delegate { RenderGuide(); };
        }

        private void OpenFile_Click(object sender, EventArgs e)
        {
            if (_path == null) return;
            try
            {
                Process.Start(new ProcessStartInfo(_path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ErrorLog.Record("GuideForm.OpenFile_Click", ex);
                MessageBox.Show(this, "打不开文件：\n" + ex.Message, "提示",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RenderGuide()
        {
            string md = null;
            if (_path != null)
            {
                try { md = File.ReadAllText(_path, Encoding.UTF8); }
                catch { md = null; }
            }

            string html = md == null
                ? "<html><body style='font-family:Microsoft YaHei;padding:24px;color:#b00'>" +
                  "没读到速查表文件 " + WebUtility.HtmlEncode(FileName) +
                  "，请确认它和 exe 放在同一目录。</body></html>"
                : BuildHtml(md);

            // 中文全部转成数字实体，彻底避开 WebBrowser 的编码猜测
            browser.DocumentText = AsciiSafe(html);
        }

        // ─────────────────────────────────────────────────────────
        // 极简 Markdown → HTML：只认 #/##、> 引用、| 表格 |，够用就好
        // ─────────────────────────────────────────────────────────

        private const string Css =
            "body{font-family:'Microsoft YaHei',Arial,sans-serif;font-size:14px;color:#222;" +
            "margin:18px 22px 40px 22px;background:#fff}" +
            "h1{font-size:22px;color:#1a3b5c;border-bottom:2px solid #2f6fab;padding-bottom:8px;margin:0 0 10px 0}" +
            "h2{font-size:17px;color:#1a3b5c;margin:24px 0 8px 0;padding-left:9px;border-left:4px solid #2f6fab}" +
            "p.note{background:#f2f7fc;border:1px solid #d5e4f2;padding:8px 10px;color:#3c5a75;margin:8px 0;font-size:13px}" +
            "p.nav{margin:2px 0 16px 0;font-size:13px}" +
            "p.nav a{display:inline-block;background:#eef5fb;border:1px solid #c9dcee;color:#1a5b96;" +
            "padding:5px 12px;margin-right:8px;text-decoration:none}" +
            "p{line-height:1.6}" +
            "table{border-collapse:collapse;width:100%;margin:6px 0 18px 0;font-size:13px;table-layout:fixed}" +
            "th{background:#e8f0f8;color:#173c5c;font-weight:bold;text-align:left;padding:8px 9px;border:1px solid #c8d6e5}" +
            "td{padding:7px 9px;border:1px solid #d8e0e8;vertical-align:top;line-height:1.55;word-wrap:break-word}" +
            "tr.alt td{background:#fafbfd}" +
            "code{background:#f3f4f6;color:#8a4b00;padding:0 3px;font-family:Consolas,monospace;font-size:12px}" +
            "b{color:#12436b}";

        private static string BuildHtml(string md)
        {
            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html><head>")
              .Append("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\" />")
              .Append("<style>").Append(Css).Append("</style></head><body>");

            string[] lines = md.Replace("\r\n", "\n").Split('\n');

            // 顶部放两个跳转按钮，长文档不用一直往下滚
            var heads = new List<string>();
            for (int i = 0; i < lines.Length; i++)
            {
                string t = lines[i].Trim();
                if (t.StartsWith("## ")) heads.Add(t.Substring(3));
            }
            int h2Index = 0;

            var table = new List<string>();
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line.StartsWith("|"))
                {
                    table.Add(line);
                    continue;
                }

                FlushTable(sb, table);
                string t = line.Trim();
                if (t.Length == 0) continue;
                if (t.StartsWith("## "))
                {
                    h2Index++;
                    sb.Append("<h2 id='s").Append(h2Index).Append("'>")
                      .Append(Inline(t.Substring(3))).Append("</h2>");
                }
                else if (t.StartsWith("# "))
                {
                    sb.Append("<h1>").Append(Inline(t.Substring(2))).Append("</h1>");
                    if (heads.Count > 0)
                    {
                        sb.Append("<p class='nav'>跳到：");
                        for (int k = 0; k < heads.Count; k++)
                            sb.Append("<a href='#s").Append(k + 1).Append("'>")
                              .Append(Inline(heads[k])).Append("</a>");
                        sb.Append("</p>");
                    }
                }
                else if (t.StartsWith("> "))
                    sb.Append("<p class='note'>").Append(Inline(t.Substring(2))).Append("</p>");
                else
                    sb.Append("<p>").Append(Inline(t)).Append("</p>");
            }
            FlushTable(sb, table);

            sb.Append("</body></html>");
            return sb.ToString();
        }

        private static void FlushTable(StringBuilder sb, List<string> rows)
        {
            if (rows.Count == 0) return;

            var parsed = new List<List<string>>();
            for (int i = 0; i < rows.Count; i++)
            {
                if (IsSeparator(rows[i])) continue;
                parsed.Add(SplitCells(rows[i]));
            }
            if (parsed.Count == 0) { rows.Clear(); return; }

            int cols = 0;
            for (int i = 0; i < parsed.Count; i++) cols = Math.Max(cols, parsed[i].Count);
            if (cols == 0) { rows.Clear(); return; }

            // 按各列最长文本估计宽度，内容多的列分得更宽
            var weight = new double[cols];
            for (int i = 0; i < parsed.Count; i++)
                for (int c = 0; c < parsed[i].Count; c++)
                    weight[c] = Math.Max(weight[c], Math.Min(StripMarkup(parsed[i][c]).Length, 60));
            double sum = 0;
            for (int c = 0; c < cols; c++) { weight[c] = Math.Max(weight[c], 8); sum += weight[c]; }

            // 纯按长度分权重会把第一列压成几十像素、字挤成竖排；
            // 给每列一个最小宽度，不足的部分从宽列按比例扣回来
            var pct = new double[cols];
            double minPct = Math.Min(10.0, 90.0 / cols);
            double deficit = 0;
            for (int c = 0; c < cols; c++)
            {
                pct[c] = weight[c] / sum * 100;
                if (pct[c] < minPct) { deficit += minPct - pct[c]; pct[c] = minPct; }
            }
            if (deficit > 0)
            {
                double spare = 0;
                for (int c = 0; c < cols; c++) if (pct[c] > minPct) spare += pct[c] - minPct;
                if (spare > 0)
                    for (int c = 0; c < cols; c++)
                        if (pct[c] > minPct) pct[c] -= deficit * (pct[c] - minPct) / spare;
            }

            sb.Append("<table><colgroup>");
            for (int c = 0; c < cols; c++)
                sb.Append("<col style='width:")
                  .Append(pct[c].ToString("0.0", System.Globalization.CultureInfo.InvariantCulture))
                  .Append("%' />");
            sb.Append("</colgroup>");

            for (int r = 0; r < parsed.Count; r++)
            {
                bool head = r == 0;
                string tag = head ? "th" : "td";
                if (head) sb.Append("<thead>");
                else if (r == 1) sb.Append("<tbody>");
                if (!head && r % 2 == 0) sb.Append("<tr class='alt'>");
                else sb.Append("<tr>");

                var cells = parsed[r];
                for (int c = 0; c < cols; c++)
                    sb.Append('<').Append(tag).Append('>')
                      .Append(Inline(c < cells.Count ? cells[c] : ""))
                      .Append("</").Append(tag).Append('>');

                sb.Append("</tr>");
                if (head) sb.Append("</thead>");
            }
            if (parsed.Count > 1) sb.Append("</tbody>");
            sb.Append("</table>");
            rows.Clear();
        }

        private static bool IsSeparator(string row)
        {
            for (int i = 0; i < row.Length; i++)
            {
                char c = row[i];
                if (c == '|' || c == '-' || c == ':' || c == ' ' || c == '\t') continue;
                return false;
            }
            return true;
        }

        /// <summary>按未转义的竖线切单元格：\| 是单元格里的字面竖线（绝对值符号）</summary>
        private static List<string> SplitCells(string row)
        {
            var cells = new List<string>();
            var cur = new StringBuilder();
            for (int i = 1; i < row.Length; i++)
            {
                char c = row[i];
                if (c == '\\' && i + 1 < row.Length && row[i + 1] == '|')
                {
                    cur.Append('|');
                    i++;
                }
                else if (c == '|')
                {
                    cells.Add(cur.ToString().Trim());
                    cur.Length = 0;
                }
                else cur.Append(c);
            }
            if (cur.Length > 0) cells.Add(cur.ToString().Trim());
            return cells;
        }

        private static string StripMarkup(string s) =>
            s.Replace("**", "").Replace("`", "").Replace("<br>", " ").Replace("<br/>", " ");

        private static readonly Regex BoldRx = new Regex(@"\*\*(.+?)\*\*", RegexOptions.Compiled);
        private static readonly Regex CodeRx = new Regex(@"`(.+?)`", RegexOptions.Compiled);

        private static string Inline(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            // <br> 先换成占位符，免得被 HtmlEncode 吃掉
            string t = s.Replace("<br/>", "\u0002").Replace("<br>", "\u0002");
            t = WebUtility.HtmlEncode(t);
            t = BoldRx.Replace(t, "<b>$1</b>");
            t = CodeRx.Replace(t, "<code>$1</code>");
            return t.Replace("\u0002", "<br/>");
        }

        /// <summary>非 ASCII 全部转成 &#NNNN;，WebBrowser 不猜编码也不会乱码</summary>
        private static string AsciiSafe(string html)
        {
            var sb = new StringBuilder(html.Length + 2048);
            for (int i = 0; i < html.Length; i++)
            {
                char c = html[i];
                if (c > 127) sb.Append("&#").Append((int)c).Append(';');
                else sb.Append(c);
            }
            return sb.ToString();
        }

        private static string FindGuideFile()
        {
            string baseDir = AppContext.BaseDirectory;
            var candidates = new List<string>();
            candidates.Add(Path.Combine(baseDir, FileName));
            candidates.Add(Path.Combine(baseDir, "docs", FileName));

            // 开发时 md 在仓库根，从 bin\x64\Release\net8.0-windows 往上找几层
            DirectoryInfo dir = new DirectoryInfo(baseDir);
            for (int i = 0; i < 6 && dir != null; i++)
            {
                candidates.Add(Path.Combine(dir.FullName, FileName));
                dir = dir.Parent;
            }

            for (int i = 0; i < candidates.Count; i++)
                if (File.Exists(candidates[i])) return candidates[i];
            return null;
        }
    }
}
