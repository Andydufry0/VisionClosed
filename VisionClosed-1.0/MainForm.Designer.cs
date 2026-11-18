namespace VisionClosed
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCommon = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCommonTop = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCommonBottom = new System.Windows.Forms.TableLayoutPanel();
            this.groupParse = new System.Windows.Forms.GroupBox();
            this.tlpParse = new System.Windows.Forms.TableLayoutPanel();
            this.tlpTol = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCounts = new System.Windows.Forms.TableLayoutPanel();
            this.tlpDual = new System.Windows.Forms.TableLayoutPanel();

            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label8Method = new System.Windows.Forms.Label();
            this.lblParamName = new System.Windows.Forms.Label();
            this.lblMethodDesc = new System.Windows.Forms.Label();
            this.lblOkCount = new System.Windows.Forms.Label();
            this.lblNgCount = new System.Windows.Forms.Label();
            this.lblTotalCount = new System.Windows.Forms.Label();

            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.ComboBox();
            this.textBox3 = new System.Windows.Forms.ComboBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.txtParamValue = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.chkStrictParse = new System.Windows.Forms.CheckBox();

            this.button3 = new System.Windows.Forms.Button();
            this.btnGuide = new System.Windows.Forms.Button();
            this.btnResetStats = new System.Windows.Forms.Button();
            this.toggleSwitch1 = new VisionClosed.ToggleSwitch();
            this.txtLog = new VisionClosed.UserControl_Log();
            this.toolTipParams = new System.Windows.Forms.ToolTip(this.components);

            this.tlpRoot.SuspendLayout();
            this.tlpCommon.SuspendLayout();
            this.tlpCommonTop.SuspendLayout();
            this.tlpCommonBottom.SuspendLayout();
            this.groupParse.SuspendLayout();
            this.tlpParse.SuspendLayout();
            this.tlpTol.SuspendLayout();
            this.tlpCounts.SuspendLayout();
            this.tlpDual.SuspendLayout();
            this.SuspendLayout();

            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.tlpCommon, 0, 0);
            this.tlpRoot.Controls.Add(this.tlpDual, 0, 1);
            this.tlpRoot.Controls.Add(this.txtLog, 0, 2);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.RowCount = 3;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 158F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 192F));
            this.tlpRoot.Size = new System.Drawing.Size(1781, 1201);
            this.tlpRoot.TabIndex = 0;

            // 
            // tlpCommon —— 公共参数区：两个点位共用这一份
            // 
            this.tlpCommon.ColumnCount = 1;
            this.tlpCommon.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCommon.Controls.Add(this.tlpCommonTop, 0, 0);
            this.tlpCommon.Controls.Add(this.tlpCommonBottom, 0, 1);
            this.tlpCommon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCommon.Margin = new System.Windows.Forms.Padding(4, 3, 4, 0);
            this.tlpCommon.Name = "tlpCommon";
            this.tlpCommon.RowCount = 2;
            this.tlpCommon.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tlpCommon.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlpCommon.Size = new System.Drawing.Size(1773, 155);
            this.tlpCommon.TabIndex = 0;

            // 
            // tlpCommonTop
            // 
            this.tlpCommonTop.ColumnCount = 7;
            this.tlpCommonTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tlpCommonTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.tlpCommonTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.tlpCommonTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCommonTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 348F));
            this.tlpCommonTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlpCommonTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlpCommonTop.Controls.Add(this.button1, 0, 0);
            this.tlpCommonTop.Controls.Add(this.label1, 1, 0);
            this.tlpCommonTop.Controls.Add(this.label2, 2, 0);
            this.tlpCommonTop.Controls.Add(this.groupParse, 3, 0);
            this.tlpCommonTop.Controls.Add(this.tlpTol, 4, 0);
            this.tlpCommonTop.Controls.Add(this.button3, 5, 0);
            this.tlpCommonTop.Controls.Add(this.btnGuide, 6, 0);
            this.tlpCommonTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCommonTop.Margin = new System.Windows.Forms.Padding(0);
            this.tlpCommonTop.Name = "tlpCommonTop";
            this.tlpCommonTop.RowCount = 1;
            this.tlpCommonTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCommonTop.Size = new System.Drawing.Size(1773, 78);
            this.tlpCommonTop.TabIndex = 0;

            // button1 —— 通讯设置
            this.button1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button1.Margin = new System.Windows.Forms.Padding(2, 20, 4, 20);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(106, 38);
            this.button1.TabIndex = 0;
            this.button1.Text = "通讯设置";
            this.button1.UseVisualStyleBackColor = true;

            // label1 —— TCP 状态
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Margin = new System.Windows.Forms.Padding(2, 24, 2, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 30);
            this.label1.TabIndex = 1;
            this.label1.Text = "TCP";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // label2 —— Modbus 状态
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Margin = new System.Windows.Forms.Padding(2, 24, 2, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 30);
            this.label2.TabIndex = 2;
            this.label2.Text = "Modbus";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // groupParse —— 报文解析
            // 
            this.groupParse.Controls.Add(this.tlpParse);
            this.groupParse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupParse.Margin = new System.Windows.Forms.Padding(4, 8, 4, 6);
            this.groupParse.Name = "groupParse";
            this.groupParse.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.groupParse.Size = new System.Drawing.Size(900, 64);
            this.groupParse.TabIndex = 3;
            this.groupParse.TabStop = false;
            this.groupParse.Text = "报文解析（X1,Y1,A1,X2,Y2,A2,标志）";

            this.tlpParse.ColumnCount = 7;
            this.tlpParse.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpParse.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tlpParse.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tlpParse.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpParse.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpParse.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpParse.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.tlpParse.Controls.Add(this.label3, 0, 0);
            this.tlpParse.Controls.Add(this.textBox1, 1, 0);
            this.tlpParse.Controls.Add(this.label4, 2, 0);
            this.tlpParse.Controls.Add(this.textBox2, 3, 0);
            this.tlpParse.Controls.Add(this.label5, 4, 0);
            this.tlpParse.Controls.Add(this.textBox3, 5, 0);
            this.tlpParse.Controls.Add(this.chkStrictParse, 6, 0);
            this.tlpParse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpParse.Margin = new System.Windows.Forms.Padding(0);
            this.tlpParse.Name = "tlpParse";
            this.tlpParse.RowCount = 1;
            this.tlpParse.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpParse.Size = new System.Drawing.Size(888, 56);
            this.tlpParse.TabIndex = 0;

            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 56);
            this.label3.TabIndex = 0;
            this.label3.Text = "前缀";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox1.Margin = new System.Windows.Forms.Padding(2, 16, 4, 16);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(228, 25);
            this.textBox1.TabIndex = 1;

            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 56);
            this.label4.TabIndex = 2;
            this.label4.Text = "分隔符";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.textBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox2.Margin = new System.Windows.Forms.Padding(2, 16, 4, 16);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(222, 25);
            this.textBox2.TabIndex = 3;

            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 56);
            this.label5.TabIndex = 4;
            this.label5.Text = "后缀";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.textBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox3.Margin = new System.Windows.Forms.Padding(2, 16, 4, 16);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(222, 25);
            this.textBox3.TabIndex = 5;

            this.chkStrictParse.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkStrictParse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkStrictParse.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.chkStrictParse.Name = "chkStrictParse";
            this.chkStrictParse.Size = new System.Drawing.Size(102, 56);
            this.chkStrictParse.TabIndex = 6;
            this.chkStrictParse.Text = "严格模式";
            this.chkStrictParse.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkStrictParse.UseVisualStyleBackColor = true;

            // 
            // tlpTol —— 判定半径 / 显示范围 / 采样数量
            // 
            this.tlpTol.ColumnCount = 6;
            this.tlpTol.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlpTol.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpTol.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlpTol.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpTol.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlpTol.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tlpTol.Controls.Add(this.label6, 0, 0);
            this.tlpTol.Controls.Add(this.textBox4, 1, 0);
            this.tlpTol.Controls.Add(this.label7, 2, 0);
            this.tlpTol.Controls.Add(this.textBox5, 3, 0);
            this.tlpTol.Controls.Add(this.label8, 4, 0);
            this.tlpTol.Controls.Add(this.textBox6, 5, 0);
            this.tlpTol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTol.Margin = new System.Windows.Forms.Padding(4, 20, 4, 20);
            this.tlpTol.Name = "tlpTol";
            this.tlpTol.RowCount = 1;
            this.tlpTol.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTol.Size = new System.Drawing.Size(340, 38);
            this.tlpTol.TabIndex = 4;

            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Margin = new System.Windows.Forms.Padding(0);
            this.label6.Name = "label6";
            this.label6.Text = "判定半径";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.textBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox4.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.textBox4.Name = "textBox4";
            this.textBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox4.TabIndex = 1;

            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Margin = new System.Windows.Forms.Padding(0);
            this.label7.Name = "label7";
            this.label7.Text = "显示范围";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.textBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox5.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.textBox5.Name = "textBox5";
            this.textBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox5.TabIndex = 3;

            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Margin = new System.Windows.Forms.Padding(0);
            this.label8.Name = "label8";
            this.label8.Text = "采样数量";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.textBox6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox6.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.textBox6.Name = "textBox6";
            this.textBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox6.TabIndex = 5;

            // 保存 / 说明
            this.button3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button3.Margin = new System.Windows.Forms.Padding(4, 20, 4, 20);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(82, 38);
            this.button3.TabIndex = 5;
            this.button3.Text = "保存";
            this.button3.UseVisualStyleBackColor = true;

            this.btnGuide.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGuide.Margin = new System.Windows.Forms.Padding(4, 20, 2, 20);
            this.btnGuide.Name = "btnGuide";
            this.btnGuide.Size = new System.Drawing.Size(84, 38);
            this.btnGuide.TabIndex = 6;
            this.btnGuide.Text = "说明";
            this.btnGuide.UseVisualStyleBackColor = true;

            // 
            // tlpCommonBottom
            // 
            this.tlpCommonBottom.ColumnCount = 8;
            this.tlpCommonBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tlpCommonBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 206F));
            this.tlpCommonBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCommonBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 136F));
            this.tlpCommonBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpCommonBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 148F));
            this.tlpCommonBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 316F));
            this.tlpCommonBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tlpCommonBottom.Controls.Add(this.label8Method, 0, 0);
            this.tlpCommonBottom.Controls.Add(this.comboBox1, 1, 0);
            this.tlpCommonBottom.Controls.Add(this.lblMethodDesc, 2, 0);
            this.tlpCommonBottom.Controls.Add(this.lblParamName, 3, 0);
            this.tlpCommonBottom.Controls.Add(this.txtParamValue, 4, 0);
            this.tlpCommonBottom.Controls.Add(this.toggleSwitch1, 5, 0);
            this.tlpCommonBottom.Controls.Add(this.tlpCounts, 6, 0);
            this.tlpCommonBottom.Controls.Add(this.btnResetStats, 7, 0);
            this.tlpCommonBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCommonBottom.Margin = new System.Windows.Forms.Padding(0);
            this.tlpCommonBottom.Name = "tlpCommonBottom";
            this.tlpCommonBottom.RowCount = 1;
            this.tlpCommonBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCommonBottom.Size = new System.Drawing.Size(1773, 72);
            this.tlpCommonBottom.TabIndex = 1;

            this.label8Method.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8Method.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.label8Method.Name = "label8Method";
            this.label8Method.Text = "补偿方法";
            this.label8Method.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.comboBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Margin = new System.Windows.Forms.Padding(6, 22, 6, 22);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.TabIndex = 0;

            this.lblMethodDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMethodDesc.ForeColor = System.Drawing.Color.FromArgb(95, 94, 90);
            this.lblMethodDesc.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblMethodDesc.Name = "lblMethodDesc";
            this.lblMethodDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblParamName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblParamName.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.lblParamName.Name = "lblParamName";
            this.lblParamName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.txtParamValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtParamValue.Margin = new System.Windows.Forms.Padding(4, 22, 4, 22);
            this.txtParamValue.Name = "txtParamValue";
            this.txtParamValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtParamValue.TabIndex = 1;

            this.toggleSwitch1.Checked = true;
            this.toggleSwitch1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toggleSwitch1.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.toggleSwitch1.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this.toggleSwitch1.Name = "toggleSwitch1";
            this.toggleSwitch1.Size = new System.Drawing.Size(128, 48);
            this.toggleSwitch1.TabIndex = 2;
            this.toggleSwitch1.Text = "演示模式";

            // 
            // tlpCounts —— OK / NG / 总数，按整帧计（一帧一个产品）
            // 
            this.tlpCounts.ColumnCount = 3;
            this.tlpCounts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpCounts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpCounts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tlpCounts.Controls.Add(this.lblOkCount, 0, 0);
            this.tlpCounts.Controls.Add(this.lblNgCount, 1, 0);
            this.tlpCounts.Controls.Add(this.lblTotalCount, 2, 0);
            this.tlpCounts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCounts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.tlpCounts.Name = "tlpCounts";
            this.tlpCounts.RowCount = 1;
            this.tlpCounts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCounts.Size = new System.Drawing.Size(308, 72);
            this.tlpCounts.TabIndex = 3;

            this.lblOkCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOkCount.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOkCount.ForeColor = System.Drawing.Color.FromArgb(59, 109, 17);
            this.lblOkCount.Margin = new System.Windows.Forms.Padding(0);
            this.lblOkCount.Name = "lblOkCount";
            this.lblOkCount.Text = "OK: 0";
            this.lblOkCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblNgCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNgCount.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNgCount.ForeColor = System.Drawing.Color.FromArgb(163, 45, 45);
            this.lblNgCount.Margin = new System.Windows.Forms.Padding(0);
            this.lblNgCount.Name = "lblNgCount";
            this.lblNgCount.Text = "NG: 0";
            this.lblNgCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTotalCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalCount.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalCount.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Text = "总数: 0";
            this.lblTotalCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnResetStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnResetStats.Margin = new System.Windows.Forms.Padding(6, 18, 2, 18);
            this.btnResetStats.Name = "btnResetStats";
            this.btnResetStats.Size = new System.Drawing.Size(84, 36);
            this.btnResetStats.TabIndex = 4;
            this.btnResetStats.Text = "清除";
            this.btnResetStats.UseVisualStyleBackColor = true;

            // 
            // tlpDual —— 左右两个点位工作区，PointPanel 在代码里创建后挂进来
            // 
            this.tlpDual.ColumnCount = 2;
            this.tlpDual.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDual.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDual.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tlpDual.Name = "tlpDual";
            this.tlpDual.RowCount = 1;
            this.tlpDual.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDual.Size = new System.Drawing.Size(1773, 843);
            this.tlpDual.TabIndex = 1;

            this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog.Margin = new System.Windows.Forms.Padding(4, 3, 4, 4);
            this.txtLog.Name = "txtLog";
            this.txtLog.Size = new System.Drawing.Size(1773, 185);
            this.txtLog.TabIndex = 2;

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1781, 1201);
            this.Controls.Add(this.tlpRoot);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.MinimumSize = new System.Drawing.Size(1280, 860);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "偏移显示";

            this.tlpRoot.ResumeLayout(false);
            this.tlpDual.ResumeLayout(false);
            this.tlpCounts.ResumeLayout(false);
            this.tlpTol.ResumeLayout(false);
            this.tlpTol.PerformLayout();
            this.tlpParse.ResumeLayout(false);
            this.tlpParse.PerformLayout();
            this.groupParse.ResumeLayout(false);
            this.tlpCommonBottom.ResumeLayout(false);
            this.tlpCommonTop.ResumeLayout(false);
            this.tlpCommon.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.TableLayoutPanel tlpCommon;
        private System.Windows.Forms.TableLayoutPanel tlpCommonTop;
        private System.Windows.Forms.TableLayoutPanel tlpCommonBottom;
        private System.Windows.Forms.TableLayoutPanel tlpDual;
        private System.Windows.Forms.TableLayoutPanel tlpTol;
        private System.Windows.Forms.TableLayoutPanel tlpCounts;
        private System.Windows.Forms.TableLayoutPanel tlpParse;
        private System.Windows.Forms.GroupBox groupParse;

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnGuide;
        private System.Windows.Forms.Button btnResetStats;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label8Method;
        private System.Windows.Forms.Label lblParamName;
        private System.Windows.Forms.Label lblMethodDesc;
        private System.Windows.Forms.Label lblOkCount;
        private System.Windows.Forms.Label lblNgCount;
        private System.Windows.Forms.Label lblTotalCount;

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox textBox2;
        private System.Windows.Forms.ComboBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.TextBox txtParamValue;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.CheckBox chkStrictParse;

        private VisionClosed.ToggleSwitch toggleSwitch1;
        private VisionClosed.UserControl_Log txtLog;
        private System.Windows.Forms.ToolTip toolTipParams;
    }
}
