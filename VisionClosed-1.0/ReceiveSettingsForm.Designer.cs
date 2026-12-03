namespace VisionClosed
{
    /// <summary>
    /// 「接收设置 · 报文解析」弹窗——设计器拆分文件。
    /// 全部静态控件与布局在此搭建（VS 设计器可直接拖调），业务逻辑在 ReceiveSettingsForm.cs。
    /// 结构：Form → tlpRoot（1 列 6 行）→ 说明行 / 参数网格 tlpGrid / 试解析提示 / 报文输入框 / 结果行 / 按钮条。
    /// </summary>
    partial class ReceiveSettingsForm
    {
        /// <summary>设计器变量。</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>清理所有正在使用的资源。</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>设计器支持所需的方法，不要修改此方法的内容。</summary>
        private void InitializeComponent()
        {
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.lblHint = new System.Windows.Forms.Label();
            this.tlpGrid = new System.Windows.Forms.TableLayoutPanel();
            this.capPrefix = new System.Windows.Forms.Label();
            this.txtPrefix = new System.Windows.Forms.TextBox();
            this.hintPrefix = new System.Windows.Forms.Label();
            this.capSep = new System.Windows.Forms.Label();
            this.cboSep = new System.Windows.Forms.ComboBox();
            this.hintSep = new System.Windows.Forms.Label();
            this.capSuffix = new System.Windows.Forms.Label();
            this.cboSuffix = new System.Windows.Forms.ComboBox();
            this.hintSuffix = new System.Windows.Forms.Label();
            this.chkStrict = new System.Windows.Forms.CheckBox();
            this.capDec = new System.Windows.Forms.Label();
            this.txtDecimals = new System.Windows.Forms.TextBox();
            this.hintDec = new System.Windows.Forms.Label();
            this.capEnder = new System.Windows.Forms.Label();
            this.cboEnder = new System.Windows.Forms.ComboBox();
            this.hintEnder = new System.Windows.Forms.Label();
            this.lblTry = new System.Windows.Forms.Label();
            this.txtSample = new System.Windows.Forms.TextBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnDefault = new System.Windows.Forms.Button();
            this.tlpRoot.SuspendLayout();
            this.tlpGrid.SuspendLayout();
            this.flpButtons.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpRoot
            //
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.lblHint, 0, 0);
            this.tlpRoot.Controls.Add(this.tlpGrid, 0, 1);
            this.tlpRoot.Controls.Add(this.lblTry, 0, 2);
            this.tlpRoot.Controls.Add(this.txtSample, 0, 3);
            this.tlpRoot.Controls.Add(this.lblResult, 0, 4);
            this.tlpRoot.Controls.Add(this.flpButtons, 0, 5);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(16, 14, 16, 12);
            this.tlpRoot.RowCount = 6;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 276F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpRoot.Size = new System.Drawing.Size(680, 566);
            this.tlpRoot.TabIndex = 0;
            //
            // lblHint
            //
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(95, 94, 90);
            this.lblHint.Location = new System.Drawing.Point(16, 14);
            this.lblHint.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(648, 50);
            this.lblHint.TabIndex = 0;
            this.lblHint.Text = "视觉软件一帧发 7 个数：X1 , Y1 , A1 , X2 , Y2 , A2 , 标志（1 = OK　2 = NG　3 = 无产品，整帧丢弃）\r\n三项都选「（无）」= 完全不看格式，自动抓数字。";
            //
            // tlpGrid
            //
            this.tlpGrid.ColumnCount = 3;
            this.tlpGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tlpGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tlpGrid.Controls.Add(this.capPrefix, 0, 0);
            this.tlpGrid.Controls.Add(this.txtPrefix, 1, 0);
            this.tlpGrid.Controls.Add(this.hintPrefix, 2, 0);
            this.tlpGrid.Controls.Add(this.capSep, 0, 1);
            this.tlpGrid.Controls.Add(this.cboSep, 1, 1);
            this.tlpGrid.Controls.Add(this.hintSep, 2, 1);
            this.tlpGrid.Controls.Add(this.capSuffix, 0, 2);
            this.tlpGrid.Controls.Add(this.cboSuffix, 1, 2);
            this.tlpGrid.Controls.Add(this.hintSuffix, 2, 2);
            this.tlpGrid.Controls.Add(this.chkStrict, 1, 3);
            this.tlpGrid.Controls.Add(this.capDec, 0, 4);
            this.tlpGrid.Controls.Add(this.txtDecimals, 1, 4);
            this.tlpGrid.Controls.Add(this.hintDec, 2, 4);
            this.tlpGrid.Controls.Add(this.capEnder, 0, 5);
            this.tlpGrid.Controls.Add(this.cboEnder, 1, 5);
            this.tlpGrid.Controls.Add(this.hintEnder, 2, 5);
            this.tlpGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpGrid.Location = new System.Drawing.Point(16, 68);
            this.tlpGrid.Margin = new System.Windows.Forms.Padding(0);
            this.tlpGrid.Name = "tlpGrid";
            this.tlpGrid.RowCount = 6;
            this.tlpGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpGrid.Size = new System.Drawing.Size(648, 276);
            this.tlpGrid.TabIndex = 1;
            this.tlpGrid.SetColumnSpan(this.chkStrict, 2);
            //
            // capPrefix / capSep / capSuffix（参数名列，右对齐）
            //
            this.capPrefix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.capPrefix.Location = new System.Drawing.Point(0, 0);
            this.capPrefix.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.capPrefix.Name = "capPrefix";
            this.capPrefix.Size = new System.Drawing.Size(84, 46);
            this.capPrefix.TabIndex = 0;
            this.capPrefix.Text = "数据前缀";
            this.capPrefix.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            this.capSep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.capSep.Location = new System.Drawing.Point(0, 46);
            this.capSep.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.capSep.Name = "capSep";
            this.capSep.Size = new System.Drawing.Size(84, 46);
            this.capSep.TabIndex = 3;
            this.capSep.Text = "分隔符";
            this.capSep.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            this.capSuffix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.capSuffix.Location = new System.Drawing.Point(0, 92);
            this.capSuffix.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.capSuffix.Name = "capSuffix";
            this.capSuffix.Size = new System.Drawing.Size(84, 46);
            this.capSuffix.TabIndex = 6;
            this.capSuffix.Text = "帧尾标记";
            this.capSuffix.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtPrefix
            //
            this.txtPrefix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPrefix.Location = new System.Drawing.Point(92, 8);
            this.txtPrefix.Margin = new System.Windows.Forms.Padding(0, 8, 10, 8);
            this.txtPrefix.Name = "txtPrefix";
            this.txtPrefix.Size = new System.Drawing.Size(275, 23);
            this.txtPrefix.TabIndex = 1;
            //
            // cboSep
            //
            this.cboSep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboSep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboSep.Items.AddRange(new object[] { ",", ";", "（空格）", "（Tab）", "（无）" });
            this.cboSep.Location = new System.Drawing.Point(92, 52);
            this.cboSep.Margin = new System.Windows.Forms.Padding(0, 6, 10, 6);
            this.cboSep.Name = "cboSep";
            this.cboSep.Size = new System.Drawing.Size(275, 23);
            this.cboSep.TabIndex = 4;
            //
            // cboSuffix
            //
            this.cboSuffix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboSuffix.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboSuffix.Items.AddRange(new object[] { "\\r\\n", "\\n", "\\r", "（无）" });
            this.cboSuffix.Location = new System.Drawing.Point(92, 98);
            this.cboSuffix.Margin = new System.Windows.Forms.Padding(0, 6, 10, 6);
            this.cboSuffix.Name = "cboSuffix";
            this.cboSuffix.Size = new System.Drawing.Size(275, 23);
            this.cboSuffix.TabIndex = 7;
            //
            // hintPrefix / hintSep / hintSuffix（灰色说明列）
            //
            this.hintPrefix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hintPrefix.ForeColor = System.Drawing.Color.FromArgb(125, 125, 120);
            this.hintPrefix.Location = new System.Drawing.Point(377, 0);
            this.hintPrefix.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.hintPrefix.Name = "hintPrefix";
            this.hintPrefix.Size = new System.Drawing.Size(271, 46);
            this.hintPrefix.TabIndex = 2;
            this.hintPrefix.Text = "数值前面固定出现的字样，例如 V1= ；没有就留空";
            this.hintPrefix.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            this.hintSep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hintSep.ForeColor = System.Drawing.Color.FromArgb(125, 125, 120);
            this.hintSep.Location = new System.Drawing.Point(377, 46);
            this.hintSep.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.hintSep.Name = "hintSep";
            this.hintSep.Size = new System.Drawing.Size(271, 46);
            this.hintSep.TabIndex = 5;
            this.hintSep.Text = "每两个数之间的分隔：逗号 / 分号 / 空格 / Tab";
            this.hintSep.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            this.hintSuffix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hintSuffix.ForeColor = System.Drawing.Color.FromArgb(125, 125, 120);
            this.hintSuffix.Location = new System.Drawing.Point(377, 92);
            this.hintSuffix.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.hintSuffix.Name = "hintSuffix";
            this.hintSuffix.Size = new System.Drawing.Size(271, 46);
            this.hintSuffix.TabIndex = 8;
            this.hintSuffix.Text = "一帧结束的标志，串口常用 \\r\\n；没有就选（无）";
            this.hintSuffix.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chkStrict
            //
            this.chkStrict.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkStrict.Location = new System.Drawing.Point(92, 138);
            this.chkStrict.Name = "chkStrict";
            this.chkStrict.Size = new System.Drawing.Size(556, 46);
            this.chkStrict.TabIndex = 9;
            this.chkStrict.Text = "严格模式：格式不符直接判失败，不自动兜底";
            this.chkStrict.UseVisualStyleBackColor = true;
            //
            // capDec / capEnder（下发格式，参数名列右对齐）
            //
            this.capDec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.capDec.Location = new System.Drawing.Point(0, 184);
            this.capDec.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.capDec.Name = "capDec";
            this.capDec.Size = new System.Drawing.Size(84, 46);
            this.capDec.TabIndex = 10;
            this.capDec.Text = "下发小数位";
            this.capDec.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            this.capEnder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.capEnder.Location = new System.Drawing.Point(0, 230);
            this.capEnder.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.capEnder.Name = "capEnder";
            this.capEnder.Size = new System.Drawing.Size(84, 46);
            this.capEnder.TabIndex = 13;
            this.capEnder.Text = "下发结束符";
            this.capEnder.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtDecimals
            //
            this.txtDecimals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDecimals.Location = new System.Drawing.Point(92, 192);
            this.txtDecimals.Margin = new System.Windows.Forms.Padding(0, 8, 10, 8);
            this.txtDecimals.Name = "txtDecimals";
            this.txtDecimals.Size = new System.Drawing.Size(275, 23);
            this.txtDecimals.TabIndex = 11;
            this.txtDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // cboEnder
            //
            this.cboEnder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboEnder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboEnder.Items.AddRange(new object[] { ";", "\\r\\n", "\\n", "（无）" });
            this.cboEnder.Location = new System.Drawing.Point(92, 238);
            this.cboEnder.Margin = new System.Windows.Forms.Padding(0, 6, 10, 6);
            this.cboEnder.Name = "cboEnder";
            this.cboEnder.Size = new System.Drawing.Size(275, 23);
            this.cboEnder.TabIndex = 14;
            //
            // hintDec / hintEnder（灰色说明列）
            //
            this.hintDec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hintDec.ForeColor = System.Drawing.Color.FromArgb(125, 125, 120);
            this.hintDec.Location = new System.Drawing.Point(377, 184);
            this.hintDec.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.hintDec.Name = "hintDec";
            this.hintDec.Size = new System.Drawing.Size(271, 46);
            this.hintDec.TabIndex = 12;
            this.hintDec.Text = "发给机械手臂的补偿值保留几位小数（0~6）";
            this.hintDec.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            this.hintEnder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hintEnder.ForeColor = System.Drawing.Color.FromArgb(125, 125, 120);
            this.hintEnder.Location = new System.Drawing.Point(377, 230);
            this.hintEnder.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.hintEnder.Name = "hintEnder";
            this.hintEnder.Size = new System.Drawing.Size(271, 46);
            this.hintEnder.TabIndex = 15;
            this.hintEnder.Text = "补偿报文结尾的字符，例如 ; ；选（无）就不加";
            this.hintEnder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTry
            //
            this.lblTry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTry.ForeColor = System.Drawing.Color.FromArgb(95, 94, 90);
            this.lblTry.Location = new System.Drawing.Point(16, 252);
            this.lblTry.Name = "lblTry";
            this.lblTry.Size = new System.Drawing.Size(648, 26);
            this.lblTry.TabIndex = 2;
            this.lblTry.Text = "试解析：把一段真实报文粘到下面，立刻看切出来的字段对不对";
            this.lblTry.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtSample
            //
            this.txtSample.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSample.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtSample.Location = new System.Drawing.Point(16, 281);
            this.txtSample.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.txtSample.Multiline = true;
            this.txtSample.Name = "txtSample";
            this.txtSample.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSample.Size = new System.Drawing.Size(648, 128);
            this.txtSample.TabIndex = 3;
            this.txtSample.Text = "1.234,5.678,0,2.345,6.789,0,1;";
            //
            // lblResult
            //
            this.lblResult.BackColor = System.Drawing.Color.FromArgb(246, 248, 250);
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblResult.Location = new System.Drawing.Point(16, 409);
            this.lblResult.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.lblResult.Name = "lblResult";
            this.lblResult.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblResult.Size = new System.Drawing.Size(648, 44);
            this.lblResult.TabIndex = 4;
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flpButtons
            //
            this.flpButtons.Controls.Add(this.btnOk);
            this.flpButtons.Controls.Add(this.btnCancel);
            this.flpButtons.Controls.Add(this.btnDefault);
            this.flpButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpButtons.Location = new System.Drawing.Point(16, 461);
            this.flpButtons.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.flpButtons.Name = "flpButtons";
            this.flpButtons.Size = new System.Drawing.Size(648, 44);
            this.flpButtons.TabIndex = 5;
            this.flpButtons.WrapContents = false;
            //
            // btnOk / btnCancel / btnDefault
            //
            this.btnOk.Location = new System.Drawing.Point(556, 3);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(92, 32);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "确定";
            this.btnOk.UseVisualStyleBackColor = true;
            //
            this.btnCancel.Location = new System.Drawing.Point(464, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(92, 32);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            this.btnDefault.Location = new System.Drawing.Point(364, 3);
            this.btnDefault.Name = "btnDefault";
            this.btnDefault.Size = new System.Drawing.Size(100, 32);
            this.btnDefault.TabIndex = 2;
            this.btnDefault.Text = "恢复默认";
            this.btnDefault.UseVisualStyleBackColor = true;
            //
            // ReceiveSettingsForm
            //
            this.AcceptButton = this.btnOk;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(680, 658);
            this.Controls.Add(this.tlpRoot);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReceiveSettingsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "接收设置 · 报文解析";
            this.tlpRoot.ResumeLayout(false);
            this.tlpGrid.ResumeLayout(false);
            this.tlpGrid.PerformLayout();
            this.flpButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.TableLayoutPanel tlpGrid;
        private System.Windows.Forms.Label capPrefix;
        private System.Windows.Forms.TextBox txtPrefix;
        private System.Windows.Forms.Label hintPrefix;
        private System.Windows.Forms.Label capSep;
        private System.Windows.Forms.ComboBox cboSep;
        private System.Windows.Forms.Label hintSep;
        private System.Windows.Forms.Label capSuffix;
        private System.Windows.Forms.ComboBox cboSuffix;
        private System.Windows.Forms.Label hintSuffix;
        private System.Windows.Forms.CheckBox chkStrict;
        private System.Windows.Forms.Label capDec;
        private System.Windows.Forms.TextBox txtDecimals;
        private System.Windows.Forms.Label hintDec;
        private System.Windows.Forms.Label capEnder;
        private System.Windows.Forms.ComboBox cboEnder;
        private System.Windows.Forms.Label hintEnder;
        private System.Windows.Forms.Label lblTry;
        private System.Windows.Forms.TextBox txtSample;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnDefault;
    }
}
