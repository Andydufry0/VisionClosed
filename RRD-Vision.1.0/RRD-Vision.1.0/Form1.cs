using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RRD_Vision._1._0
{
    public partial class Form1 : Form
    {
        WorkJobs workJobs;
        long startime;
        private bool _StartTimerFilder = false;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Sharedvar.OnSendSignal += OnWorkThreadSignal;
            Sharedvar.InitForm(this);

            //读取本地job
            //comboBox1.Items.AddRange(Sharedvar.GetJobFiles("Data/jobs").ToArray());
            //if (comboBox1.Items.Count > 0)
            //{
               comboBox1.SelectedIndex = 0;
            //}

            InitParams();
            InitWorkTread();

            //InitModbusTcpClient();

        }

        private void InitParams()
        {
            Sharedvar.jobName = comboBox1.Text;
            var config = Sharedvar.ReadPathParams(comboBox1.Text, Sharedvar.PathConfig);
            foreach (var kvp in config)
            {
                if (kvp.Key == "总数")
                {
                    label2.Text = kvp.Value.ToString();
                }
                else if (kvp.Key == "通过")
                {
                    label4.Text = kvp.Value.ToString();
                }
                else if (kvp.Key == "失败")
                {
                    label6.Text = kvp.Value.ToString();
                }else if (kvp.Key == "ImagePath")
                {
                    chosePathToolStripMenuItem.Text = kvp.Value.ToString();
                }
            }
        }

        private void InitWorkTread()
        {
            if (workJobs != null)
            {
                workJobs.CleanUp();
                workJobs = null;
            }
            workJobs = new WorkJobs();
            workJobs.InitMvpProject(mvpImageView1, $"./Data/03.job", comboBox1.SelectedIndex);
            //workJobs.InitMvpProject(mvpImageView1, $"Data/jobs/{comboBox1.Text}", comboBox1.SelectedIndex);
        }

        private void OnWorkThreadSignal(string name, string cmd, string retValue)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string, string, string>(OnWorkThreadSignal),name, cmd, retValue);
                return;
            }
            if (name == "WorkThread")
            {
                switch (cmd)
                {
                    case "Over":                        
                        userControl_Log1.LogMsg($"耗时：{Sharedvar.DiffMs(startime)}ms");
                        label2.Text = (int.Parse(label2.Text) + 1).ToString();
                        if (retValue == "True")
                        {
                            label7.BackColor = Color.LimeGreen;
                            label7.Text = "OK";
                            label4.Text = (int.Parse(label4.Text) + 1).ToString();
                        }
                        else
                        {
                            label7.BackColor = Color.Red;
                            label7.Text = "NG";
                            label6.Text = (int.Parse(label6.Text) + 1).ToString();
                        }
                        userControl_Log1.LogMsg(retValue);

                        Sharedvar.CutPredImg(chosePathToolStripMenuItem.Text);
                        StartTimerFilder();
                        break;
                    case "Stop":
                        button3.Text = button3.Text != "开始" ? "开始" : button3.Text;
                        userControl_Log1.LogMsg("运行结束");
                        break;

                    case "Error":
                        userControl_Log1.LogMsg(retValue);
                        break;

                    case "out_XY":
                        userControl_Log2.LogMsg("current-XY:" + retValue);
                        break;
                    case "offset_XY":
                        userControl_Log2.LogMsg("offset-XY:" + retValue, Color.Green);
                        break;
                    default:
                        break;
                }
            }
        }
        private void button3_Click_1(object sender, EventArgs e)
        {
            BtnStarte(false);
            if (radioButton2.Checked)
            {
                try
                {
                    if (Sharedvar.IsFolderEmpty(chosePathToolStripMenuItem.Text))
                    {
                        workJobs.StartWorkOnce();
                    }
                }
                catch (Exception ex)
                {
                    userControl_Log1.LogMsg(ex.Message);
                    //throw;
                }
                BtnStarte(true);
            }
            else if (radioButton1.Checked)
            {
                tabControl1.SelectTab(1);
                if (Sharedvar.IsFolderEmpty(chosePathToolStripMenuItem.Text))
                {
                    workJobs.StartWorkOnce();
                }
                StartTimerFilder();
                //原有逻辑是触发循环
                // workJobs.StartWorkContinuous();
            }

        }
        private void button2_Click(object sender, EventArgs e)
        {
            _StartTimerFilder = false;

            if (radioButton1.Checked)
            {
                workJobs.StopWork();
            }

            BtnStarte(true);
            SaveCount();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            var editor = new EditorForm();
            editor.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.label2.Text = "0";
            this.label4.Text = "0";
            this.label6.Text = "0";
            SaveCount();
        }
        private void SaveCount()
        {
            Sharedvar.SaveParams("总数", label2.Text, comboBox1.Text);
            Sharedvar.SaveParams("通过", label4.Text, comboBox1.Text);
            Sharedvar.SaveParams("失败", label6.Text, comboBox1.Text);
        }

        private void BtnStarte(bool btnstarte)
        {
            //comboBox1.Enabled = btnstarte;
            button1.Enabled = btnstarte;
            //button2.Enabled = btnstarte;
            radioButton1.Enabled = btnstarte;
            radioButton2.Enabled = btnstarte;
            button3.Enabled = btnstarte;
            button4.Enabled = btnstarte;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveCount();
            workJobs.CleanUp();
        }

        private void StartTimerFilder()
        {
            if (_StartTimerFilder) return;
            _StartTimerFilder = true;

            // 开后台线程
            new Thread(() =>
            {
                while (_StartTimerFilder)
                {
                    if (Sharedvar.IsFolderEmpty(chosePathToolStripMenuItem.Text))
                    {
                        _StartTimerFilder = false;
                        startime = Sharedvar.GetTime();
                        workJobs.StartWorkOnce();
                    }
                    Thread.Sleep(200); // 间隔500ms，降低CPU占用
                }
            }).Start();
        }

        private void chosePathToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "请选择包含图片的文件夹";
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string folder = folderDialog.SelectedPath;
                    chosePathToolStripMenuItem.Text = folder;
                    userControl_Log1.LogMsg($"设置路径： {folder}");
                    Sharedvar.SaveParams("ImagePath", folder, comboBox1.Text);
                }
            }

        }


    }
}
