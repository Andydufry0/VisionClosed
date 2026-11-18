namespace VisionClosed
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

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
            components = new System.ComponentModel.Container();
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
            previewChart0 = new OffsetChart();
            previewChart1 = new OffsetChart();
            previewChart2 = new OffsetChart();
            previewChart3 = new OffsetChart();
            previewChart4 = new OffsetChart();
            previewChart5 = new OffsetChart();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
            button3 = new System.Windows.Forms.Button();
            btnGuide = new System.Windows.Forms.Button();
            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            button1 = new System.Windows.Forms.Button();
            groupBox1 = new System.Windows.Forms.GroupBox();
            tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            chkStrictParse = new System.Windows.Forms.CheckBox();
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
            groupBox2 = new System.Windows.Forms.GroupBox();
            tlpFilterParams = new System.Windows.Forms.TableLayoutPanel();
            label8 = new System.Windows.Forms.Label();
            comboBox1 = new System.Windows.Forms.ComboBox();
            lblMethodDesc = new System.Windows.Forms.Label();
            lblParamName = new System.Windows.Forms.Label();
            txtParamValue = new System.Windows.Forms.TextBox();
            checkBox1 = new System.Windows.Forms.CheckBox();
            lblCompOutTitle = new System.Windows.Forms.Label();
            lblDeadband = new System.Windows.Forms.Label();
            txtDeadband = new System.Windows.Forms.TextBox();
            lblGain = new System.Windows.Forms.Label();
            pnlGainXy = new System.Windows.Forms.TableLayoutPanel();
            lblGainXTag = new System.Windows.Forms.Label();
            txtGain = new System.Windows.Forms.TextBox();
            lblGainYTag = new System.Windows.Forms.Label();
            txtGainY = new System.Windows.Forms.TextBox();
            lblOffsetX = new System.Windows.Forms.Label();
            pnlOffsetXy = new System.Windows.Forms.TableLayoutPanel();
            lblOffsetXTag = new System.Windows.Forms.Label();
            txtOffsetX = new System.Windows.Forms.TextBox();
            lblOffsetYTag = new System.Windows.Forms.Label();
            txtOffsetY = new System.Windows.Forms.TextBox();
            lblMaxStep = new System.Windows.Forms.Label();
            txtMaxStep = new System.Windows.Forms.TextBox();
            lblCompDir = new System.Windows.Forms.Label();
            cboCompDir = new System.Windows.Forms.ComboBox();
            toggleSwitch1 = new ToggleSwitch();
            txtLog = new UserControl_Log();
            tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            lblCompVal = new System.Windows.Forms.Label();
            pnlCompValXy = new System.Windows.Forms.TableLayoutPanel();
            lblValXTag = new System.Windows.Forms.Label();
            lblCompValX = new System.Windows.Forms.Label();
            lblValYTag = new System.Windows.Forms.Label();
            lblCompValY = new System.Windows.Forms.Label();
            toolTipParams = new System.Windows.Forms.ToolTip(components);
            tlpRight.SuspendLayout();
            tlpTopInfo.SuspendLayout();
            tlpBottom.SuspendLayout();
            tlpPreviews.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel9.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            groupBox1.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            groupBox2.SuspendLayout();
            tlpFilterParams.SuspendLayout();
            pnlGainXy.SuspendLayout();
            pnlOffsetXy.SuspendLayout();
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
            offsetChart.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            offsetChart.Mode = ChartMode.Scatter;
            offsetChart.Name = "offsetChart";
            offsetChart.Picked = false;
            offsetChart.Size = new System.Drawing.Size(1100, 1240);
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
            tlpRight.Location = new System.Drawing.Point(1100, 0);
            tlpRight.Margin = new System.Windows.Forms.Padding(0);
            tlpRight.Name = "tlpRight";
            tlpRight.RowCount = 2;
            tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpRight.Size = new System.Drawing.Size(697, 1240);
            tlpRight.TabIndex = 0;
            // 
            // tlpTopInfo
            // 
            tlpTopInfo.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tlpTopInfo.ColumnCount = 4;
            tlpTopInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            tlpTopInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            tlpTopInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpTopInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 117F));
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
            tlpTopInfo.Size = new System.Drawing.Size(697, 120);
            tlpTopInfo.TabIndex = 0;
            // 
            // lblX
            // 
            lblX.AutoSize = true;
            lblX.Dock = System.Windows.Forms.DockStyle.Fill;
            lblX.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            lblX.ForeColor = System.Drawing.Color.FromArgb(24, 95, 165);
            lblX.Location = new System.Drawing.Point(6, 1);
            lblX.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            lblX.Name = "lblX";
            lblX.Size = new System.Drawing.Size(89, 58);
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
            lblY.Location = new System.Drawing.Point(106, 1);
            lblY.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            lblY.Name = "lblY";
            lblY.Size = new System.Drawing.Size(88, 58);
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
            lblAvg.Location = new System.Drawing.Point(205, 1);
            lblAvg.Margin = new System.Windows.Forms.Padding(5, 0, 11, 0);
            lblAvg.Name = "lblAvg";
            lblAvg.Size = new System.Drawing.Size(362, 58);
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
            lblResult.Location = new System.Drawing.Point(584, 1);
            lblResult.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            lblResult.Name = "lblResult";
            lblResult.Size = new System.Drawing.Size(107, 58);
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
            lblOkCount.Location = new System.Drawing.Point(6, 60);
            lblOkCount.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            lblOkCount.Name = "lblOkCount";
            lblOkCount.Size = new System.Drawing.Size(89, 59);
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
            lblNgCount.Location = new System.Drawing.Point(106, 60);
            lblNgCount.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            lblNgCount.Name = "lblNgCount";
            lblNgCount.Size = new System.Drawing.Size(88, 59);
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
            lblTotalCount.Location = new System.Drawing.Point(205, 60);
            lblTotalCount.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new System.Drawing.Size(368, 59);
            lblTotalCount.TabIndex = 7;
            lblTotalCount.Text = "总数: 0";
            lblTotalCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnResetStats
            // 
            btnResetStats.Dock = System.Windows.Forms.DockStyle.Fill;
            btnResetStats.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            btnResetStats.Location = new System.Drawing.Point(584, 66);
            btnResetStats.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            btnResetStats.Name = "btnResetStats";
            btnResetStats.Size = new System.Drawing.Size(107, 47);
            btnResetStats.TabIndex = 8;
            btnResetStats.Text = "清除";
            btnResetStats.UseVisualStyleBackColor = true;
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
            tlpBottom.Location = new System.Drawing.Point(0, 120);
            tlpBottom.Margin = new System.Windows.Forms.Padding(0);
            tlpBottom.Name = "tlpBottom";
            tlpBottom.RowCount = 2;
            tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 182F));
            tlpBottom.Size = new System.Drawing.Size(697, 1120);
            tlpBottom.TabIndex = 1;
            // 
            // tlpPreviews
            // 
            tlpPreviews.ColumnCount = 1;
            tlpPreviews.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpPreviews.Controls.Add(previewChart0, 0, 0);
            tlpPreviews.Controls.Add(previewChart1, 0, 1);
            tlpPreviews.Controls.Add(previewChart2, 0, 2);
            tlpPreviews.Controls.Add(previewChart3, 0, 3);
            tlpPreviews.Controls.Add(previewChart4, 0, 4);
            tlpPreviews.Controls.Add(previewChart5, 0, 5);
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
            tlpPreviews.Size = new System.Drawing.Size(264, 1120);
            tlpPreviews.TabIndex = 2;
            // 
            // previewChart0
            // 
            previewChart0.BackColor = System.Drawing.Color.White;
            previewChart0.Caption = "散点图";
            previewChart0.Compact = true;
            previewChart0.Cursor = System.Windows.Forms.Cursors.Hand;
            previewChart0.DataSource = null;
            previewChart0.DisplayRange = 100D;
            previewChart0.Dock = System.Windows.Forms.DockStyle.Fill;
            previewChart0.HintText = "";
            previewChart0.Location = new System.Drawing.Point(3, 3);
            previewChart0.Mode = ChartMode.Scatter;
            previewChart0.Name = "previewChart0";
            previewChart0.Picked = true;
            previewChart0.Size = new System.Drawing.Size(258, 180);
            previewChart0.TabIndex = 0;
            previewChart0.Tolerance = 10D;
            // 
            // previewChart1
            // 
            previewChart1.BackColor = System.Drawing.Color.White;
            previewChart1.Caption = "CPK";
            previewChart1.Compact = true;
            previewChart1.Cursor = System.Windows.Forms.Cursors.Hand;
            previewChart1.DataSource = null;
            previewChart1.DisplayRange = 100D;
            previewChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            previewChart1.HintText = "";
            previewChart1.Location = new System.Drawing.Point(3, 189);
            previewChart1.Mode = ChartMode.Cpk;
            previewChart1.Name = "previewChart1";
            previewChart1.Picked = false;
            previewChart1.Size = new System.Drawing.Size(258, 180);
            previewChart1.TabIndex = 1;
            previewChart1.Tolerance = 10D;
            // 
            // previewChart2
            // 
            previewChart2.BackColor = System.Drawing.Color.White;
            previewChart2.Caption = "距离趋势";
            previewChart2.Compact = true;
            previewChart2.Cursor = System.Windows.Forms.Cursors.Hand;
            previewChart2.DataSource = null;
            previewChart2.DisplayRange = 100D;
            previewChart2.Dock = System.Windows.Forms.DockStyle.Fill;
            previewChart2.HintText = "";
            previewChart2.Location = new System.Drawing.Point(3, 375);
            previewChart2.Mode = ChartMode.TrendR;
            previewChart2.Name = "previewChart2";
            previewChart2.Picked = false;
            previewChart2.Size = new System.Drawing.Size(258, 180);
            previewChart2.TabIndex = 2;
            previewChart2.Tolerance = 10D;
            // 
            // previewChart3
            // 
            previewChart3.BackColor = System.Drawing.Color.White;
            previewChart3.Caption = "分量柱状";
            previewChart3.Compact = true;
            previewChart3.Cursor = System.Windows.Forms.Cursors.Hand;
            previewChart3.DataSource = null;
            previewChart3.DisplayRange = 100D;
            previewChart3.Dock = System.Windows.Forms.DockStyle.Fill;
            previewChart3.HintText = "";
            previewChart3.Location = new System.Drawing.Point(3, 561);
            previewChart3.Mode = ChartMode.Bars;
            previewChart3.Name = "previewChart3";
            previewChart3.Picked = false;
            previewChart3.Size = new System.Drawing.Size(258, 180);
            previewChart3.TabIndex = 3;
            previewChart3.Tolerance = 10D;
            // 
            // previewChart4
            // 
            previewChart4.BackColor = System.Drawing.Color.White;
            previewChart4.Caption = "I-MR 控制图";
            previewChart4.Compact = true;
            previewChart4.Cursor = System.Windows.Forms.Cursors.Hand;
            previewChart4.DataSource = null;
            previewChart4.DisplayRange = 100D;
            previewChart4.Dock = System.Windows.Forms.DockStyle.Fill;
            previewChart4.HintText = "";
            previewChart4.Location = new System.Drawing.Point(3, 747);
            previewChart4.Mode = ChartMode.IMR;
            previewChart4.Name = "previewChart4";
            previewChart4.Picked = false;
            previewChart4.Size = new System.Drawing.Size(258, 180);
            previewChart4.TabIndex = 4;
            previewChart4.Tolerance = 10D;
            // 
            // previewChart5
            // 
            previewChart5.BackColor = System.Drawing.Color.White;
            previewChart5.Caption = "分布热力";
            previewChart5.Compact = true;
            previewChart5.Cursor = System.Windows.Forms.Cursors.Hand;
            previewChart5.DataSource = null;
            previewChart5.DisplayRange = 100D;
            previewChart5.Dock = System.Windows.Forms.DockStyle.Fill;
            previewChart5.HintText = "";
            previewChart5.Location = new System.Drawing.Point(3, 933);
            previewChart5.Mode = ChartMode.Heat;
            previewChart5.Name = "previewChart5";
            previewChart5.Picked = false;
            previewChart5.Size = new System.Drawing.Size(258, 184);
            previewChart5.TabIndex = 5;
            previewChart5.Tolerance = 10D;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoScroll = true;
            tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel9, 0, 5);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(groupBox1, 0, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel5, 0, 2);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel6, 0, 3);
            tableLayoutPanel1.Controls.Add(toggleSwitch1, 0, 4);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(268, 4);
            tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 448F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            tableLayoutPanel1.Size = new System.Drawing.Size(425, 930);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // tableLayoutPanel9
            // 
            tableLayoutPanel9.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel9.ColumnCount = 2;
            tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel9.Controls.Add(button3, 0, 0);
            tableLayoutPanel9.Controls.Add(btnGuide, 1, 0);
            tableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel9.Location = new System.Drawing.Point(5, 898);
            tableLayoutPanel9.Margin = new System.Windows.Forms.Padding(4);
            tableLayoutPanel9.Name = "tableLayoutPanel9";
            tableLayoutPanel9.RowCount = 1;
            tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel9.Size = new System.Drawing.Size(408, 48);
            tableLayoutPanel9.TabIndex = 5;
            // 
            // button3
            // 
            button3.Dock = System.Windows.Forms.DockStyle.Fill;
            button3.Location = new System.Drawing.Point(5, 5);
            button3.Margin = new System.Windows.Forms.Padding(4);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(194, 38);
            button3.TabIndex = 4;
            button3.Text = "保存参数";
            button3.UseVisualStyleBackColor = true;
            // 
            // btnGuide
            // 
            btnGuide.Dock = System.Windows.Forms.DockStyle.Fill;
            btnGuide.Location = new System.Drawing.Point(208, 5);
            btnGuide.Margin = new System.Windows.Forms.Padding(4);
            btnGuide.Name = "btnGuide";
            btnGuide.Size = new System.Drawing.Size(195, 38);
            btnGuide.TabIndex = 6;
            btnGuide.Text = "说明（图表/补偿）";
            toolTipParams.SetToolTip(btnGuide, "打开速查表：六张图表显示什么、四种补偿怎么算；窗口里还能打开原始 MD 文件");
            btnGuide.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 205F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 1, 0);
            tableLayoutPanel2.Controls.Add(button1, 0, 0);
            tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel2.Location = new System.Drawing.Point(5, 5);
            tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new System.Drawing.Size(408, 96);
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
            tableLayoutPanel3.Location = new System.Drawing.Point(206, 5);
            tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(4);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new System.Drawing.Size(197, 86);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = System.Windows.Forms.DockStyle.Fill;
            label2.Location = new System.Drawing.Point(5, 43);
            label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(187, 42);
            label2.TabIndex = 1;
            label2.Text = "机器人连接";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = System.Windows.Forms.DockStyle.Fill;
            label1.Location = new System.Drawing.Point(5, 1);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(187, 41);
            label1.TabIndex = 0;
            label1.Text = "视觉连接";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.Dock = System.Windows.Forms.DockStyle.Fill;
            button1.Location = new System.Drawing.Point(5, 5);
            button1.Margin = new System.Windows.Forms.Padding(4);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(192, 86);
            button1.TabIndex = 1;
            button1.Text = "通讯设置";
            button1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tableLayoutPanel4);
            groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox1.Location = new System.Drawing.Point(5, 110);
            groupBox1.Margin = new System.Windows.Forms.Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new System.Windows.Forms.Padding(4);
            groupBox1.Size = new System.Drawing.Size(408, 110);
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
            tableLayoutPanel4.Controls.Add(chkStrictParse, 0, 0);
            tableLayoutPanel4.Controls.Add(textBox3, 4, 1);
            tableLayoutPanel4.Controls.Add(label4, 3, 1);
            tableLayoutPanel4.Controls.Add(textBox2, 2, 1);
            tableLayoutPanel4.Controls.Add(label3, 1, 1);
            tableLayoutPanel4.Controls.Add(textBox1, 0, 1);
            tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel4.Location = new System.Drawing.Point(4, 27);
            tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(4);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel4.Size = new System.Drawing.Size(400, 79);
            tableLayoutPanel4.TabIndex = 0;
            // 
            // chkStrictParse
            // 
            chkStrictParse.Checked = true;
            chkStrictParse.CheckState = System.Windows.Forms.CheckState.Checked;
            tableLayoutPanel4.SetColumnSpan(chkStrictParse, 5);
            chkStrictParse.Dock = System.Windows.Forms.DockStyle.Fill;
            chkStrictParse.Location = new System.Drawing.Point(8, 3);
            chkStrictParse.Margin = new System.Windows.Forms.Padding(5, 0, 4, 0);
            chkStrictParse.Name = "chkStrictParse";
            chkStrictParse.Size = new System.Drawing.Size(385, 30);
            chkStrictParse.TabIndex = 5;
            chkStrictParse.Text = "开启";
            chkStrictParse.UseVisualStyleBackColor = true;
            // 
            // textBox3
            // 
            textBox3.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox3.FormattingEnabled = true;
            textBox3.Items.AddRange(new object[] { "\\r\\n", "\\n", "\\r", ";", ".", "。", "（无）" });
            textBox3.Location = new System.Drawing.Point(323, 40);
            textBox3.Margin = new System.Windows.Forms.Padding(4);
            textBox3.Name = "textBox3";
            textBox3.Size = new System.Drawing.Size(70, 32);
            textBox3.TabIndex = 4;
            textBox3.Text = "\\r\\n";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = System.Windows.Forms.DockStyle.Fill;
            label4.Location = new System.Drawing.Point(244, 36);
            label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(68, 40);
            label4.TabIndex = 3;
            label4.Text = "Y";
            label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox2
            // 
            textBox2.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox2.FormattingEnabled = true;
            textBox2.Items.AddRange(new object[] { ",", ";", "（空格）", "\\t", "（无）" });
            textBox2.Location = new System.Drawing.Point(165, 40);
            textBox2.Margin = new System.Windows.Forms.Padding(4);
            textBox2.Name = "textBox2";
            textBox2.Size = new System.Drawing.Size(68, 32);
            textBox2.TabIndex = 2;
            textBox2.Text = ",";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = System.Windows.Forms.DockStyle.Fill;
            label3.Location = new System.Drawing.Point(86, 36);
            label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(68, 40);
            label3.TabIndex = 1;
            label3.Text = "X";
            label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            textBox1.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox1.Location = new System.Drawing.Point(7, 41);
            textBox1.Margin = new System.Windows.Forms.Padding(4);
            textBox1.Name = "textBox1";
            textBox1.Size = new System.Drawing.Size(68, 30);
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
            tableLayoutPanel5.Location = new System.Drawing.Point(5, 229);
            tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(4);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 3;
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            tableLayoutPanel5.Size = new System.Drawing.Size(408, 142);
            tableLayoutPanel5.TabIndex = 2;
            // 
            // textBox6
            // 
            textBox6.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox6.Location = new System.Drawing.Point(208, 103);
            textBox6.Margin = new System.Windows.Forms.Padding(4);
            textBox6.Name = "textBox6";
            textBox6.Size = new System.Drawing.Size(195, 30);
            textBox6.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = System.Windows.Forms.DockStyle.Fill;
            label7.Location = new System.Drawing.Point(5, 95);
            label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(194, 46);
            label7.TabIndex = 8;
            label7.Text = "采样数量";
            label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox5
            // 
            textBox5.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox5.Location = new System.Drawing.Point(208, 56);
            textBox5.Margin = new System.Windows.Forms.Padding(4);
            textBox5.Name = "textBox5";
            textBox5.Size = new System.Drawing.Size(195, 30);
            textBox5.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = System.Windows.Forms.DockStyle.Fill;
            label6.Location = new System.Drawing.Point(5, 48);
            label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(194, 46);
            label6.TabIndex = 6;
            label6.Text = "显示范围（±）";
            label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox4
            // 
            textBox4.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox4.Location = new System.Drawing.Point(208, 9);
            textBox4.Margin = new System.Windows.Forms.Padding(4);
            textBox4.Name = "textBox4";
            textBox4.Size = new System.Drawing.Size(195, 30);
            textBox4.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = System.Windows.Forms.DockStyle.Fill;
            label5.Location = new System.Drawing.Point(5, 1);
            label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(194, 46);
            label5.TabIndex = 2;
            label5.Text = "判定半径";
            label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel6.ColumnCount = 1;
            tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel6.Controls.Add(groupBox2, 0, 0);
            tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel6.Location = new System.Drawing.Point(5, 380);
            tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(4);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel6.Size = new System.Drawing.Size(408, 440);
            tableLayoutPanel6.TabIndex = 3;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tlpFilterParams);
            groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox2.Location = new System.Drawing.Point(5, 5);
            groupBox2.Margin = new System.Windows.Forms.Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new System.Windows.Forms.Padding(4);
            groupBox2.Size = new System.Drawing.Size(398, 430);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "参数设置";
            // 
            // tlpFilterParams
            // 
            tlpFilterParams.ColumnCount = 2;
            tlpFilterParams.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpFilterParams.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpFilterParams.Controls.Add(label8, 0, 0);
            tlpFilterParams.Controls.Add(comboBox1, 1, 0);
            tlpFilterParams.Controls.Add(lblMethodDesc, 0, 1);
            tlpFilterParams.Controls.Add(lblParamName, 0, 2);
            tlpFilterParams.Controls.Add(txtParamValue, 1, 2);
            tlpFilterParams.Controls.Add(checkBox1, 0, 3);
            tlpFilterParams.Controls.Add(lblCompOutTitle, 0, 4);
            tlpFilterParams.Controls.Add(lblDeadband, 0, 5);
            tlpFilterParams.Controls.Add(txtDeadband, 1, 5);
            tlpFilterParams.Controls.Add(lblGain, 0, 6);
            tlpFilterParams.Controls.Add(pnlGainXy, 1, 6);
            tlpFilterParams.Controls.Add(lblOffsetX, 0, 7);
            tlpFilterParams.Controls.Add(pnlOffsetXy, 1, 7);
            tlpFilterParams.Controls.Add(lblMaxStep, 0, 8);
            tlpFilterParams.Controls.Add(txtMaxStep, 1, 8);
            tlpFilterParams.Controls.Add(lblCompDir, 0, 9);
            tlpFilterParams.Controls.Add(cboCompDir, 1, 9);
            tlpFilterParams.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpFilterParams.Location = new System.Drawing.Point(4, 27);
            tlpFilterParams.Margin = new System.Windows.Forms.Padding(4);
            tlpFilterParams.Name = "tlpFilterParams";
            tlpFilterParams.RowCount = 10;
            tlpFilterParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            tlpFilterParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            tlpFilterParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            tlpFilterParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            tlpFilterParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            tlpFilterParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            tlpFilterParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            tlpFilterParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            tlpFilterParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            tlpFilterParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            tlpFilterParams.Size = new System.Drawing.Size(390, 399);
            tlpFilterParams.TabIndex = 0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = System.Windows.Forms.DockStyle.Fill;
            label8.Location = new System.Drawing.Point(4, 0);
            label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(187, 40);
            label8.TabIndex = 9;
            label8.Text = "补偿方法";
            label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBox1
            // 
            comboBox1.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "一阶滞后滤波", "限幅平均滤波", "中位值平均滤波", "递推平均滤波" });
            comboBox1.Location = new System.Drawing.Point(199, 4);
            comboBox1.Margin = new System.Windows.Forms.Padding(4);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new System.Drawing.Size(187, 32);
            comboBox1.TabIndex = 10;
            // 
            // lblMethodDesc
            // 
            tlpFilterParams.SetColumnSpan(lblMethodDesc, 2);
            lblMethodDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            lblMethodDesc.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            lblMethodDesc.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            lblMethodDesc.Location = new System.Drawing.Point(4, 40);
            lblMethodDesc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblMethodDesc.Name = "lblMethodDesc";
            lblMethodDesc.Size = new System.Drawing.Size(382, 48);
            lblMethodDesc.TabIndex = 4;
            lblMethodDesc.Text = "一阶滞后滤波：对当前值与历史值加权平均，平滑系数越大越跟手";
            lblMethodDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblParamName
            // 
            lblParamName.Dock = System.Windows.Forms.DockStyle.Fill;
            lblParamName.Location = new System.Drawing.Point(4, 88);
            lblParamName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblParamName.Name = "lblParamName";
            lblParamName.Size = new System.Drawing.Size(187, 38);
            lblParamName.TabIndex = 0;
            lblParamName.Text = "平滑系数 (0.1-1.0)";
            lblParamName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtParamValue
            // 
            txtParamValue.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtParamValue.Location = new System.Drawing.Point(199, 92);
            txtParamValue.Margin = new System.Windows.Forms.Padding(4);
            txtParamValue.Name = "txtParamValue";
            txtParamValue.Size = new System.Drawing.Size(187, 30);
            txtParamValue.TabIndex = 1;
            txtParamValue.Text = "0.3";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            tlpFilterParams.SetColumnSpan(checkBox1, 2);
            checkBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            checkBox1.Location = new System.Drawing.Point(4, 130);
            checkBox1.Margin = new System.Windows.Forms.Padding(4);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new System.Drawing.Size(382, 26);
            checkBox1.TabIndex = 15;
            checkBox1.Text = "发送补偿值";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // lblCompOutTitle
            // 
            tlpFilterParams.SetColumnSpan(lblCompOutTitle, 2);
            lblCompOutTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            lblCompOutTitle.Font = new System.Drawing.Font("微软雅黑", 8.5F, System.Drawing.FontStyle.Bold);
            lblCompOutTitle.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            lblCompOutTitle.Location = new System.Drawing.Point(4, 160);
            lblCompOutTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblCompOutTitle.Name = "lblCompOutTitle";
            lblCompOutTitle.Size = new System.Drawing.Size(382, 24);
            lblCompOutTitle.TabIndex = 5;
            lblCompOutTitle.Text = "补偿输出（闭环安全）";
            lblCompOutTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            toolTipParams.SetToolTip(lblCompOutTitle, "补偿下发链，顺序固定：死区阈值（补不补）→ 补偿系数（补多少倍）→ 输出方向（往哪边补）→ 单步限幅（一步最多补多少）→ 附加补偿（最后加上你手动填的 x/y 增量）");
            // 
            // lblDeadband
            // 
            lblDeadband.Dock = System.Windows.Forms.DockStyle.Fill;
            lblDeadband.Location = new System.Drawing.Point(4, 184);
            lblDeadband.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblDeadband.Name = "lblDeadband";
            lblDeadband.Size = new System.Drawing.Size(187, 38);
            lblDeadband.TabIndex = 6;
            lblDeadband.Text = "死区阈值 (不灵敏区)";
            lblDeadband.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            toolTipParams.SetToolTip(lblDeadband, "偏移量 ≤ 死区阈值时本批不做动态修正，只发固定偏置——小偏移当噪声忽略，防止机床来回微调；0 = 关闭");
            // 
            // txtDeadband
            // 
            txtDeadband.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtDeadband.Location = new System.Drawing.Point(199, 188);
            txtDeadband.Margin = new System.Windows.Forms.Padding(4);
            txtDeadband.Name = "txtDeadband";
            txtDeadband.Size = new System.Drawing.Size(187, 30);
            txtDeadband.TabIndex = 7;
            txtDeadband.Text = "0";
            toolTipParams.SetToolTip(txtDeadband, "偏移量 ≤ 死区阈值时本批不做动态修正，只发固定偏置——小偏移当噪声忽略，防止机床来回微调；0 = 关闭");
            // 
            // lblGain
            // 
            lblGain.Dock = System.Windows.Forms.DockStyle.Fill;
            lblGain.Location = new System.Drawing.Point(4, 222);
            lblGain.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblGain.Name = "lblGain";
            lblGain.Size = new System.Drawing.Size(187, 38);
            lblGain.TabIndex = 8;
            lblGain.Text = "补偿系数 (X/Y)";
            lblGain.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            toolTipParams.SetToolTip(lblGain, "补偿系数：X、Y 各自独立缩放，最终输出 = 补偿 × 系数，范围 0.2~1.0；小于 1 起阻尼作用防过冲，1 = 不缩放；上限锁 1.0，防止闭环自激越补越偏。左框 X、右框 Y");
            // 
            // pnlGainXy
            // 
            pnlGainXy.ColumnCount = 4;
            pnlGainXy.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            pnlGainXy.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            pnlGainXy.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            pnlGainXy.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            pnlGainXy.Controls.Add(lblGainXTag, 0, 0);
            pnlGainXy.Controls.Add(txtGain, 1, 0);
            pnlGainXy.Controls.Add(lblGainYTag, 2, 0);
            pnlGainXy.Controls.Add(txtGainY, 3, 0);
            pnlGainXy.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlGainXy.Location = new System.Drawing.Point(195, 222);
            pnlGainXy.Margin = new System.Windows.Forms.Padding(0);
            pnlGainXy.Name = "pnlGainXy";
            pnlGainXy.RowCount = 1;
            pnlGainXy.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlGainXy.Size = new System.Drawing.Size(195, 38);
            pnlGainXy.TabIndex = 21;
            // 
            // lblGainXTag
            // 
            lblGainXTag.Dock = System.Windows.Forms.DockStyle.Fill;
            lblGainXTag.Location = new System.Drawing.Point(0, 0);
            lblGainXTag.Margin = new System.Windows.Forms.Padding(0);
            lblGainXTag.Name = "lblGainXTag";
            lblGainXTag.Size = new System.Drawing.Size(16, 38);
            lblGainXTag.TabIndex = 22;
            lblGainXTag.Text = "X";
            lblGainXTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtGain
            // 
            txtGain.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtGain.Location = new System.Drawing.Point(20, 4);
            txtGain.Margin = new System.Windows.Forms.Padding(4);
            txtGain.Name = "txtGain";
            txtGain.Size = new System.Drawing.Size(73, 30);
            txtGain.TabIndex = 9;
            txtGain.Text = "1";
            toolTipParams.SetToolTip(txtGain, "补偿系数：X、Y 各自独立缩放，最终输出 = 补偿 × 系数，范围 0.2~1.0；小于 1 起阻尼作用防过冲，1 = 不缩放；上限锁 1.0，防止闭环自激越补越偏。左框 X、右框 Y");
            // 
            // lblGainYTag
            // 
            lblGainYTag.Dock = System.Windows.Forms.DockStyle.Fill;
            lblGainYTag.Location = new System.Drawing.Point(97, 0);
            lblGainYTag.Margin = new System.Windows.Forms.Padding(0);
            lblGainYTag.Name = "lblGainYTag";
            lblGainYTag.Size = new System.Drawing.Size(16, 38);
            lblGainYTag.TabIndex = 23;
            lblGainYTag.Text = "Y";
            lblGainYTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtGainY
            // 
            txtGainY.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtGainY.Location = new System.Drawing.Point(115, 4);
            txtGainY.Margin = new System.Windows.Forms.Padding(2);
            txtGainY.Name = "txtGainY";
            txtGainY.Size = new System.Drawing.Size(78, 30);
            txtGainY.TabIndex = 16;
            txtGainY.Text = "1";
            toolTipParams.SetToolTip(txtGainY, "Y 方向补偿系数：最终输出 y = 补偿y × 系数Y，范围 0.2~1.0；两轴偏差特性不同（像素比例、刚性差异）时才需要设成不同值，一般与 X 保持一致");
            // 
            // lblOffsetX
            // 
            lblOffsetX.Dock = System.Windows.Forms.DockStyle.Fill;
            lblOffsetX.Location = new System.Drawing.Point(4, 260);
            lblOffsetX.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblOffsetX.Name = "lblOffsetX";
            lblOffsetX.Size = new System.Drawing.Size(187, 38);
            lblOffsetX.TabIndex = 17;
            lblOffsetX.Text = "补偿值 (X/Y)";
            lblOffsetX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            toolTipParams.SetToolTip(lblOffsetX, "手动填的固定增量：每攒满设定点数自动算出补偿后，x/y 再分别加上这里填的数才下发（下发x = 算出x × 系数X + 补偿值X）。正负均可，0 = 不加。左框 X、右框 Y");
            // 
            // pnlOffsetXy
            // 
            pnlOffsetXy.ColumnCount = 4;
            pnlOffsetXy.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            pnlOffsetXy.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            pnlOffsetXy.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            pnlOffsetXy.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            pnlOffsetXy.Controls.Add(lblOffsetXTag, 0, 0);
            pnlOffsetXy.Controls.Add(txtOffsetX, 1, 0);
            pnlOffsetXy.Controls.Add(lblOffsetYTag, 2, 0);
            pnlOffsetXy.Controls.Add(txtOffsetY, 3, 0);
            pnlOffsetXy.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlOffsetXy.Location = new System.Drawing.Point(195, 260);
            pnlOffsetXy.Margin = new System.Windows.Forms.Padding(0);
            pnlOffsetXy.Name = "pnlOffsetXy";
            pnlOffsetXy.RowCount = 1;
            pnlOffsetXy.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlOffsetXy.Size = new System.Drawing.Size(195, 38);
            pnlOffsetXy.TabIndex = 24;
            // 
            // lblOffsetXTag
            // 
            lblOffsetXTag.Dock = System.Windows.Forms.DockStyle.Fill;
            lblOffsetXTag.Location = new System.Drawing.Point(0, 0);
            lblOffsetXTag.Margin = new System.Windows.Forms.Padding(0);
            lblOffsetXTag.Name = "lblOffsetXTag";
            lblOffsetXTag.Size = new System.Drawing.Size(16, 38);
            lblOffsetXTag.TabIndex = 25;
            lblOffsetXTag.Text = "X";
            lblOffsetXTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtOffsetX
            // 
            txtOffsetX.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtOffsetX.Location = new System.Drawing.Point(20, 4);
            txtOffsetX.Margin = new System.Windows.Forms.Padding(4);
            txtOffsetX.Name = "txtOffsetX";
            txtOffsetX.Size = new System.Drawing.Size(73, 30);
            txtOffsetX.TabIndex = 18;
            txtOffsetX.Text = "0";
            toolTipParams.SetToolTip(txtOffsetX, "手动填的固定增量：每攒满设定点数自动算出补偿后，x 再加上这里填的数才下发（下发x = 算出x × 系数X + 附加补偿X）。正负均可，0 = 不加");
            // 
            // lblOffsetYTag
            // 
            lblOffsetYTag.Dock = System.Windows.Forms.DockStyle.Fill;
            lblOffsetYTag.Location = new System.Drawing.Point(97, 0);
            lblOffsetYTag.Margin = new System.Windows.Forms.Padding(0);
            lblOffsetYTag.Name = "lblOffsetYTag";
            lblOffsetYTag.Size = new System.Drawing.Size(16, 38);
            lblOffsetYTag.TabIndex = 26;
            lblOffsetYTag.Text = "Y";
            lblOffsetYTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtOffsetY
            // 
            txtOffsetY.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtOffsetY.Location = new System.Drawing.Point(115, 4);
            txtOffsetY.Margin = new System.Windows.Forms.Padding(2);
            txtOffsetY.Name = "txtOffsetY";
            txtOffsetY.Size = new System.Drawing.Size(78, 30);
            txtOffsetY.TabIndex = 20;
            txtOffsetY.Text = "0";
            toolTipParams.SetToolTip(txtOffsetY, "手动填的固定增量：每攒满设定点数自动算出补偿后，y 再加上这里填的数才下发（下发y = 算出y × 系数Y + 附加补偿Y）。正负均可，0 = 不加");
            // 
            // lblMaxStep
            // 
            lblMaxStep.Dock = System.Windows.Forms.DockStyle.Fill;
            lblMaxStep.Location = new System.Drawing.Point(4, 298);
            lblMaxStep.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblMaxStep.Name = "lblMaxStep";
            lblMaxStep.Size = new System.Drawing.Size(187, 38);
            lblMaxStep.TabIndex = 10;
            lblMaxStep.Text = "限幅(距离)";
            lblMaxStep.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            toolTipParams.SetToolTip(lblMaxStep, "对 X、Y 合成后的总补偿量设上限（模长 √(x²+y²)，单位与偏移相同，不是系数）：超出时 X、Y 按同一比例压缩，方向不变——不管算出多大值，机床一步走的总距离不会超过它；0 = 不限。默认 0，等于不启用");
            // 
            // txtMaxStep
            // 
            txtMaxStep.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtMaxStep.Location = new System.Drawing.Point(199, 302);
            txtMaxStep.Margin = new System.Windows.Forms.Padding(4);
            txtMaxStep.Name = "txtMaxStep";
            txtMaxStep.Size = new System.Drawing.Size(187, 30);
            txtMaxStep.TabIndex = 11;
            txtMaxStep.Text = "0";
            toolTipParams.SetToolTip(txtMaxStep, "对 X、Y 合成后的总补偿量设上限（模长 √(x²+y²)，单位与偏移相同，不是系数）：超出时 X、Y 按同一比例压缩，方向不变——不管算出多大值，机床一步走的总距离不会超过它；0 = 不限。默认 0，等于不启用");
            // 
            // lblCompDir
            // 
            lblCompDir.Dock = System.Windows.Forms.DockStyle.Fill;
            lblCompDir.Location = new System.Drawing.Point(4, 336);
            lblCompDir.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblCompDir.Name = "lblCompDir";
            lblCompDir.Size = new System.Drawing.Size(187, 63);
            lblCompDir.TabIndex = 12;
            lblCompDir.Text = "输出方向";
            lblCompDir.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            toolTipParams.SetToolTip(lblCompDir, "正向 = 发偏差本身；反向 = 发 −偏差——机械手臂那侧要的是「修正量」而不是「偏差」时选反向");
            // 
            // cboCompDir
            // 
            cboCompDir.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cboCompDir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboCompDir.FormattingEnabled = true;
            cboCompDir.Items.AddRange(new object[] { "正向（发偏差）", "反向（发 −偏差）" });
            cboCompDir.Location = new System.Drawing.Point(199, 351);
            cboCompDir.Margin = new System.Windows.Forms.Padding(4);
            cboCompDir.Name = "cboCompDir";
            cboCompDir.Size = new System.Drawing.Size(187, 32);
            cboCompDir.TabIndex = 13;
            toolTipParams.SetToolTip(cboCompDir, "正向 = 发偏差本身；反向 = 发 −偏差——机械手臂那侧要的是「修正量」而不是「偏差」时选反向");
            // 
            // toggleSwitch1
            // 
            toggleSwitch1.Checked = true;
            toggleSwitch1.Dock = System.Windows.Forms.DockStyle.Fill;
            toggleSwitch1.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            toggleSwitch1.Location = new System.Drawing.Point(5, 829);
            toggleSwitch1.Margin = new System.Windows.Forms.Padding(4);
            toggleSwitch1.Name = "toggleSwitch1";
            toggleSwitch1.Size = new System.Drawing.Size(408, 60);
            toggleSwitch1.TabIndex = 6;
            toggleSwitch1.Text = "演示模式";
            // 
            // txtLog
            // 
            txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            txtLog.Location = new System.Drawing.Point(268, 943);
            txtLog.LogPath = "./Data/Log.log";
            txtLog.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            txtLog.Name = "txtLog";
            txtLog.Size = new System.Drawing.Size(425, 172);
            txtLog.TabIndex = 2;
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel7.ColumnCount = 2;
            tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 235F));
            tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel7.Location = new System.Drawing.Point(5, 5);
            tableLayoutPanel7.Margin = new System.Windows.Forms.Padding(4);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 1;
            tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel7.Size = new System.Drawing.Size(399, 42);
            tableLayoutPanel7.TabIndex = 0;
            // 
            // tableLayoutPanel8
            // 
            tableLayoutPanel8.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel8.ColumnCount = 1;
            tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel8.Location = new System.Drawing.Point(5, 769);
            tableLayoutPanel8.Margin = new System.Windows.Forms.Padding(4);
            tableLayoutPanel8.Name = "tableLayoutPanel8";
            tableLayoutPanel8.RowCount = 1;
            tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel8.Size = new System.Drawing.Size(409, 43);
            tableLayoutPanel8.TabIndex = 4;
            // 
            // lblCompVal
            // 
            lblCompVal.Location = new System.Drawing.Point(0, 0);
            lblCompVal.Name = "lblCompVal";
            lblCompVal.Size = new System.Drawing.Size(100, 23);
            lblCompVal.TabIndex = 0;
            // 
            // pnlCompValXy
            // 
            pnlCompValXy.Location = new System.Drawing.Point(0, 0);
            pnlCompValXy.Name = "pnlCompValXy";
            pnlCompValXy.Size = new System.Drawing.Size(200, 100);
            pnlCompValXy.TabIndex = 0;
            // 
            // lblValXTag
            // 
            lblValXTag.Location = new System.Drawing.Point(0, 0);
            lblValXTag.Name = "lblValXTag";
            lblValXTag.Size = new System.Drawing.Size(100, 23);
            lblValXTag.TabIndex = 0;
            // 
            // lblCompValX
            // 
            lblCompValX.Location = new System.Drawing.Point(0, 0);
            lblCompValX.Name = "lblCompValX";
            lblCompValX.Size = new System.Drawing.Size(100, 23);
            lblCompValX.TabIndex = 0;
            // 
            // lblValYTag
            // 
            lblValYTag.Location = new System.Drawing.Point(0, 0);
            lblValYTag.Name = "lblValYTag";
            lblValYTag.Size = new System.Drawing.Size(100, 23);
            lblValYTag.TabIndex = 0;
            // 
            // lblCompValY
            // 
            lblCompValY.Location = new System.Drawing.Point(0, 0);
            lblCompValY.Name = "lblCompValY";
            lblCompValY.Size = new System.Drawing.Size(100, 23);
            lblCompValY.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1797, 1240);
            Controls.Add(offsetChart);
            Controls.Add(tlpRight);
            Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            MinimumSize = new System.Drawing.Size(1634, 1231);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "偏移显示";
            tlpRight.ResumeLayout(false);
            tlpTopInfo.ResumeLayout(false);
            tlpTopInfo.PerformLayout();
            tlpBottom.ResumeLayout(false);
            tlpPreviews.ResumeLayout(false);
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
            groupBox2.ResumeLayout(false);
            tlpFilterParams.ResumeLayout(false);
            tlpFilterParams.PerformLayout();
            pnlGainXy.ResumeLayout(false);
            pnlGainXy.PerformLayout();
            pnlOffsetXy.ResumeLayout(false);
            pnlOffsetXy.PerformLayout();
            ResumeLayout(false);
        }
        private OffsetChart offsetChart;
        private System.Windows.Forms.TableLayoutPanel tlpRight;
        private System.Windows.Forms.TableLayoutPanel tlpTopInfo;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private System.Windows.Forms.TableLayoutPanel tlpPreviews;
        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.Label lblY;
        private System.Windows.Forms.Label lblAvg;
        private System.Windows.Forms.Label lblOkCount;
        private System.Windows.Forms.Label lblNgCount;
        private System.Windows.Forms.Label lblTotalCount;
        private OffsetChart previewChart0;
        private OffsetChart previewChart1;
        private OffsetChart previewChart2;
        private OffsetChart previewChart3;
        private OffsetChart previewChart4;
        private OffsetChart previewChart5;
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
        private System.Windows.Forms.CheckBox chkStrictParse;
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
        private ToggleSwitch toggleSwitch1;
        private System.Windows.Forms.TableLayoutPanel tlpFilterParams;
        private System.Windows.Forms.Label lblParamName;
        private System.Windows.Forms.TextBox txtParamValue;
        private System.Windows.Forms.Label lblMethodDesc;
        private UserControl_Log txtLog;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Button btnResetStats;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnGuide;
        private System.Windows.Forms.Label lblCompOutTitle;
        private System.Windows.Forms.ToolTip toolTipParams;
        private System.Windows.Forms.Label lblDeadband;
        private System.Windows.Forms.TextBox txtDeadband;
        private System.Windows.Forms.Label lblGain;
        private System.Windows.Forms.Label lblCompVal;
        private System.Windows.Forms.TableLayoutPanel pnlCompValXy;
        private System.Windows.Forms.Label lblValXTag;
        private System.Windows.Forms.Label lblCompValX;
        private System.Windows.Forms.Label lblValYTag;
        private System.Windows.Forms.Label lblCompValY;
        private System.Windows.Forms.TextBox txtGain;
        private System.Windows.Forms.TableLayoutPanel pnlGainXy;
        private System.Windows.Forms.Label lblGainXTag;
        private System.Windows.Forms.Label lblGainYTag;
        private System.Windows.Forms.TextBox txtGainY;
        private System.Windows.Forms.Label lblOffsetX;
        private System.Windows.Forms.TableLayoutPanel pnlOffsetXy;
        private System.Windows.Forms.Label lblOffsetXTag;
        private System.Windows.Forms.Label lblOffsetYTag;
        private System.Windows.Forms.TextBox txtOffsetX;
        private System.Windows.Forms.TextBox txtOffsetY;
        private System.Windows.Forms.Label lblMaxStep;
        private System.Windows.Forms.TextBox txtMaxStep;
        private System.Windows.Forms.Label lblCompDir;
        private System.Windows.Forms.ComboBox cboCompDir;
    }
}
