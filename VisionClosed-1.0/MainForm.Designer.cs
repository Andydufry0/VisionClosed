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
            components = new System.ComponentModel.Container();
            menuMain = new System.Windows.Forms.MenuStrip();
            menuSetup = new System.Windows.Forms.ToolStripMenuItem();
            menuComm = new System.Windows.Forms.ToolStripMenuItem();
            menuRecv = new System.Windows.Forms.ToolStripMenuItem();
            menuParams = new System.Windows.Forms.ToolStripMenuItem();
            menuCam1 = new System.Windows.Forms.ToolStripMenuItem();
            menuCam2 = new System.Windows.Forms.ToolStripMenuItem();
            menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            menuGuide = new System.Windows.Forms.ToolStripMenuItem();
            menuManual = new System.Windows.Forms.ToolStripMenuItem();
            tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            tlpCommon = new System.Windows.Forms.TableLayoutPanel();
            tlpCommonTop = new System.Windows.Forms.TableLayoutPanel();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            toggleSwitch1 = new ToggleSwitch();
            tlpDual = new System.Windows.Forms.TableLayoutPanel();
            tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            txtLog = new UserControl_Log();
            btnClearLog = new System.Windows.Forms.Button();
            toolTipParams = new System.Windows.Forms.ToolTip(components);
            menuMain.SuspendLayout();
            tlpRoot.SuspendLayout();
            tlpCommon.SuspendLayout();
            tlpCommonTop.SuspendLayout();
            tlpBottom.SuspendLayout();
            SuspendLayout();
            // 
            // menuMain
            // 
            menuMain.Dock = System.Windows.Forms.DockStyle.Fill;
            menuMain.ImageScalingSize = new System.Drawing.Size(24, 24);
            menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { menuSetup, menuParams, menuHelp });
            menuMain.Location = new System.Drawing.Point(0, 0);
            menuMain.Name = "menuMain";
            menuMain.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            menuMain.Size = new System.Drawing.Size(1781, 30);
            menuMain.TabIndex = 0;
            // 
            // menuSetup
            // 
            menuSetup.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuComm, menuRecv });
            menuSetup.Name = "menuSetup";
            menuSetup.Size = new System.Drawing.Size(62, 30);
            menuSetup.Text = "通讯";
            menuSetup.ToolTipText = "通讯与报文格式：通讯面板、接收设置";
            // 
            // menuComm
            // 
            menuComm.Name = "menuComm";
            menuComm.Size = new System.Drawing.Size(197, 34);
            menuComm.Text = "通讯设置";
            menuComm.ToolTipText = "打开通讯面板：TCP服务器 收视觉软件的偏移数据，TCP客户端 发补偿给机械手臂";
            // 
            // menuRecv
            // 
            menuRecv.Name = "menuRecv";
            menuRecv.Size = new System.Drawing.Size(197, 34);
            menuRecv.Text = "接收设置…";
            menuRecv.ToolTipText = "报文解析格式：数据前缀、分隔符、帧尾标记、严格模式";
            // 
            // menuParams
            // 
            menuParams.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuCam1, menuCam2 });
            menuParams.Name = "menuParams";
            menuParams.Size = new System.Drawing.Size(98, 30);
            menuParams.Text = "参数设置";
            menuParams.ToolTipText = "分点位参数：左右两边图表各自的判定、显示、采样与补偿输出";
            // 
            // menuCam1
            // 
            menuCam1.Name = "menuCam1";
            menuCam1.Size = new System.Drawing.Size(231, 34);
            menuCam1.Text = "点位 1（左）…";
            menuCam1.ToolTipText = "打开左边图表的参数弹窗";
            // 
            // menuCam2
            // 
            menuCam2.Name = "menuCam2";
            menuCam2.Size = new System.Drawing.Size(231, 34);
            menuCam2.Text = "点位 2（右）…";
            menuCam2.ToolTipText = "打开右边图表的参数弹窗";
            // 
            // menuHelp
            // 
            menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuGuide, menuManual });
            menuHelp.Name = "menuHelp";
            menuHelp.Size = new System.Drawing.Size(62, 30);
            menuHelp.Text = "帮助";
            // 
            // menuGuide
            // 
            menuGuide.Name = "menuGuide";
            menuGuide.Size = new System.Drawing.Size(359, 34);
            menuGuide.Text = "操作指引（弹窗）…";
            // 
            // menuManual
            // 
            menuManual.Name = "menuManual";
            menuManual.Size = new System.Drawing.Size(359, 34);
            menuManual.Text = "操作手册（带截图与流程图）…";
            menuManual.ToolTipText = "用系统默认浏览器打开「操作手册.html」";
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpRoot.Controls.Add(menuMain, 0, 0);
            tlpRoot.Controls.Add(tlpCommon, 0, 1);
            tlpRoot.Controls.Add(tlpDual, 0, 2);
            tlpRoot.Controls.Add(tlpBottom, 0, 3);
            tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpRoot.Location = new System.Drawing.Point(0, 0);
            tlpRoot.Margin = new System.Windows.Forms.Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 4;
            tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 123F));
            tlpRoot.Size = new System.Drawing.Size(1781, 1201);
            tlpRoot.TabIndex = 0;
            // 
            // tlpCommon
            // 
            tlpCommon.ColumnCount = 1;
            tlpCommon.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpCommon.Controls.Add(tlpCommonTop, 0, 0);
            tlpCommon.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpCommon.Location = new System.Drawing.Point(4, 32);
            tlpCommon.Margin = new System.Windows.Forms.Padding(4, 2, 4, 0);
            tlpCommon.Name = "tlpCommon";
            tlpCommon.RowCount = 1;
            tlpCommon.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            tlpCommon.Size = new System.Drawing.Size(1773, 46);
            tlpCommon.TabIndex = 0;
            // 
            // tlpCommonTop
            // 
            tlpCommonTop.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tlpCommonTop.ColumnCount = 4;
            tlpCommonTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            tlpCommonTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            tlpCommonTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpCommonTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            tlpCommonTop.Controls.Add(label1, 0, 0);
            tlpCommonTop.Controls.Add(label2, 1, 0);
            tlpCommonTop.Controls.Add(toggleSwitch1, 3, 0);
            tlpCommonTop.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpCommonTop.Location = new System.Drawing.Point(0, 0);
            tlpCommonTop.Margin = new System.Windows.Forms.Padding(0);
            tlpCommonTop.Name = "tlpCommonTop";
            tlpCommonTop.RowCount = 1;
            tlpCommonTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpCommonTop.Size = new System.Drawing.Size(1773, 48);
            tlpCommonTop.TabIndex = 0;
            // 
            // label1
            // 
            label1.Cursor = System.Windows.Forms.Cursors.Hand;
            label1.Dock = System.Windows.Forms.DockStyle.Fill;
            label1.Location = new System.Drawing.Point(1, 1);
            label1.Margin = new System.Windows.Forms.Padding(0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(120, 46);
            label1.TabIndex = 1;
            label1.Text = "相机通讯";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Cursor = System.Windows.Forms.Cursors.Hand;
            label2.Dock = System.Windows.Forms.DockStyle.Fill;
            label2.Location = new System.Drawing.Point(122, 1);
            label2.Margin = new System.Windows.Forms.Padding(0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(120, 46);
            label2.TabIndex = 2;
            label2.Text = "机器人通讯";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // toggleSwitch1
            // 
            toggleSwitch1.Checked = false;
            toggleSwitch1.Dock = System.Windows.Forms.DockStyle.Fill;
            toggleSwitch1.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            toggleSwitch1.Location = new System.Drawing.Point(1634, 5);
            toggleSwitch1.Margin = new System.Windows.Forms.Padding(12, 4, 6, 4);
            toggleSwitch1.Name = "toggleSwitch1";
            toggleSwitch1.Size = new System.Drawing.Size(132, 38);
            toggleSwitch1.TabIndex = 2;
            toggleSwitch1.Text = "演示模式";
            toggleSwitch1.Visible = false;
            // 
            // tlpDual
            // 
            tlpDual.ColumnCount = 2;
            tlpDual.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpDual.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpDual.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpDual.Location = new System.Drawing.Point(4, 80);
            tlpDual.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            tlpDual.Name = "tlpDual";
            tlpDual.RowCount = 1;
            tlpDual.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpDual.Size = new System.Drawing.Size(1773, 996);
            tlpDual.TabIndex = 1;
            // 
            // tlpBottom
            // 
            tlpBottom.ColumnCount = 2;
            tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            tlpBottom.Controls.Add(txtLog, 0, 0);
            tlpBottom.Controls.Add(btnClearLog, 1, 0);
            tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpBottom.Location = new System.Drawing.Point(4, 1080);
            tlpBottom.Margin = new System.Windows.Forms.Padding(4, 2, 4, 4);
            tlpBottom.Name = "tlpBottom";
            tlpBottom.RowCount = 1;
            tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpBottom.Size = new System.Drawing.Size(1773, 117);
            tlpBottom.TabIndex = 2;
            // 
            // txtLog
            // 
            txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            txtLog.Location = new System.Drawing.Point(0, 0);
            txtLog.LogPath = "./Data/Log.log";
            txtLog.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            txtLog.Name = "txtLog";
            txtLog.Size = new System.Drawing.Size(1725, 117);
            txtLog.TabIndex = 0;
            // 
            // btnClearLog
            // 
            btnClearLog.Dock = System.Windows.Forms.DockStyle.Fill;
            btnClearLog.Location = new System.Drawing.Point(1731, 2);
            btnClearLog.Margin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new System.Drawing.Size(42, 113);
            btnClearLog.TabIndex = 1;
            btnClearLog.Text = "清理日志";
            btnClearLog.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1781, 1201);
            Controls.Add(tlpRoot);
            Font = new System.Drawing.Font("微软雅黑", 9F);
            MainMenuStrip = menuMain;
            MinimumSize = new System.Drawing.Size(1700, 900);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "rrd";
            menuMain.ResumeLayout(false);
            menuMain.PerformLayout();
            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            tlpCommon.ResumeLayout(false);
            tlpCommonTop.ResumeLayout(false);
            tlpBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem menuSetup;
        private System.Windows.Forms.ToolStripMenuItem menuComm;
        private System.Windows.Forms.ToolStripMenuItem menuRecv;
        private System.Windows.Forms.ToolStripMenuItem menuParams;
        private System.Windows.Forms.ToolStripMenuItem menuCam1;
        private System.Windows.Forms.ToolStripMenuItem menuCam2;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuGuide;
        private System.Windows.Forms.ToolStripMenuItem menuManual;

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.TableLayoutPanel tlpCommon;
        private System.Windows.Forms.TableLayoutPanel tlpCommonTop;
        private System.Windows.Forms.TableLayoutPanel tlpDual;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;

        private System.Windows.Forms.Button btnClearLog;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;


        private VisionClosed.ToggleSwitch toggleSwitch1;
        private VisionClosed.UserControl_Log txtLog;
        private System.Windows.Forms.ToolTip toolTipParams;
    }
}
