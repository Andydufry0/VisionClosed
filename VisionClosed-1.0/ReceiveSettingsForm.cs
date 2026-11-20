using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace VisionClosed
{
    /// <summary>
    /// 菜单「接收设置」弹窗：报文怎么切成帧、一帧怎么拆成 X1,Y1,A1,X2,Y2,A2,标志。
    /// 只改格式，不碰通讯连接；点确定后由主窗体写进 ParseFormat 并落盘。
    /// 下方的试解析把粘进来的真实报文当场切一遍，格式配错立刻看得出来。
    /// 界面（控件与布局）全部在 ReceiveSettingsForm.Designer.cs 搭建，这里只写逻辑。
    /// </summary>
    public partial class ReceiveSettingsForm : Form
    {
        public ReceiveSettingsForm()
        {
            InitializeComponent();

            // 事件绑定（设计器管不了的动态行为）
            txtPrefix.TextChanged += delegate { UpdatePreview(); };
            cboSep.TextChanged += delegate { UpdatePreview(); };
            cboSep.SelectedIndexChanged += delegate { UpdatePreview(); };
            cboSuffix.TextChanged += delegate { UpdatePreview(); };
            cboSuffix.SelectedIndexChanged += delegate { UpdatePreview(); };
            chkStrict.CheckedChanged += delegate { UpdatePreview(); };
            txtSample.TextChanged += delegate { UpdatePreview(); };
            btnDefault.Click += delegate { UseDefaults(); };
        }

        /// <summary>数据前缀，数值前面固定出现的字样，没有就空</summary>
        public string PrefixText { get { return txtPrefix.Text; } }

        /// <summary>分隔符（下拉里显示的那种文本，交给 ParseFormat.Decode 还原）</summary>
        public string SepText { get { return cboSep.Text; } }

        /// <summary>帧尾标记</summary>
        public string SuffixText { get { return cboSuffix.Text; } }

        /// <summary>严格模式：格式不符判失败，不自动兜底</summary>
        public bool Strict { get { return chkStrict.Checked; } }

        /// <summary>打开前把当前生效的格式灌进来</summary>
        public void SetValues(string prefix, string sep, string suffix, bool strict)
        {
            txtPrefix.Text = prefix ?? "";
            cboSep.Text = string.IsNullOrEmpty(sep) ? "（无）" : sep;
            cboSuffix.Text = string.IsNullOrEmpty(suffix) ? "（无）" : suffix;
            chkStrict.Checked = strict;
            UpdatePreview();
        }

        private void UseDefaults()
        {
            txtPrefix.Text = "";
            cboSep.Text = ",";
            cboSuffix.Text = "\\r\\n";
            chkStrict.Checked = false;
            txtSample.Text = "1.234,5.678,0,2.345,6.789,0,1;";
            UpdatePreview();
        }

        // ─────────────────────────── 试解析 ───────────────────────────

        private void UpdatePreview()
        {
            if (lblResult == null) return;
            lblResult.ForeColor = Color.FromArgb(45, 45, 45);

            string text = txtSample.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                lblResult.Text = "（粘一段报文进来就能试）";
                return;
            }

            var fmt = new ParseFormat
            {
                XPrefix = PrefixText,
                Sep = ParseFormat.Decode(SepText),
                Suffix = ParseFormat.Decode(SuffixText)
            };
            bool strict = Strict;

            string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n')
                                 .Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

            string frame = null;
            for (int i = 0; i < lines.Length && frame == null; i++)
            {
                string[] parts = fmt.SplitFrames(lines[i], strict);
                if (parts.Length > 0) frame = parts[0];
            }
            if (frame == null)
            {
                Fail("切不出完整帧：帧尾 [" + ToText(SuffixText) + "] 对不上");
                return;
            }

            string[] toks = fmt.Tokens(frame, strict);
            if (toks == null || toks.Length < 2) toks = fmt.AutoTokens(frame);

            var vals = new List<double>(8);
            for (int i = 0; i < toks.Length; i++)
            {
                string p = toks[i].Trim().TrimEnd('.', ',', ';');
                double d;
                if (double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture, out d)
                    && !double.IsNaN(d) && !double.IsInfinity(d)) vals.Add(d);
            }
            if (vals.Count < 2)
            {
                Fail(strict ? "严格模式解析失败：前缀 / 分隔符与报文不符" : "抓不到数字，检查分隔符");
                return;
            }

            string body;
            if (vals.Count >= 7)
                body = string.Format("X1={0:0.###}  Y1={1:0.###}  A1={2:0.###}  X2={3:0.###}  Y2={4:0.###}  A2={5:0.###}  标志={6}",
                                     vals[0], vals[1], vals[2], vals[3], vals[4], vals[5], (int)Math.Round(vals[6]));
            else if (vals.Count >= 5)
                body = string.Format("只切到 {0} 个数：X1={1:0.###} Y1={2:0.###} A1={3:0.###} X2={4:0.###} Y2={5:0.###}（缺 A2 / 标志）",
                                     vals.Count, vals[0], vals[1], vals[2], vals[3], vals[4]);
            else
                body = string.Format("只切到 {0} 个数：X1={1:0.###} Y1={2:0.###}（点位 2 不会有数据）",
                                     vals.Count, vals[0], vals[1]);

            lblResult.Text = body + "      共 " + vals.Count + " 个数字";
            if (vals.Count < 7) lblResult.ForeColor = Color.FromArgb(150, 95, 10);
        }

        private void Fail(string msg)
        {
            lblResult.ForeColor = Color.FromArgb(180, 40, 40);
            lblResult.Text = msg;
        }

        private static string ToText(string s)
        {
            if (s == null) return "";
            return s.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t");
        }
    }
}
