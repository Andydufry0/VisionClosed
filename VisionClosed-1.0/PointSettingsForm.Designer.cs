namespace VisionClosed
{
    /// <summary>
    /// 参数设置弹窗的界面定义（设计器生成格式，可在 VS 设计器里拖拉拽调整）。
    /// 结构：Form → tlpRoot（说明行/内容区/按钮行）→ tlpContent 套 4 个 GroupBox，
    /// 每个 GroupBox 内一块四列 TableLayout（参数名|输入框|参数名|输入框），行高全部 AutoSize 随字体。
    /// </summary>
    partial class PointSettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>清理正在使用的资源</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tip = new System.Windows.Forms.ToolTip(components);
            cboMethod = new System.Windows.Forms.ComboBox();
            txtBase = new System.Windows.Forms.TextBox();
            txtRange = new System.Windows.Forms.TextBox();
            txtXlo = new System.Windows.Forms.TextBox();
            txtXhi = new System.Windows.Forms.TextBox();
            txtYlo = new System.Windows.Forms.TextBox();
            txtYhi = new System.Windows.Forms.TextBox();
            txtSamples = new System.Windows.Forms.TextBox();
            txtRejX = new System.Windows.Forms.TextBox();
            txtRejY = new System.Windows.Forms.TextBox();
            chkSend = new System.Windows.Forms.CheckBox();
            txtDeadX = new System.Windows.Forms.TextBox();
            txtDeadY = new System.Windows.Forms.TextBox();
            txtMaxStep = new System.Windows.Forms.TextBox();
            txtGainX = new System.Windows.Forms.TextBox();
            txtGainY = new System.Windows.Forms.TextBox();
            txtOffX = new System.Windows.Forms.TextBox();
            txtOffY = new System.Windows.Forms.TextBox();
            cboDir = new System.Windows.Forms.ComboBox();
            chkAngle = new System.Windows.Forms.CheckBox();
            txtAngDb = new System.Windows.Forms.TextBox();
            txtAngGain = new System.Windows.Forms.TextBox();
            txtAngOff = new System.Windows.Forms.TextBox();
            txtAngStep = new System.Windows.Forms.TextBox();
            txtAngRej = new System.Windows.Forms.TextBox();
            tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            lblIntro = new System.Windows.Forms.Label();
            tlpContent = new System.Windows.Forms.TableLayoutPanel();
            grpMethod = new System.Windows.Forms.GroupBox();
            tlpMethod = new System.Windows.Forms.TableLayoutPanel();
            lblMethod = new System.Windows.Forms.Label();
            lblMethodParam = new System.Windows.Forms.Label();
            txtMethodParam = new System.Windows.Forms.TextBox();
            grpJudge = new System.Windows.Forms.GroupBox();
            tlpJudge = new System.Windows.Forms.TableLayoutPanel();
            lblBase = new System.Windows.Forms.Label();
            lblRange = new System.Windows.Forms.Label();
            lblXlo = new System.Windows.Forms.Label();
            lblXhi = new System.Windows.Forms.Label();
            lblYlo = new System.Windows.Forms.Label();
            lblYhi = new System.Windows.Forms.Label();
            lblSamples = new System.Windows.Forms.Label();
            lblRejX = new System.Windows.Forms.Label();
            lblRejY = new System.Windows.Forms.Label();
            grpOutput = new System.Windows.Forms.GroupBox();
            tlpOutput = new System.Windows.Forms.TableLayoutPanel();
            lblDeadX = new System.Windows.Forms.Label();
            lblDeadY = new System.Windows.Forms.Label();
            lblMaxStep = new System.Windows.Forms.Label();
            lblGainX = new System.Windows.Forms.Label();
            lblGainY = new System.Windows.Forms.Label();
            lblOffX = new System.Windows.Forms.Label();
            lblOffY = new System.Windows.Forms.Label();
            lblDir = new System.Windows.Forms.Label();
            grpAngle = new System.Windows.Forms.GroupBox();
            tlpAngle = new System.Windows.Forms.TableLayoutPanel();
            lblAngDb = new System.Windows.Forms.Label();
            lblAngGain = new System.Windows.Forms.Label();
            lblAngOff = new System.Windows.Forms.Label();
            lblAngStep = new System.Windows.Forms.Label();
            lblAngRej = new System.Windows.Forms.Label();
            flpButtons = new System.Windows.Forms.FlowLayoutPanel();
            btnOk = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            tlpRoot.SuspendLayout();
            tlpContent.SuspendLayout();
            grpMethod.SuspendLayout();
            tlpMethod.SuspendLayout();
            grpJudge.SuspendLayout();
            tlpJudge.SuspendLayout();
            grpOutput.SuspendLayout();
            tlpOutput.SuspendLayout();
            grpAngle.SuspendLayout();
            tlpAngle.SuspendLayout();
            flpButtons.SuspendLayout();
            SuspendLayout();
            // 
            // cboMethod
            // 
            tlpMethod.SetColumnSpan(cboMethod, 3);
            cboMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            cboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboMethod.Location = new System.Drawing.Point(113, 3);
            cboMethod.Name = "cboMethod";
            cboMethod.Size = new System.Drawing.Size(604, 32);
            cboMethod.TabIndex = 1;
            tip.SetToolTip(cboMethod, "本批均值与上批输出加权，越大越跟手；详见各方法悬停提示");
            // 
            // txtBase
            // 
            txtBase.Dock = System.Windows.Forms.DockStyle.Fill;
            txtBase.Location = new System.Drawing.Point(113, 3);
            txtBase.Name = "txtBase";
            txtBase.Size = new System.Drawing.Size(241, 30);
            txtBase.TabIndex = 1;
            txtBase.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtBase, "原始值减去它 = 真实偏移");
            // 
            // txtRange
            // 
            txtRange.Dock = System.Windows.Forms.DockStyle.Fill;
            txtRange.Location = new System.Drawing.Point(470, 3);
            txtRange.Name = "txtRange";
            txtRange.Size = new System.Drawing.Size(241, 30);
            txtRange.TabIndex = 3;
            txtRange.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtRange, "坐标轴显示 ± 多少，只影响看图");
            // 
            // txtXlo
            // 
            txtXlo.Dock = System.Windows.Forms.DockStyle.Fill;
            txtXlo.Location = new System.Drawing.Point(113, 39);
            txtXlo.Name = "txtXlo";
            txtXlo.Size = new System.Drawing.Size(241, 30);
            txtXlo.TabIndex = 5;
            txtXlo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtXlo, "原始值落在上下限内才算 OK");
            // 
            // txtXhi
            // 
            txtXhi.Dock = System.Windows.Forms.DockStyle.Fill;
            txtXhi.Location = new System.Drawing.Point(470, 39);
            txtXhi.Name = "txtXhi";
            txtXhi.Size = new System.Drawing.Size(241, 30);
            txtXhi.TabIndex = 7;
            txtXhi.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtXhi, "原始值落在上下限内才算 OK");
            // 
            // txtYlo
            // 
            txtYlo.Dock = System.Windows.Forms.DockStyle.Fill;
            txtYlo.Location = new System.Drawing.Point(113, 75);
            txtYlo.Name = "txtYlo";
            txtYlo.Size = new System.Drawing.Size(241, 30);
            txtYlo.TabIndex = 9;
            txtYlo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtYlo, "原始值落在上下限内才算 OK");
            // 
            // txtYhi
            // 
            txtYhi.Dock = System.Windows.Forms.DockStyle.Fill;
            txtYhi.Location = new System.Drawing.Point(470, 75);
            txtYhi.Name = "txtYhi";
            txtYhi.Size = new System.Drawing.Size(241, 30);
            txtYhi.TabIndex = 11;
            txtYhi.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtYhi, "原始值落在上下限内才算 OK");
            // 
            // txtSamples
            // 
            txtSamples.Dock = System.Windows.Forms.DockStyle.Fill;
            txtSamples.Location = new System.Drawing.Point(113, 111);
            txtSamples.Name = "txtSamples";
            txtSamples.Size = new System.Drawing.Size(241, 30);
            txtSamples.TabIndex = 13;
            txtSamples.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtSamples, "攒够这么多帧算一次补偿并下发");
            // 
            // lblRejX
            // 
            lblRejX.Dock = System.Windows.Forms.DockStyle.Fill;
            lblRejX.Location = new System.Drawing.Point(3, 144);
            lblRejX.Name = "lblRejX";
            lblRejX.Size = new System.Drawing.Size(104, 36);
            lblRejX.TabIndex = 14;
            lblRejX.Text = "拦截阈值 X";
            lblRejX.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtRejX
            // 
            txtRejX.Dock = System.Windows.Forms.DockStyle.Fill;
            txtRejX.Location = new System.Drawing.Point(113, 147);
            txtRejX.Name = "txtRejX";
            txtRejX.Size = new System.Drawing.Size(241, 30);
            txtRejX.TabIndex = 15;
            txtRejX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtRejX, "X 偏移绝对值超过它就整点拦截（该帧本点位不参与计算）。0 = X 不拦截");
            // 
            // lblRejY
            // 
            lblRejY.Dock = System.Windows.Forms.DockStyle.Fill;
            lblRejY.Location = new System.Drawing.Point(263, 144);
            lblRejY.Name = "lblRejY";
            lblRejY.Size = new System.Drawing.Size(104, 36);
            lblRejY.TabIndex = 16;
            lblRejY.Text = "拦截阈值 Y";
            lblRejY.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtRejY
            // 
            txtRejY.Dock = System.Windows.Forms.DockStyle.Fill;
            txtRejY.Location = new System.Drawing.Point(470, 147);
            txtRejY.Name = "txtRejY";
            txtRejY.Size = new System.Drawing.Size(241, 30);
            txtRejY.TabIndex = 17;
            txtRejY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtRejY, "Y 偏移绝对值超过它就整点拦截（该帧本点位不参与计算）。0 = Y 不拦截");
            // 
            // chkSend
            // 
            tlpOutput.SetColumnSpan(chkSend, 4);
            chkSend.Dock = System.Windows.Forms.DockStyle.Fill;
            chkSend.Location = new System.Drawing.Point(3, 3);
            chkSend.Name = "chkSend";
            chkSend.Size = new System.Drawing.Size(708, 24);
            chkSend.TabIndex = 0;
            chkSend.Text = "发送补偿值（不勾 = 本路永远发 0）";
            tip.SetToolTip(chkSend, "本点位参与下发；不勾 = 本路永远发 0");
            // 
            // txtDeadX
            // 
            txtDeadX.Dock = System.Windows.Forms.DockStyle.Fill;
            txtDeadX.Location = new System.Drawing.Point(113, 33);
            txtDeadX.Name = "txtDeadX";
            txtDeadX.Size = new System.Drawing.Size(241, 30);
            txtDeadX.TabIndex = 2;
            txtDeadX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtDeadX, "X 轴不补偿区：|X 偏差| 小于它就补 0（噪声范围内不修正，防机床来回抖），另一轴照补。0 = 关");
            // 
            // txtDeadY
            // 
            txtDeadY.Dock = System.Windows.Forms.DockStyle.Fill;
            txtDeadY.Location = new System.Drawing.Point(470, 33);
            txtDeadY.Name = "txtDeadY";
            txtDeadY.Size = new System.Drawing.Size(241, 30);
            txtDeadY.TabIndex = 4;
            txtDeadY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtDeadY, "Y 轴不补偿区：|Y 偏差| 小于它就补 0（噪声范围内不修正，防机床来回抖），另一轴照补。0 = 关");
            // 
            // txtMaxStep
            // 
            txtMaxStep.Dock = System.Windows.Forms.DockStyle.Fill;
            txtMaxStep.Location = new System.Drawing.Point(113, 138);
            txtMaxStep.Name = "txtMaxStep";
            txtMaxStep.Size = new System.Drawing.Size(241, 30);
            txtMaxStep.TabIndex = 14;
            txtMaxStep.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtMaxStep, "单次下发的模长上限；0=不限");
            // 
            // txtGainX
            // 
            txtGainX.Dock = System.Windows.Forms.DockStyle.Fill;
            txtGainX.Location = new System.Drawing.Point(113, 69);
            txtGainX.Name = "txtGainX";
            txtGainX.Size = new System.Drawing.Size(241, 30);
            txtGainX.TabIndex = 6;
            txtGainX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtGainX, "偏差×系数=下发量；0.2~1.0 阻尼");
            // 
            // txtGainY
            // 
            txtGainY.Dock = System.Windows.Forms.DockStyle.Fill;
            txtGainY.Location = new System.Drawing.Point(470, 69);
            txtGainY.Name = "txtGainY";
            txtGainY.Size = new System.Drawing.Size(241, 30);
            txtGainY.TabIndex = 8;
            txtGainY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtGainY, "偏差×系数=下发量；0.2~1.0 阻尼");
            // 
            // txtOffX
            // 
            txtOffX.Dock = System.Windows.Forms.DockStyle.Fill;
            txtOffX.Location = new System.Drawing.Point(113, 105);
            txtOffX.Name = "txtOffX";
            txtOffX.Size = new System.Drawing.Size(241, 30);
            txtOffX.TabIndex = 10;
            txtOffX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtOffX, "附加偏置，直接加在补偿值上消零偏");
            // 
            // txtOffY
            // 
            txtOffY.Dock = System.Windows.Forms.DockStyle.Fill;
            txtOffY.Location = new System.Drawing.Point(470, 105);
            txtOffY.Name = "txtOffY";
            txtOffY.Size = new System.Drawing.Size(241, 30);
            txtOffY.TabIndex = 12;
            txtOffY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtOffY, "附加偏置，直接加在补偿值上消零偏");
            // 
            // cboDir
            // 
            cboDir.Dock = System.Windows.Forms.DockStyle.Fill;
            cboDir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboDir.Location = new System.Drawing.Point(470, 138);
            cboDir.Name = "cboDir";
            cboDir.Size = new System.Drawing.Size(241, 32);
            cboDir.TabIndex = 16;
            tip.SetToolTip(cboDir, "要修正量而不是偏差时选反向");
            // 
            // chkAngle
            // 
            tlpAngle.SetColumnSpan(chkAngle, 4);
            chkAngle.Dock = System.Windows.Forms.DockStyle.Fill;
            chkAngle.Location = new System.Drawing.Point(3, 3);
            chkAngle.Name = "chkAngle";
            chkAngle.Size = new System.Drawing.Size(708, 24);
            chkAngle.TabIndex = 0;
            chkAngle.Text = "发送角度补偿（不勾 = 角度位发 0）";
            tip.SetToolTip(chkAngle, "勾选 = 报文角度位发计算出的角度补偿；不勾 = 发 0");
            // 
            // txtAngDb
            // 
            txtAngDb.Dock = System.Windows.Forms.DockStyle.Fill;
            txtAngDb.Location = new System.Drawing.Point(113, 33);
            txtAngDb.Name = "txtAngDb";
            txtAngDb.Size = new System.Drawing.Size(241, 30);
            txtAngDb.TabIndex = 2;
            txtAngDb.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtAngDb, "角度不补偿区：角度小于它就不修正，发 0");
            // 
            // txtAngGain
            // 
            txtAngGain.Dock = System.Windows.Forms.DockStyle.Fill;
            txtAngGain.Location = new System.Drawing.Point(470, 33);
            txtAngGain.Name = "txtAngGain";
            txtAngGain.Size = new System.Drawing.Size(241, 30);
            txtAngGain.TabIndex = 4;
            txtAngGain.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtAngGain, "角度×系数 = 下发角度");
            // 
            // txtAngOff
            // 
            txtAngOff.Dock = System.Windows.Forms.DockStyle.Fill;
            txtAngOff.Location = new System.Drawing.Point(113, 69);
            txtAngOff.Name = "txtAngOff";
            txtAngOff.Size = new System.Drawing.Size(241, 30);
            txtAngOff.TabIndex = 6;
            txtAngOff.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtAngOff, "固定加在角度输出上消角度零偏");
            //
            // txtAngStep
            //
            txtAngStep.Dock = System.Windows.Forms.DockStyle.Fill;
            txtAngStep.Location = new System.Drawing.Point(470, 69);
            txtAngStep.Name = "txtAngStep";
            txtAngStep.Size = new System.Drawing.Size(241, 30);
            txtAngStep.TabIndex = 8;
            txtAngStep.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtAngStep, "单次下发角度上限；0=不限");
            //
            // txtAngRej
            //
            txtAngRej.Dock = System.Windows.Forms.DockStyle.Fill;
            txtAngRej.Location = new System.Drawing.Point(113, 183);
            txtAngRej.Name = "txtAngRej";
            txtAngRej.Size = new System.Drawing.Size(241, 30);
            txtAngRej.TabIndex = 19;
            txtAngRej.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            tip.SetToolTip(txtAngRej, "实测角度绝对值超过它，本帧角度不可信，不参与计算。0 = 不拦截");
            // 
            // tlpRoot
            // 
            tlpRoot.BackColor = System.Drawing.Color.White;
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpRoot.Controls.Add(lblIntro, 0, 0);
            tlpRoot.Controls.Add(tlpContent, 0, 1);
            tlpRoot.Controls.Add(flpButtons, 0, 2);
            tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpRoot.Location = new System.Drawing.Point(0, 0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.Padding = new System.Windows.Forms.Padding(12);
            tlpRoot.RowCount = 3;
            tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpRoot.Size = new System.Drawing.Size(756, 770);
            tlpRoot.TabIndex = 0;
            // 
            // lblIntro
            // 
            lblIntro.Dock = System.Windows.Forms.DockStyle.Fill;
            lblIntro.ForeColor = System.Drawing.Color.FromArgb(95, 94, 90);
            lblIntro.Location = new System.Drawing.Point(15, 12);
            lblIntro.Name = "lblIntro";
            lblIntro.Size = new System.Drawing.Size(726, 23);
            lblIntro.TabIndex = 0;
            lblIntro.Text = "下面只改本点位这一路；另一路（另一个点位）的参数互不影响。";
            lblIntro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpContent
            // 
            tlpContent.AutoScroll = true;
            tlpContent.ColumnCount = 1;
            tlpContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpContent.Controls.Add(grpMethod, 0, 0);
            tlpContent.Controls.Add(grpJudge, 0, 1);
            tlpContent.Controls.Add(grpOutput, 0, 2);
            tlpContent.Controls.Add(grpAngle, 0, 3);
            tlpContent.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpContent.Location = new System.Drawing.Point(15, 38);
            tlpContent.Name = "tlpContent";
            tlpContent.RowCount = 4;
            tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpContent.Size = new System.Drawing.Size(726, 651);
            tlpContent.TabIndex = 1;
            // 
            // grpMethod
            // 
            grpMethod.AutoSize = true;
            grpMethod.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            grpMethod.Controls.Add(tlpMethod);
            grpMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            grpMethod.Location = new System.Drawing.Point(3, 3);
            grpMethod.Name = "grpMethod";
            grpMethod.Size = new System.Drawing.Size(720, 103);
            grpMethod.TabIndex = 0;
            grpMethod.TabStop = false;
            grpMethod.Text = "补偿方法（只作用于本点位）";
            // 
            // tlpMethod
            // 
            tlpMethod.AutoSize = true;
            tlpMethod.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            tlpMethod.ColumnCount = 4;
                        tlpMethod.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            tlpMethod.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 197F));
            tlpMethod.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            tlpMethod.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 197F));
            tlpMethod.Controls.Add(lblMethod, 0, 0);
            tlpMethod.Controls.Add(cboMethod, 1, 0);
            tlpMethod.Controls.Add(lblMethodParam, 0, 1);
            tlpMethod.Controls.Add(txtMethodParam, 1, 1);
            tlpMethod.Dock = System.Windows.Forms.DockStyle.Top;
            tlpMethod.Location = new System.Drawing.Point(3, 26);
            tlpMethod.Name = "tlpMethod";
            tlpMethod.RowCount = 2;
            tlpMethod.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpMethod.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpMethod.Size = new System.Drawing.Size(714, 74);
            tlpMethod.TabIndex = 0;
            // 
            // lblMethod
            // 
            lblMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            lblMethod.Location = new System.Drawing.Point(3, 0);
            lblMethod.Name = "lblMethod";
            lblMethod.Size = new System.Drawing.Size(104, 38);
            lblMethod.TabIndex = 0;
            lblMethod.Text = "补偿方法";
            lblMethod.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMethodParam
            // 
            lblMethodParam.Dock = System.Windows.Forms.DockStyle.Fill;
            lblMethodParam.Location = new System.Drawing.Point(3, 38);
            lblMethodParam.Name = "lblMethodParam";
            lblMethodParam.Size = new System.Drawing.Size(104, 36);
            lblMethodParam.TabIndex = 2;
            lblMethodParam.Text = "方法参数";
            lblMethodParam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtMethodParam
            // 
            tlpMethod.SetColumnSpan(txtMethodParam, 3);
            txtMethodParam.Dock = System.Windows.Forms.DockStyle.Fill;
            txtMethodParam.Location = new System.Drawing.Point(113, 41);
            txtMethodParam.Name = "txtMethodParam";
            txtMethodParam.Size = new System.Drawing.Size(604, 30);
            txtMethodParam.TabIndex = 3;
            txtMethodParam.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // grpJudge
            // 
            grpJudge.AutoSize = true;
            grpJudge.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            grpJudge.Controls.Add(tlpJudge);
            grpJudge.Dock = System.Windows.Forms.DockStyle.Fill;
            grpJudge.Location = new System.Drawing.Point(3, 112);
            grpJudge.Name = "grpJudge";
            grpJudge.Size = new System.Drawing.Size(720, 173);
            grpJudge.TabIndex = 1;
            grpJudge.TabStop = false;
            grpJudge.Text = "图表与判定（只作用于本点位）";
            // 
            // tlpJudge
            // 
            tlpJudge.AutoSize = true;
            tlpJudge.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            tlpJudge.ColumnCount = 4;
                        tlpJudge.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            tlpJudge.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 197F));
            tlpJudge.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            tlpJudge.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 197F));
            tlpJudge.Controls.Add(lblBase, 0, 0);
            tlpJudge.Controls.Add(txtBase, 1, 0);
            tlpJudge.Controls.Add(lblRange, 2, 0);
            tlpJudge.Controls.Add(txtRange, 3, 0);
            tlpJudge.Controls.Add(lblXlo, 0, 1);
            tlpJudge.Controls.Add(txtXlo, 1, 1);
            tlpJudge.Controls.Add(lblXhi, 2, 1);
            tlpJudge.Controls.Add(txtXhi, 3, 1);
            tlpJudge.Controls.Add(lblYlo, 0, 2);
            tlpJudge.Controls.Add(txtYlo, 1, 2);
            tlpJudge.Controls.Add(lblYhi, 2, 2);
            tlpJudge.Controls.Add(txtYhi, 3, 2);
            tlpJudge.Controls.Add(lblSamples, 0, 3);
            tlpJudge.Controls.Add(txtSamples, 1, 3);
            tlpJudge.Controls.Add(lblRejX, 0, 4);
            tlpJudge.Controls.Add(txtRejX, 1, 4);
            tlpJudge.Controls.Add(lblRejY, 2, 4);
            tlpJudge.Controls.Add(txtRejY, 3, 4);
            tlpJudge.Controls.Add(lblAngRej, 0, 5);
            tlpJudge.Controls.Add(txtAngRej, 1, 5);
            tlpJudge.Dock = System.Windows.Forms.DockStyle.Top;
            tlpJudge.Location = new System.Drawing.Point(3, 26);
            tlpJudge.Name = "tlpJudge";
            tlpJudge.RowCount = 6;
            tlpJudge.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpJudge.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpJudge.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpJudge.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpJudge.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpJudge.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpJudge.Size = new System.Drawing.Size(714, 216);
            tlpJudge.TabIndex = 0;
            // 
            // lblBase
            // 
            lblBase.Dock = System.Windows.Forms.DockStyle.Fill;
            lblBase.Location = new System.Drawing.Point(3, 0);
            lblBase.Name = "lblBase";
            lblBase.Size = new System.Drawing.Size(104, 36);
            lblBase.TabIndex = 0;
            lblBase.Text = "基准值";
            lblBase.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRange
            // 
            lblRange.Dock = System.Windows.Forms.DockStyle.Fill;
            lblRange.Location = new System.Drawing.Point(263, 0);
            lblRange.Name = "lblRange";
            lblRange.Size = new System.Drawing.Size(104, 36);
            lblRange.TabIndex = 2;
            lblRange.Text = "显示范围";
            lblRange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblXlo
            // 
            lblXlo.Dock = System.Windows.Forms.DockStyle.Fill;
            lblXlo.Location = new System.Drawing.Point(3, 36);
            lblXlo.Name = "lblXlo";
            lblXlo.Size = new System.Drawing.Size(104, 36);
            lblXlo.TabIndex = 4;
            lblXlo.Text = "X 下限";
            lblXlo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblXhi
            // 
            lblXhi.Dock = System.Windows.Forms.DockStyle.Fill;
            lblXhi.Location = new System.Drawing.Point(263, 36);
            lblXhi.Name = "lblXhi";
            lblXhi.Size = new System.Drawing.Size(104, 36);
            lblXhi.TabIndex = 6;
            lblXhi.Text = "X 上限";
            lblXhi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblYlo
            // 
            lblYlo.Dock = System.Windows.Forms.DockStyle.Fill;
            lblYlo.Location = new System.Drawing.Point(3, 72);
            lblYlo.Name = "lblYlo";
            lblYlo.Size = new System.Drawing.Size(104, 36);
            lblYlo.TabIndex = 8;
            lblYlo.Text = "Y 下限";
            lblYlo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblYhi
            // 
            lblYhi.Dock = System.Windows.Forms.DockStyle.Fill;
            lblYhi.Location = new System.Drawing.Point(263, 72);
            lblYhi.Name = "lblYhi";
            lblYhi.Size = new System.Drawing.Size(104, 36);
            lblYhi.TabIndex = 10;
            lblYhi.Text = "Y 上限";
            lblYhi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSamples
            // 
            lblSamples.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSamples.Location = new System.Drawing.Point(3, 108);
            lblSamples.Name = "lblSamples";
            lblSamples.Size = new System.Drawing.Size(104, 36);
            lblSamples.TabIndex = 12;
            lblSamples.Text = "采样数量";
            lblSamples.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpOutput
            // 
            grpOutput.AutoSize = true;
            grpOutput.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            grpOutput.Controls.Add(tlpOutput);
            grpOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            grpOutput.Location = new System.Drawing.Point(3, 291);
            grpOutput.Name = "grpOutput";
            grpOutput.Size = new System.Drawing.Size(720, 205);
            grpOutput.TabIndex = 2;
            grpOutput.TabStop = false;
            grpOutput.Text = "补偿输出（只作用于本点位）";
            // 
            // tlpOutput
            // 
            tlpOutput.AutoSize = true;
            tlpOutput.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            tlpOutput.ColumnCount = 4;
                        tlpOutput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            tlpOutput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 197F));
            tlpOutput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            tlpOutput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 197F));
            tlpOutput.Controls.Add(chkSend, 0, 0);
            tlpOutput.Controls.Add(lblDeadX, 0, 1);
            tlpOutput.Controls.Add(txtDeadX, 1, 1);
            tlpOutput.Controls.Add(lblDeadY, 2, 1);
            tlpOutput.Controls.Add(txtDeadY, 3, 1);
            tlpOutput.Controls.Add(lblGainX, 0, 2);
            tlpOutput.Controls.Add(txtGainX, 1, 2);
            tlpOutput.Controls.Add(lblGainY, 2, 2);
            tlpOutput.Controls.Add(txtGainY, 3, 2);
            tlpOutput.Controls.Add(lblOffX, 0, 3);
            tlpOutput.Controls.Add(txtOffX, 1, 3);
            tlpOutput.Controls.Add(lblOffY, 2, 3);
            tlpOutput.Controls.Add(txtOffY, 3, 3);
            tlpOutput.Controls.Add(lblMaxStep, 0, 4);
            tlpOutput.Controls.Add(txtMaxStep, 1, 4);
            tlpOutput.Controls.Add(lblDir, 2, 4);
            tlpOutput.Controls.Add(cboDir, 3, 4);
            tlpOutput.Dock = System.Windows.Forms.DockStyle.Top;
            tlpOutput.Location = new System.Drawing.Point(3, 26);
            tlpOutput.Name = "tlpOutput";
            tlpOutput.RowCount = 5;
            tlpOutput.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpOutput.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpOutput.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpOutput.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpOutput.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpOutput.Size = new System.Drawing.Size(714, 176);
            tlpOutput.TabIndex = 0;
            // 
            // lblDeadX
            // 
            lblDeadX.Dock = System.Windows.Forms.DockStyle.Fill;
            lblDeadX.Location = new System.Drawing.Point(3, 30);
            lblDeadX.Name = "lblDeadX";
            lblDeadX.Size = new System.Drawing.Size(104, 36);
            lblDeadX.TabIndex = 1;
            lblDeadX.Text = "不补偿区 X";
            lblDeadX.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDeadY
            // 
            lblDeadY.Dock = System.Windows.Forms.DockStyle.Fill;
            lblDeadY.Location = new System.Drawing.Point(263, 30);
            lblDeadY.Name = "lblDeadY";
            lblDeadY.Size = new System.Drawing.Size(104, 36);
            lblDeadY.TabIndex = 3;
            lblDeadY.Text = "不补偿区 Y";
            lblDeadY.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMaxStep
            // 
            lblMaxStep.Dock = System.Windows.Forms.DockStyle.Fill;
            lblMaxStep.Location = new System.Drawing.Point(3, 138);
            lblMaxStep.Name = "lblMaxStep";
            lblMaxStep.Size = new System.Drawing.Size(104, 36);
            lblMaxStep.TabIndex = 13;
            lblMaxStep.Text = "单步限幅";
            lblMaxStep.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblGainX
            // 
            lblGainX.Dock = System.Windows.Forms.DockStyle.Fill;
            lblGainX.Location = new System.Drawing.Point(3, 66);
            lblGainX.Name = "lblGainX";
            lblGainX.Size = new System.Drawing.Size(104, 36);
            lblGainX.TabIndex = 5;
            lblGainX.Text = "X 系数";
            lblGainX.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblGainY
            // 
            lblGainY.Dock = System.Windows.Forms.DockStyle.Fill;
            lblGainY.Location = new System.Drawing.Point(263, 66);
            lblGainY.Name = "lblGainY";
            lblGainY.Size = new System.Drawing.Size(104, 36);
            lblGainY.TabIndex = 7;
            lblGainY.Text = "Y 系数";
            lblGainY.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblOffX
            // 
            lblOffX.Dock = System.Windows.Forms.DockStyle.Fill;
            lblOffX.Location = new System.Drawing.Point(3, 102);
            lblOffX.Name = "lblOffX";
            lblOffX.Size = new System.Drawing.Size(104, 36);
            lblOffX.TabIndex = 9;
            lblOffX.Text = "X 偏置";
            lblOffX.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblOffY
            // 
            lblOffY.Dock = System.Windows.Forms.DockStyle.Fill;
            lblOffY.Location = new System.Drawing.Point(263, 102);
            lblOffY.Name = "lblOffY";
            lblOffY.Size = new System.Drawing.Size(104, 36);
            lblOffY.TabIndex = 11;
            lblOffY.Text = "Y 偏置";
            lblOffY.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDir
            // 
            lblDir.Dock = System.Windows.Forms.DockStyle.Fill;
            lblDir.Location = new System.Drawing.Point(263, 138);
            lblDir.Name = "lblDir";
            lblDir.Size = new System.Drawing.Size(104, 36);
            lblDir.TabIndex = 15;
            lblDir.Text = "输出方向";
            lblDir.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpAngle
            // 
            grpAngle.AutoSize = true;
            grpAngle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            grpAngle.Controls.Add(tlpAngle);
            grpAngle.Dock = System.Windows.Forms.DockStyle.Fill;
            grpAngle.Location = new System.Drawing.Point(3, 502);
            grpAngle.Name = "grpAngle";
            grpAngle.Size = new System.Drawing.Size(720, 146);
            grpAngle.TabIndex = 3;
            grpAngle.TabStop = false;
            grpAngle.Text = "角度补偿（只作用于本点位）";
            // 
            // tlpAngle
            // 
            tlpAngle.AutoSize = true;
            tlpAngle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            tlpAngle.ColumnCount = 4;
                        tlpAngle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            tlpAngle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 197F));
            tlpAngle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            tlpAngle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 197F));
            tlpAngle.Controls.Add(chkAngle, 0, 0);
            tlpAngle.Controls.Add(lblAngDb, 0, 1);
            tlpAngle.Controls.Add(txtAngDb, 1, 1);
            tlpAngle.Controls.Add(lblAngGain, 2, 1);
            tlpAngle.Controls.Add(txtAngGain, 3, 1);
            tlpAngle.Controls.Add(lblAngOff, 0, 2);
            tlpAngle.Controls.Add(txtAngOff, 1, 2);
            tlpAngle.Controls.Add(lblAngStep, 2, 2);
            tlpAngle.Controls.Add(txtAngStep, 3, 2);
            tlpAngle.Dock = System.Windows.Forms.DockStyle.Top;
            tlpAngle.Location = new System.Drawing.Point(3, 26);
            tlpAngle.Name = "tlpAngle";
            tlpAngle.RowCount = 3;
            tlpAngle.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpAngle.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpAngle.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpAngle.Size = new System.Drawing.Size(714, 102);
            tlpAngle.TabIndex = 0;
            // 
            // lblAngDb
            // 
            lblAngDb.Dock = System.Windows.Forms.DockStyle.Fill;
            lblAngDb.Location = new System.Drawing.Point(3, 30);
            lblAngDb.Name = "lblAngDb";
            lblAngDb.Size = new System.Drawing.Size(104, 36);
            lblAngDb.TabIndex = 1;
            lblAngDb.Text = "不补偿区(角度)";
            lblAngDb.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAngGain
            // 
            lblAngGain.Dock = System.Windows.Forms.DockStyle.Fill;
            lblAngGain.Location = new System.Drawing.Point(263, 30);
            lblAngGain.Name = "lblAngGain";
            lblAngGain.Size = new System.Drawing.Size(104, 36);
            lblAngGain.TabIndex = 3;
            lblAngGain.Text = "角度系数";
            lblAngGain.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAngOff
            // 
            lblAngOff.Dock = System.Windows.Forms.DockStyle.Fill;
            lblAngOff.Location = new System.Drawing.Point(3, 66);
            lblAngOff.Name = "lblAngOff";
            lblAngOff.Size = new System.Drawing.Size(104, 36);
            lblAngOff.TabIndex = 5;
            lblAngOff.Text = "角度偏置";
            lblAngOff.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblAngStep
            //
            lblAngStep.Dock = System.Windows.Forms.DockStyle.Fill;
            lblAngStep.Location = new System.Drawing.Point(263, 66);
            lblAngStep.Name = "lblAngStep";
            lblAngStep.Size = new System.Drawing.Size(104, 36);
            lblAngStep.TabIndex = 7;
            lblAngStep.Text = "角度单步";
            lblAngStep.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblAngRej（放在「图表与判定」组里，与拦截阈值 X/Y 同块）
            //
            lblAngRej.Dock = System.Windows.Forms.DockStyle.Fill;
            lblAngRej.Location = new System.Drawing.Point(3, 180);
            lblAngRej.Name = "lblAngRej";
            lblAngRej.Size = new System.Drawing.Size(104, 36);
            lblAngRej.TabIndex = 18;
            lblAngRej.Text = "拦截阈值(角度)";
            lblAngRej.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // flpButtons
            // 
            flpButtons.Controls.Add(btnOk);
            flpButtons.Controls.Add(btnCancel);
            flpButtons.AutoSize = true;
            flpButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            flpButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            flpButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            flpButtons.Location = new System.Drawing.Point(15, 695);
            flpButtons.Name = "flpButtons";
            flpButtons.Size = new System.Drawing.Size(726, 60);
            flpButtons.TabIndex = 2;
            flpButtons.WrapContents = false;
            // 
            // btnOk
            // 
            btnOk.Location = new System.Drawing.Point(631, 3);
            btnOk.Name = "btnOk";
            btnOk.Size = new System.Drawing.Size(92, 32);
            btnOk.TabIndex = 0;
            btnOk.Text = "确定";
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnCancel.Location = new System.Drawing.Point(533, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(92, 32);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "取消";
            // 
            // PointSettingsForm
            // 
            AcceptButton = btnOk;
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            BackColor = System.Drawing.Color.White;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(756, 836);   //内容自然高 + 余量：拦截阈值 X/Y(角度)共两行
            Controls.Add(tlpRoot);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PointSettingsForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "点位 · 参数设置";
            tlpRoot.ResumeLayout(false);
            tlpContent.ResumeLayout(false);
            tlpContent.PerformLayout();
            grpMethod.ResumeLayout(false);
            grpMethod.PerformLayout();
            tlpMethod.ResumeLayout(false);
            tlpMethod.PerformLayout();
            grpJudge.ResumeLayout(false);
            grpJudge.PerformLayout();
            tlpJudge.ResumeLayout(false);
            tlpJudge.PerformLayout();
            grpOutput.ResumeLayout(false);
            grpOutput.PerformLayout();
            tlpOutput.ResumeLayout(false);
            tlpOutput.PerformLayout();
            grpAngle.ResumeLayout(false);
            grpAngle.PerformLayout();
            tlpAngle.ResumeLayout(false);
            tlpAngle.PerformLayout();
            flpButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ToolTip tip;
        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Label lblIntro;
        private System.Windows.Forms.TableLayoutPanel tlpContent;
        private System.Windows.Forms.GroupBox grpMethod;
        private System.Windows.Forms.TableLayoutPanel tlpMethod;
        private System.Windows.Forms.ComboBox cboMethod;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.Label lblMethodParam;
        private System.Windows.Forms.TextBox txtMethodParam;
        private System.Windows.Forms.GroupBox grpJudge;
        private System.Windows.Forms.TableLayoutPanel tlpJudge;
        private System.Windows.Forms.Label lblBase;
        private System.Windows.Forms.Label lblRange;
        private System.Windows.Forms.Label lblXlo;
        private System.Windows.Forms.Label lblXhi;
        private System.Windows.Forms.Label lblYlo;
        private System.Windows.Forms.Label lblYhi;
        private System.Windows.Forms.Label lblSamples;
        private System.Windows.Forms.Label lblRejX;
        private System.Windows.Forms.Label lblRejY;
        private System.Windows.Forms.TextBox txtRejX;
        private System.Windows.Forms.TextBox txtRejY;
        private System.Windows.Forms.TextBox txtBase;
        private System.Windows.Forms.TextBox txtRange;
        private System.Windows.Forms.TextBox txtXlo;
        private System.Windows.Forms.TextBox txtXhi;
        private System.Windows.Forms.TextBox txtYlo;
        private System.Windows.Forms.TextBox txtYhi;
        private System.Windows.Forms.TextBox txtSamples;
        private System.Windows.Forms.GroupBox grpOutput;
        private System.Windows.Forms.TableLayoutPanel tlpOutput;
        private System.Windows.Forms.CheckBox chkSend;
        private System.Windows.Forms.Label lblDeadX;
        private System.Windows.Forms.Label lblDeadY;
        private System.Windows.Forms.Label lblMaxStep;
        private System.Windows.Forms.Label lblGainX;
        private System.Windows.Forms.Label lblGainY;
        private System.Windows.Forms.Label lblOffX;
        private System.Windows.Forms.Label lblOffY;
        private System.Windows.Forms.Label lblDir;
        private System.Windows.Forms.ComboBox cboDir;
        private System.Windows.Forms.TextBox txtDeadX;
        private System.Windows.Forms.TextBox txtDeadY;
        private System.Windows.Forms.TextBox txtMaxStep;
        private System.Windows.Forms.TextBox txtGainX;
        private System.Windows.Forms.TextBox txtGainY;
        private System.Windows.Forms.TextBox txtOffX;
        private System.Windows.Forms.TextBox txtOffY;
        private System.Windows.Forms.GroupBox grpAngle;
        private System.Windows.Forms.TableLayoutPanel tlpAngle;
        private System.Windows.Forms.CheckBox chkAngle;
        private System.Windows.Forms.Label lblAngDb;
        private System.Windows.Forms.Label lblAngGain;
        private System.Windows.Forms.Label lblAngOff;
        private System.Windows.Forms.Label lblAngStep;
        private System.Windows.Forms.Label lblAngRej;
        private System.Windows.Forms.TextBox txtAngDb;
        private System.Windows.Forms.TextBox txtAngGain;
        private System.Windows.Forms.TextBox txtAngOff;
        private System.Windows.Forms.TextBox txtAngStep;
        private System.Windows.Forms.TextBox txtAngRej;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}
