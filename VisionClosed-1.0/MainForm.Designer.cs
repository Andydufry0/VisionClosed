namespace VisionClosed
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private OffsetChart offsetChart;

        private System.Windows.Forms.TableLayoutPanel tlpRight;
        private System.Windows.Forms.TableLayoutPanel tlpTopInfo;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.Label lblY;
        private System.Windows.Forms.Label lblAvg;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblOkCount;
        private System.Windows.Forms.Label lblNgCount;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Button btnResetStats;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            offsetChart = new OffsetChart();
            tlpRight = new System.Windows.Forms.TableLayoutPanel();
            tlpTopInfo = new System.Windows.Forms.TableLayoutPanel();
            lblX = new System.Windows.Forms.Label();
            lblY = new System.Windows.Forms.Label();
            lblAvg = new System.Windows.Forms.Label();
            lblResult = new System.Windows.Forms.Label();
            lblOkCount = new System.Windows.Forms.Label();
            lblNgCount = new System.Windows.Forms.Label();
            lblTotalCount = new System.Windows.Forms.Label();
            btnResetStats = new System.Windows.Forms.Button();
            tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            tlpPreviews = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
            button3 = new System.Windows.Forms.Button();
            button2 = new System.Windows.Forms.Button();
            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            button1 = new System.Windows.Forms.Button();
            groupBox1 = new System.Windows.Forms.GroupBox();
            tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            textBox3 = new System.Windows.Forms.ComboBox();
            label4 = new System.Windows.Forms.Label();
            textBox2 = new System.Windows.Forms.ComboBox();
            label3 = new System.Windows.Forms.Label();
            textBox1 = new System.Windows.Forms.TextBox();
            tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            textBox6 = new System.Windows.Forms.TextBox();
            label7 = new System.Windows.Forms.Label();
            textBox5 = new System.Windows.Forms.TextBox();
            label6 = new System.Windows.Forms.Label();
            textBox4 = new System.Windows.Forms.TextBox();
            label5 = new System.Windows.Forms.Label();
            tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            label8 = new System.Windows.Forms.Label();
            comboBox1 = new System.Windows.Forms.ComboBox();
            groupBox2 = new System.Windows.Forms.GroupBox();
            tlpFilterParams = new System.Windows.Forms.TableLayoutPanel();
            lblMethodDesc = new System.Windows.Forms.Label();
            lblSmoothAlpha = new System.Windows.Forms.Label();
            txtSmoothAlpha = new System.Windows.Forms.TextBox();
            lblLimitRadius = new System.Windows.Forms.Label();
            txtLimitRadius = new System.Windows.Forms.TextBox();
            tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            checkBox1 = new System.Windows.Forms.CheckBox();
            toggleSwitch1 = new ToggleSwitch();
            txtLog = new UserControl_Log();
            tlpRight.SuspendLayout();
            tlpTopInfo.SuspendLayout();
            tlpBottom.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel9.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            groupBox1.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            tableLayoutPanel7.SuspendLayout();
            groupBox2.SuspendLayout();
            tlpFilterParams.SuspendLayout();
            tableLayoutPanel8.SuspendLayout();
            SuspendLayout();
            // 
            // offsetChart
            // 
            offsetChart.BackColor = System.Drawing.Color.White;
            offsetChart.Caption = "";
            offsetChart.Compact = false;
            offsetChart.DataSource = null;
            offsetChart.DisplayRange = 100D;
            offsetChart.Dock = System.Windows.Forms.DockStyle.Fill;
            offsetChart.HintText = "";
            offsetChart.Location = new System.Drawing.Point(0, 0);
            offsetChart.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            offsetChart.Mode = ChartMode.Scatter;
            offsetChart.Name = "offsetChart";
            offsetChart.Picked = false;
            offsetChart.Size = new System.Drawing.Size(900, 1033);
            offsetChart.TabIndex = 2;
            offsetChart.Tolerance = 10D;
            // 
            // tlpRight
            // 
            tlpRight.ColumnCount = 1;
            tlpRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpRight.Controls.Add(tlpTopInfo, 0, 0);
            tlpRight.Controls.Add(tlpBottom, 0, 1);
            tlpRight.Dock = System.Windows.Forms.DockStyle.Right;
            tlpRight.Location = new System.Drawing.Point(900, 0);
            tlpRight.Margin = new System.Windows.Forms.Padding(0);
            tlpRight.Name = "tlpRight";
            tlpRight.RowCount = 2;
            tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpRight.Size = new System.Drawing.Size(570, 1033);
            tlpRight.TabIndex = 0;
            // 
            // tlpTopInfo
            // 
            tlpTopInfo.ColumnCount = 4;
            tlpTopInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            tlpTopInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            tlpTopInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpTopInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            tlpTopInfo.Controls.Add(lblX, 0, 0);
            tlpTopInfo.Controls.Add(lblY, 1, 0);
            tlpTopInfo.Controls.Add(lblAvg, 2, 0);
            tlpTopInfo.Controls.Add(lblResult, 3, 0);
            tlpTopInfo.Controls.Add(lblOkCount, 0, 1);
            tlpTopInfo.Controls.Add(lblNgCount, 1, 1);
            tlpTopInfo.Controls.Add(lblTotalCount, 2, 1);
            tlpTopInfo.Controls.Add(btnResetStats, 3, 1);
            tlpTopInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpTopInfo.Location = new System.Drawing.Point(0, 0);
            tlpTopInfo.Margin = new System.Windows.Forms.Padding(0);
            tlpTopInfo.Name = "tlpTopInfo";
            tlpTopInfo.RowCount = 2;
            tlpTopInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpTopInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpTopInfo.Size = new System.Drawing.Size(570, 100);
            tlpTopInfo.TabIndex = 0;
            // 
            // lblX
            // 
            lblX.AutoSize = true;
            lblX.Dock = System.Windows.Forms.DockStyle.Fill;
            lblX.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            lblX.ForeColor = System.Drawing.Color.FromArgb(24, 95, 165);
            lblX.Location = new System.Drawing.Point(4, 0);
            lblX.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblX.Name = "lblX";
            lblX.Size = new System.Drawing.Size(76, 50);
            lblX.TabIndex = 0;
            lblX.Text = "X: 0.000";
            lblX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblY
            // 
            lblY.AutoSize = true;
            lblY.Dock = System.Windows.Forms.DockStyle.Fill;
            lblY.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            lblY.ForeColor = System.Drawing.Color.FromArgb(186, 117, 23);
            lblY.Location = new System.Drawing.Point(88, 0);
            lblY.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblY.Name = "lblY";
            lblY.Size = new System.Drawing.Size(75, 50);
            lblY.TabIndex = 1;
            lblY.Text = "Y: 0.000";
            lblY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAvg
            // 
            lblAvg.AutoSize = true;
            lblAvg.Dock = System.Windows.Forms.DockStyle.Fill;
            lblAvg.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            lblAvg.ForeColor = System.Drawing.Color.FromArgb(15, 110, 86);
            lblAvg.Location = new System.Drawing.Point(171, 0);
            lblAvg.Margin = new System.Windows.Forms.Padding(4, 0, 9, 0);
            lblAvg.Name = "lblAvg";
            lblAvg.Size = new System.Drawing.Size(276, 50);
            lblAvg.TabIndex = 3;
            lblAvg.Text = "补偿: 采集中 0/5";
            lblAvg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblResult
            // 
            lblResult.BackColor = System.Drawing.Color.Gainsboro;
            lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lblResult.Dock = System.Windows.Forms.DockStyle.Fill;
            lblResult.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            lblResult.Location = new System.Drawing.Point(460, 0);
            lblResult.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblResult.Name = "lblResult";
            lblResult.Size = new System.Drawing.Size(106, 50);
            lblResult.TabIndex = 4;
            lblResult.Text = "等待";
            lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOkCount
            // 
            lblOkCount.AutoSize = true;
            lblOkCount.Dock = System.Windows.Forms.DockStyle.Fill;
            lblOkCount.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            lblOkCount.ForeColor = System.Drawing.Color.FromArgb(34, 153, 95);
            lblOkCount.Location = new System.Drawing.Point(4, 50);
            lblOkCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblOkCount.Name = "lblOkCount";
            lblOkCount.Size = new System.Drawing.Size(76, 50);
            lblOkCount.TabIndex = 5;
            lblOkCount.Text = "OK: 0";
            lblOkCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNgCount
            // 
            lblNgCount.AutoSize = true;
            lblNgCount.Dock = System.Windows.Forms.DockStyle.Fill;
            lblNgCount.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            lblNgCount.ForeColor = System.Drawing.Color.FromArgb(226, 75, 74);
            lblNgCount.Location = new System.Drawing.Point(88, 50);
            lblNgCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblNgCount.Name = "lblNgCount";
            lblNgCount.Size = new System.Drawing.Size(75, 50);
            lblNgCount.TabIndex = 6;
            lblNgCount.Text = "NG: 0";
            lblNgCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalCount
            // 
            lblTotalCount.AutoSize = true;
            lblTotalCount.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTotalCount.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            lblTotalCount.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            lblTotalCount.Location = new System.Drawing.Point(171, 50);
            lblTotalCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new System.Drawing.Size(281, 50);
            lblTotalCount.TabIndex = 7;
            lblTotalCount.Text = "总数: 0";
            lblTotalCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnResetStats
            // 
            btnResetStats.Dock = System.Windows.Forms.DockStyle.Fill;
            btnResetStats.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            btnResetStats.Location = new System.Drawing.Point(460, 55);
            btnResetStats.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            btnResetStats.Name = "btnResetStats";
            btnResetStats.Size = new System.Drawing.Size(106, 40);
            btnResetStats.TabIndex = 8;
            btnResetStats.Text = "置零";
            btnResetStats.UseVisualStyleBackColor = true;
            btnResetStats.Click += btnResetStats_Click;
            // 
            // tlpBottom
            // 
            tlpBottom.ColumnCount = 2;
            tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            tlpBottom.Controls.Add(tlpPreviews, 0, 0);
            tlpBottom.Controls.Add(tableLayoutPanel1, 1, 0);
            tlpBottom.Controls.Add(txtLog, 1, 1);
            tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpBottom.Location = new System.Drawing.Point(0, 100);
            tlpBottom.Margin = new System.Windows.Forms.Padding(0);
            tlpBottom.Name = "tlpBottom";
            tlpBottom.RowCount = 2;
            tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 244F));
            tlpBottom.Size = new System.Drawing.Size(570, 933);
            tlpBottom.TabIndex = 1;
            // 
            // tlpPreviews
            // 
            tlpPreviews.ColumnCount = 1;
            tlpPreviews.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpPreviews.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpPreviews.Location = new System.Drawing.Point(0, 0);
            tlpPreviews.Margin = new System.Windows.Forms.Padding(0);
            tlpPreviews.Name = "tlpPreviews";
            tlpPreviews.RowCount = 6;
            tlpBottom.SetRowSpan(tlpPreviews, 2);
            tlpPreviews.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
            tlpPreviews.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
            tlpPreviews.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
            tlpPreviews.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
            tlpPreviews.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
            tlpPreviews.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
            tlpPreviews.Size = new System.Drawing.Size(216, 933);
            tlpPreviews.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel9, 0, 5);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(groupBox1, 0, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel5, 0, 2);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel6, 0, 3);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel8, 0, 4);
            tableLayoutPanel1.Controls.Add(toggleSwitch1, 0, 6);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(219, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 7;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 144F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 51F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            tableLayoutPanel1.Size = new System.Drawing.Size(348, 663);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // tableLayoutPanel9
            // 
            tableLayoutPanel9.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel9.ColumnCount = 2;
            tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 168F));
            tableLayoutPanel9.Controls.Add(button3, 1, 0);
            tableLayoutPanel9.Controls.Add(button2, 0, 0);
            tableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel9.Location = new System.Drawing.Point(4, 532);
            tableLayoutPanel9.Name = "tableLayoutPanel9";
            tableLayoutPanel9.RowCount = 1;
            tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel9.Size = new System.Drawing.Size(340, 66);
            tableLayoutPanel9.TabIndex = 5;
            // 
            // button3
            // 
            button3.Dock = System.Windows.Forms.DockStyle.Fill;
            button3.Location = new System.Drawing.Point(174, 4);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(162, 58);
            button3.TabIndex = 3;
            button3.Text = "保存参数";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Dock = System.Windows.Forms.DockStyle.Fill;
            button2.Location = new System.Drawing.Point(4, 4);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(163, 58);
            button2.TabIndex = 2;
            button2.Text = "清除";
            button2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 167F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 1, 0);
            tableLayoutPanel2.Controls.Add(button1, 0, 0);
            tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel2.Location = new System.Drawing.Point(4, 4);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new System.Drawing.Size(340, 94);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(label2, 0, 1);
            tableLayoutPanel3.Controls.Add(label1, 0, 0);
            tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel3.Location = new System.Drawing.Point(175, 4);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new System.Drawing.Size(161, 86);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = System.Windows.Forms.DockStyle.Fill;
            label2.Location = new System.Drawing.Point(4, 43);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(153, 42);
            label2.TabIndex = 1;
            label2.Text = "机器人连接";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = System.Windows.Forms.DockStyle.Fill;
            label1.Location = new System.Drawing.Point(4, 1);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(153, 41);
            label1.TabIndex = 0;
            label1.Text = "视觉连接";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.Dock = System.Windows.Forms.DockStyle.Fill;
            button1.Location = new System.Drawing.Point(4, 4);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(164, 86);
            button1.TabIndex = 1;
            button1.Text = "通讯设置";
            button1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tableLayoutPanel4);
            groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox1.Location = new System.Drawing.Point(4, 105);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(340, 74);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "数据接收";
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.OutsetPartial;
            tableLayoutPanel4.ColumnCount = 5;
            tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            tableLayoutPanel4.Controls.Add(textBox3, 4, 0);
            tableLayoutPanel4.Controls.Add(label4, 3, 0);
            tableLayoutPanel4.Controls.Add(textBox2, 2, 0);
            tableLayoutPanel4.Controls.Add(label3, 1, 0);
            tableLayoutPanel4.Controls.Add(textBox1, 0, 0);
            tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel4.Location = new System.Drawing.Point(3, 23);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel4.Size = new System.Drawing.Size(334, 48);
            tableLayoutPanel4.TabIndex = 0;
            // 
            // textBox3
            // 
            textBox3.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox3.FormattingEnabled = true;
            textBox3.Items.AddRange(new object[] { "\\r\\n", "\\n", "\\r", ";", ".", "。" });
            textBox3.Location = new System.Drawing.Point(270, 10);
            textBox3.Name = "textBox3";
            textBox3.Size = new System.Drawing.Size(58, 28);
            textBox3.TabIndex = 4;
            textBox3.Text = "\\r\\n";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = System.Windows.Forms.DockStyle.Fill;
            label4.Location = new System.Drawing.Point(204, 3);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(57, 42);
            label4.TabIndex = 3;
            label4.Text = "Y";
            label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox2
            // 
            textBox2.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox2.FormattingEnabled = true;
            textBox2.Items.AddRange(new object[] { ",", ";", " ", "\\t", "（无）" });
            textBox2.Location = new System.Drawing.Point(138, 10);
            textBox2.Name = "textBox2";
            textBox2.Size = new System.Drawing.Size(57, 28);
            textBox2.TabIndex = 2;
            textBox2.Text = ",";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = System.Windows.Forms.DockStyle.Fill;
            label3.Location = new System.Drawing.Point(72, 3);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(57, 42);
            label3.TabIndex = 1;
            label3.Text = "X";
            label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            textBox1.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox1.Location = new System.Drawing.Point(6, 10);
            textBox1.Name = "textBox1";
            textBox1.Size = new System.Drawing.Size(57, 27);
            textBox1.TabIndex = 0;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel5.ColumnCount = 2;
            tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel5.Controls.Add(textBox6, 1, 2);
            tableLayoutPanel5.Controls.Add(label7, 0, 2);
            tableLayoutPanel5.Controls.Add(textBox5, 1, 1);
            tableLayoutPanel5.Controls.Add(label6, 0, 1);
            tableLayoutPanel5.Controls.Add(textBox4, 1, 0);
            tableLayoutPanel5.Controls.Add(label5, 0, 0);
            tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel5.Location = new System.Drawing.Point(4, 186);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 3;
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            tableLayoutPanel5.Size = new System.Drawing.Size(340, 138);
            tableLayoutPanel5.TabIndex = 2;
            // 
            // textBox6
            // 
            textBox6.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox6.Location = new System.Drawing.Point(173, 100);
            textBox6.Name = "textBox6";
            textBox6.Size = new System.Drawing.Size(163, 27);
            textBox6.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = System.Windows.Forms.DockStyle.Fill;
            label7.Location = new System.Drawing.Point(4, 91);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(162, 46);
            label7.TabIndex = 8;
            label7.Text = "采样数量";
            label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox5
            // 
            textBox5.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox5.Location = new System.Drawing.Point(173, 54);
            textBox5.Name = "textBox5";
            textBox5.Size = new System.Drawing.Size(163, 27);
            textBox5.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = System.Windows.Forms.DockStyle.Fill;
            label6.Location = new System.Drawing.Point(4, 46);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(162, 44);
            label6.TabIndex = 6;
            label6.Text = "显示范围（±）";
            label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox4
            // 
            textBox4.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox4.Location = new System.Drawing.Point(173, 9);
            textBox4.Name = "textBox4";
            textBox4.Size = new System.Drawing.Size(163, 27);
            textBox4.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = System.Windows.Forms.DockStyle.Fill;
            label5.Location = new System.Drawing.Point(4, 1);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(162, 44);
            label5.TabIndex = 2;
            label5.Text = "判定半径";
            label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel6.ColumnCount = 1;
            tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel6.Controls.Add(tableLayoutPanel7, 0, 0);
            tableLayoutPanel6.Controls.Add(groupBox2, 0, 1);
            tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel6.Location = new System.Drawing.Point(4, 331);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 2;
            tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel6.Size = new System.Drawing.Size(340, 176);
            tableLayoutPanel6.TabIndex = 3;
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel7.ColumnCount = 2;
            tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 191F));
            tableLayoutPanel7.Controls.Add(label8, 0, 0);
            tableLayoutPanel7.Controls.Add(comboBox1, 1, 0);
            tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel7.Location = new System.Drawing.Point(4, 4);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 1;
            tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel7.Size = new System.Drawing.Size(332, 36);
            tableLayoutPanel7.TabIndex = 0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = System.Windows.Forms.DockStyle.Fill;
            label8.Location = new System.Drawing.Point(4, 1);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(132, 34);
            label8.TabIndex = 9;
            label8.Text = "补偿方法";
            label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBox1
            // 
            comboBox1.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new System.Drawing.Point(143, 4);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new System.Drawing.Size(185, 28);
            comboBox1.TabIndex = 10;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tlpFilterParams);
            groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox2.Location = new System.Drawing.Point(4, 47);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new System.Drawing.Size(332, 130);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "参数设置";
            // 
            // tlpFilterParams
            // 
            tlpFilterParams.ColumnCount = 2;
            tlpFilterParams.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpFilterParams.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpFilterParams.Controls.Add(lblMethodDesc, 0, 0);
            tlpFilterParams.Controls.Add(lblSmoothAlpha, 0, 1);
            tlpFilterParams.Controls.Add(txtSmoothAlpha, 1, 1);
            tlpFilterParams.Controls.Add(lblLimitRadius, 0, 1);
            tlpFilterParams.Controls.Add(txtLimitRadius, 1, 1);
            tlpFilterParams.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpFilterParams.Location = new System.Drawing.Point(3, 23);
            tlpFilterParams.Name = "tlpFilterParams";
            tlpFilterParams.RowCount = 2;
            //只留两行：说明文字 + 参数行。多写一行 RowStyle 会把参数行挤成 1px
            tlpFilterParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            tlpFilterParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpFilterParams.Size = new System.Drawing.Size(326, 104);
            tlpFilterParams.TabIndex = 0;
            // 
            // lblMethodDesc
            // 
            tlpFilterParams.SetColumnSpan(lblMethodDesc, 2);
            lblMethodDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            lblMethodDesc.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            lblMethodDesc.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            lblMethodDesc.Location = new System.Drawing.Point(3, 0);
            lblMethodDesc.Name = "lblMethodDesc";
            lblMethodDesc.Size = new System.Drawing.Size(320, 52);
            lblMethodDesc.TabIndex = 4;
            lblMethodDesc.Text = "一阶滞后滤波：对当前值与历史值加权平均，平滑系数越大越跟手";
            lblMethodDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSmoothAlpha
            // 
            lblSmoothAlpha.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSmoothAlpha.Location = new System.Drawing.Point(3, 52);
            lblSmoothAlpha.Name = "lblSmoothAlpha";
            lblSmoothAlpha.Size = new System.Drawing.Size(157, 52);
            lblSmoothAlpha.TabIndex = 0;
            lblSmoothAlpha.Text = "平滑系数 (0.1-1.0)";
            lblSmoothAlpha.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSmoothAlpha
            // 
            txtSmoothAlpha.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtSmoothAlpha.Location = new System.Drawing.Point(166, 64);
            txtSmoothAlpha.Name = "txtSmoothAlpha";
            txtSmoothAlpha.Size = new System.Drawing.Size(157, 27);
            txtSmoothAlpha.TabIndex = 1;
            txtSmoothAlpha.Text = "0.3";
            // 
            // lblLimitRadius
            // 
            lblLimitRadius.Dock = System.Windows.Forms.DockStyle.Fill;
            lblLimitRadius.Location = new System.Drawing.Point(3, 52);
            lblLimitRadius.Name = "lblLimitRadius";
            lblLimitRadius.Size = new System.Drawing.Size(157, 52);
            lblLimitRadius.TabIndex = 2;
            lblLimitRadius.Text = "限幅半径";
            lblLimitRadius.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtLimitRadius
            // 
            txtLimitRadius.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtLimitRadius.Location = new System.Drawing.Point(166, 64);
            txtLimitRadius.Name = "txtLimitRadius";
            txtLimitRadius.Size = new System.Drawing.Size(157, 27);
            txtLimitRadius.TabIndex = 3;
            txtLimitRadius.Text = "50";
            // 
            // tableLayoutPanel8
            // 
            tableLayoutPanel8.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel8.ColumnCount = 1;
            tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel8.Controls.Add(checkBox1, 0, 0);
            tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel8.Location = new System.Drawing.Point(4, 480);
            tableLayoutPanel8.Name = "tableLayoutPanel8";
            tableLayoutPanel8.RowCount = 1;
            tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel8.Size = new System.Drawing.Size(340, 45);
            tableLayoutPanel8.TabIndex = 4;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            checkBox1.Location = new System.Drawing.Point(4, 4);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new System.Drawing.Size(332, 37);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "发送补偿值";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // toggleSwitch1
            // 
            toggleSwitch1.Checked = false;
            toggleSwitch1.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            toggleSwitch1.Location = new System.Drawing.Point(4, 605);
            toggleSwitch1.Name = "toggleSwitch1";
            toggleSwitch1.Size = new System.Drawing.Size(90, 32);
            toggleSwitch1.TabIndex = 6;
            toggleSwitch1.Text = "演示模式";
            // 
            // txtLog
            // 
            txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            txtLog.Location = new System.Drawing.Point(219, 673);
            txtLog.LogPath = "./Data/Log.log";
            txtLog.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            txtLog.Name = "txtLog";
            txtLog.Size = new System.Drawing.Size(348, 256);
            txtLog.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1470, 1033);
            Controls.Add(offsetChart);
            Controls.Add(tlpRight);
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            MinimumSize = new System.Drawing.Size(1341, 1035);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "偏移显示";
            tlpRight.ResumeLayout(false);
            tlpTopInfo.ResumeLayout(false);
            tlpTopInfo.PerformLayout();
            tlpBottom.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel9.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            groupBox1.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel7.ResumeLayout(false);
            tableLayoutPanel7.PerformLayout();
            groupBox2.ResumeLayout(false);
            tlpFilterParams.ResumeLayout(false);
            tlpFilterParams.PerformLayout();
            tableLayoutPanel8.ResumeLayout(false);
            tableLayoutPanel8.PerformLayout();
            ResumeLayout(false);
        }
        private System.Windows.Forms.TableLayoutPanel tlpPreviews;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox textBox2;
        private System.Windows.Forms.ComboBox textBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel8;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel9;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private ToggleSwitch toggleSwitch1;
        private System.Windows.Forms.TableLayoutPanel tlpFilterParams;
        private System.Windows.Forms.Label lblSmoothAlpha;
        private System.Windows.Forms.TextBox txtSmoothAlpha;
        private System.Windows.Forms.Label lblLimitRadius;
        private System.Windows.Forms.TextBox txtLimitRadius;
        private System.Windows.Forms.Label lblMethodDesc;
        private UserControl_Log txtLog;
    }
}
