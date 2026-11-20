namespace VisionClosed
{
    /// <summary>
    /// 「图表与补偿说明 · 速查表」窗口——设计器拆分文件。
    /// 全部静态控件与布局在此搭建（VS 设计器可直接拖调），业务逻辑在 GuideForm.cs。
    /// 结构：Form → tlpRoot（1 列 2 行）→ 浏览器（100%）/ 底部工具条 tlpBottom。
    /// </summary>
    partial class GuideForm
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
            this.components = new System.ComponentModel.Container();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.browser = new System.Windows.Forms.WebBrowser();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.lblSource = new System.Windows.Forms.Label();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.tip = new System.Windows.Forms.ToolTip(this.components);
            this.tlpRoot.SuspendLayout();
            this.tlpBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpRoot
            //
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.browser, 0, 0);
            this.tlpRoot.Controls.Add(this.tlpBottom, 0, 1);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.RowCount = 2;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpRoot.Size = new System.Drawing.Size(984, 761);
            this.tlpRoot.TabIndex = 0;
            //
            // browser
            //
            this.browser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.browser.IsWebBrowserContextMenuEnabled = false;
            this.browser.Location = new System.Drawing.Point(0, 0);
            this.browser.MinimumSize = new System.Drawing.Size(20, 20);
            this.browser.Name = "browser";
            this.browser.ScriptErrorsSuppressed = true;
            this.browser.Size = new System.Drawing.Size(984, 717);
            this.browser.TabIndex = 0;
            //
            // tlpBottom（底部工具条：数据源标签 | 打开 MD | 关闭）
            //
            this.tlpBottom.BackColor = System.Drawing.Color.FromArgb(246, 248, 250);
            this.tlpBottom.ColumnCount = 3;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpBottom.Controls.Add(this.lblSource, 0, 0);
            this.tlpBottom.Controls.Add(this.btnOpen, 1, 0);
            this.tlpBottom.Controls.Add(this.btnClose, 2, 0);
            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottom.Location = new System.Drawing.Point(0, 717);
            this.tlpBottom.Name = "tlpBottom";
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.Size = new System.Drawing.Size(984, 44);
            this.tlpBottom.TabIndex = 1;
            //
            // lblSource
            //
            this.lblSource.AutoSize = true;
            this.lblSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSource.ForeColor = System.Drawing.Color.FromArgb(100, 110, 120);
            this.lblSource.Location = new System.Drawing.Point(10, 0);
            this.lblSource.Margin = new System.Windows.Forms.Padding(10, 0, 8, 0);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(700, 44);
            this.lblSource.TabIndex = 0;
            this.lblSource.Text = "数据源：图表与补偿速查表.md";
            this.lblSource.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnOpen / btnClose
            //
            this.btnOpen.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnOpen.Location = new System.Drawing.Point(718, 8);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(150, 28);
            this.btnOpen.TabIndex = 1;
            this.btnOpen.Text = "打开 MD 文件";
            this.btnOpen.UseVisualStyleBackColor = true;
            //
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnClose.Location = new System.Drawing.Point(876, 8);
            this.btnClose.Margin = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 28);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "关闭";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // GuideForm
            //
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tlpRoot);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "GuideForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "图表与补偿说明 · 速查表";
            this.tlpRoot.ResumeLayout(false);
            this.tlpBottom.ResumeLayout(false);
            this.tlpBottom.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.WebBrowser browser;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ToolTip tip;
    }
}
