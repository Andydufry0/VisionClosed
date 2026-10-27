namespace RRD_Vision._1._0
{
    partial class EditorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditorForm));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.mvpProgramEditor1 = new Mvp.Csharp.Ui.Controls.MvpProgramEditor();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.mvpImageView1 = new Mvp.Csharp.Ui.Controls.MvpImageView();
            this.mvpConfigEditor1 = new Mvp.Csharp.Ui.Controls.MvpConfigEditor();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.mvpProgramEditor1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(962, 615);
            this.splitContainer1.SplitterDistance = 487;
            this.splitContainer1.TabIndex = 0;
            // 
            // mvpProgramEditor1
            // 
            this.mvpProgramEditor1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mvpProgramEditor1.Location = new System.Drawing.Point(0, 0);
            this.mvpProgramEditor1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.mvpProgramEditor1.Name = "mvpProgramEditor1";
            this.mvpProgramEditor1.Size = new System.Drawing.Size(487, 615);
            this.mvpProgramEditor1.TabIndex = 0;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.mvpImageView1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.mvpConfigEditor1);
            this.splitContainer2.Size = new System.Drawing.Size(471, 615);
            this.splitContainer2.SplitterDistance = 340;
            this.splitContainer2.TabIndex = 0;
            // 
            // mvpImageView1
            // 
            this.mvpImageView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mvpImageView1.Location = new System.Drawing.Point(0, 0);
            this.mvpImageView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.mvpImageView1.Name = "mvpImageView1";
            this.mvpImageView1.Size = new System.Drawing.Size(471, 340);
            this.mvpImageView1.TabIndex = 1;
            // 
            // mvpConfigEditor1
            // 
            this.mvpConfigEditor1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mvpConfigEditor1.Location = new System.Drawing.Point(0, 0);
            this.mvpConfigEditor1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.mvpConfigEditor1.Name = "mvpConfigEditor1";
            this.mvpConfigEditor1.Size = new System.Drawing.Size(471, 271);
            this.mvpConfigEditor1.TabIndex = 0;
            // 
            // EditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(962, 615);
            this.Controls.Add(this.splitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "EditorForm";
            this.Text = "VisisonEditor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormParams_FormClosing);
            this.Load += new System.EventHandler(this.EditorForm_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private Mvp.Csharp.Ui.Controls.MvpImageView mvpImageView1;
        private Mvp.Csharp.Ui.Controls.MvpConfigEditor mvpConfigEditor1;
        private Mvp.Csharp.Ui.Controls.MvpProgramEditor mvpProgramEditor1;
    }
}