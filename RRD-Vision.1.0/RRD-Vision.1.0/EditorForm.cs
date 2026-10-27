using Mvp.Csharp.Core;
using Mvp.Csharp.Ui.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RRD_Vision._1._0
{
    public partial class EditorForm : Form
    {
        public EditorForm()
        {
            InitializeComponent();
        }

        private void EditorForm_Load(object sender, EventArgs e)
        {
            Sharedvar.InitForm(this);

            mvpConfigEditor1.Bind(mvpProgramEditor1);
            mvpImageView1.Bind(mvpProgramEditor1);
            mvpConfigEditor1.Bind(mvpImageView1);
        }

        private void FormParams_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                MvpProject.Project.Save();
            }
            catch (Exception)
            {

                //throw;
            }
            
        }

    }
}
