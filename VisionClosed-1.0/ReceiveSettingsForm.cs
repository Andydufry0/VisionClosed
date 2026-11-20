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
    /// </summary>
    public class ReceiveSettingsForm : Form
    {
        private readonly TextBox _txtPrefix = new TextBox();
        private readonly ComboBox _cboSep = new ComboBox();
        private readonly ComboBox _cboSuffix = new ComboBox();
        private readonly CheckBox _chkStrict = new CheckBox();
        private readonly TextBox _txtSample = new TextBox();
        private readonly Label _lblResult = new Label();

        /// <summary>数据前缀，数值前面固定出现的字样，没有就空</summary>
        public string PrefixText { get { return _txtPrefix.Text; } }

        /// <summary>分隔符（下拉里显示的那种文本，交给 ParseFormat.Decode 还原）</summary>
        public string SepText { get { return _cboSep.Text; } }

        /// <summary>帧尾标记</summary>
        public string SuffixText { get { return _cboSuffix.Text; } }

        /// <summary>严格模式：格式不符判失败，不自动兜底</summary>
        public bool Strict { get { return _chkStrict.Checked; } }

        public ReceiveSettingsForm()
        {
            BuildUi();
        }

        /// <summary>打开前把当前生效的格式灌进来</summary>
        public void SetValues(string prefix, string sep, string suffix, bool strict)
        {
            _txtPrefix.Text = prefix ?? "";
            _cboSep.Text = string.IsNullOrEmpty(sep) ? "（无）" : sep;
            _cboSuffix.Text = string.IsNullOrEmpty(suffix) ? "（无）" : suffix;
            _chkStrict.Checked = strict;
            UpdatePreview();
        }

        private void UseDefaults()
        {
            _txtPrefix.Text = "";
            _cboSep.Text = ",";
            _cboSuffix.Text = "\\r\\n";
            _chkStrict.Checked = false;
            _txtSample.Text = "1.234,5.678,0,2.345,6.789,0,1;";
            UpdatePreview();
        }

        // ─────────────────────────── 界面 ───────────────────────────

        private void BuildUi()
        {
            Text = "接收设置 · 报文解析";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(680, 566);
            BackColor = Color.White;
            Font = new Font("微软雅黑", 9F);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(16, 14, 16, 12)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 184F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

            var hint = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(95, 94, 90),
                Margin = new Padding(0, 0, 0, 4),
                Text = "视觉软件一帧发 7 个数：X1 , Y1 , A1 , X2 , Y2 , A2 , 标志" +
                       "（1 = OK　2 = NG　3 = 无产品，整帧丢弃）\r\n" +
                       "三项都选「（无）」= 完全不看格式，自动抓数字。"
            };
            root.Controls.Add(hint, 0, 0);
            root.Controls.Add(BuildGrid(), 0, 1);

            root.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(95, 94, 90),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "试解析：把一段真实报文粘到下面，立刻看切出来的字段对不对"
            }, 0, 2);

            _txtSample.Multiline = true;
            _txtSample.ScrollBars = ScrollBars.Vertical;
            _txtSample.Dock = DockStyle.Fill;
            _txtSample.Font = new Font("Consolas", 9.5F);
            _txtSample.Margin = new Padding(0, 0, 0, 4);
            _txtSample.Text = "1.234,5.678,0,2.345,6.789,0,1;";
            _txtSample.TextChanged += delegate { UpdatePreview(); };
            root.Controls.Add(_txtSample, 0, 3);

            _lblResult.Dock = DockStyle.Fill;
            _lblResult.BorderStyle = BorderStyle.FixedSingle;
            _lblResult.BackColor = Color.FromArgb(246, 248, 250);
            _lblResult.TextAlign = ContentAlignment.MiddleLeft;
            _lblResult.Padding = new Padding(8, 0, 8, 0);
            _lblResult.Margin = new Padding(0, 4, 0, 8);
            root.Controls.Add(_lblResult, 0, 4);

            root.Controls.Add(BuildButtons(), 0, 5);
            Controls.Add(root);
        }

        private Control BuildGrid()
        {
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 4,
                Margin = new Padding(0)
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            for (int i = 0; i < 4; i++) grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));

            _txtPrefix.Dock = DockStyle.Fill;
            _txtPrefix.Margin = new Padding(0, 8, 10, 8);
            _txtPrefix.TextChanged += delegate { UpdatePreview(); };

            _cboSep.DropDownStyle = ComboBoxStyle.DropDown;
            _cboSep.Dock = DockStyle.Fill;
            _cboSep.Margin = new Padding(0, 6, 10, 6);
            _cboSep.Items.AddRange(new object[] { ",", ";", "（空格）", "（Tab）", "（无）" });
            _cboSep.TextChanged += delegate { UpdatePreview(); };
            _cboSep.SelectedIndexChanged += delegate { UpdatePreview(); };

            _cboSuffix.DropDownStyle = ComboBoxStyle.DropDown;
            _cboSuffix.Dock = DockStyle.Fill;
            _cboSuffix.Margin = new Padding(0, 6, 10, 6);
            _cboSuffix.Items.AddRange(new object[] { "\\r\\n", "\\n", "\\r", "（无）" });
            _cboSuffix.TextChanged += delegate { UpdatePreview(); };
            _cboSuffix.SelectedIndexChanged += delegate { UpdatePreview(); };

            _chkStrict.Dock = DockStyle.Fill;
            _chkStrict.Text = "严格模式：格式不符直接判失败，不自动兜底";
            _chkStrict.CheckedChanged += delegate { UpdatePreview(); };

            grid.Controls.Add(RowLabel("数据前缀"), 0, 0);
            grid.Controls.Add(_txtPrefix, 1, 0);
            grid.Controls.Add(Hint("数值前面固定出现的字样，例如 V1= ；没有就留空"), 2, 0);

            grid.Controls.Add(RowLabel("分隔符"), 0, 1);
            grid.Controls.Add(_cboSep, 1, 1);
            grid.Controls.Add(Hint("每两个数之间的分隔：逗号 / 分号 / 空格 / Tab"), 2, 1);

            grid.Controls.Add(RowLabel("帧尾标记"), 0, 2);
            grid.Controls.Add(_cboSuffix, 1, 2);
            grid.Controls.Add(Hint("一帧结束的标志，串口常用 \\r\\n；没有就选（无）"), 2, 2);

            grid.Controls.Add(_chkStrict, 1, 3);
            grid.SetColumnSpan(_chkStrict, 2);

            return grid;
        }

        private Control BuildButtons()
        {
            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = new Padding(0, 6, 0, 0)
            };

            var btnOk = new Button { Text = "确定", Size = new Size(92, 32), DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "取消", Size = new Size(92, 32), DialogResult = DialogResult.Cancel };
            var btnDefault = new Button { Text = "恢复默认", Size = new Size(100, 32) };
            btnDefault.Click += delegate { UseDefaults(); };

            bar.Controls.Add(btnOk);
            bar.Controls.Add(btnCancel);
            bar.Controls.Add(btnDefault);

            AcceptButton = btnOk;
            CancelButton = btnCancel;
            return bar;
        }

        private static Label RowLabel(string text)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                TextAlign = ContentAlignment.MiddleRight,
                Margin = new Padding(0, 0, 8, 0)
            };
        }

        private static Label Hint(string text)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(125, 125, 120),
                Margin = new Padding(2, 0, 0, 0)
            };
        }

        // ─────────────────────────── 试解析 ───────────────────────────

        private void UpdatePreview()
        {
            if (_lblResult == null) return;
            _lblResult.ForeColor = Color.FromArgb(45, 45, 45);

            string text = _txtSample.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                _lblResult.Text = "（粘一段报文进来就能试）";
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

            _lblResult.Text = body + "      共 " + vals.Count + " 个数字";
            if (vals.Count < 7) _lblResult.ForeColor = Color.FromArgb(150, 95, 10);
        }

        private void Fail(string msg)
        {
            _lblResult.ForeColor = Color.FromArgb(180, 40, 40);
            _lblResult.Text = msg;
        }

        private static string ToText(string s)
        {
            if (s == null) return "";
            return s.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t");
        }
    }
}
