using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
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
        private string _imgFolder = "";     // 图片文件夹路径缓存：StartTimerFilder 的后台线程读这个，不碰 UI 控件
        private bool _lastResult = false;   // 最近一帧判定结果，供偏移图表配色

        //偏移值在界面上每 200ms 出一条：25fps 全刷 RichTextBox + ScrollToCaret 会把 UI 拖垮。
        //CSV 那边不节流，逐帧全量记录。
        private const int UiLogIntervalMs = 200;
        private int _curUiTick;
        private int _offUiTick;

        //解析 out_XY / offset_XY 用的正则，编译一次复用（原写法每帧都要走 Regex.Match 的缓存查找）。
        //信号实际长这样：(X=1.234, Y=-5.678):Angle0.123  /  [X=0.012, Y=0.034]:Angle0.005
        //两路只差外层括号，角度在 :Angle 后面，一个正则一起抓
        private static readonly Regex ReXYA = new Regex(
            @"X=(-?[\d.]+),\s*Y=(-?[\d.]+).*?:Angle\s*(-?[\d.]*)", RegexOptions.Compiled);

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            //先把窗体尺寸定下来（屏幕工作区的 2/3），再排布图表面板；
            //否则 FitChartPanel 会先按设计器里的尺寸算一遍，白做一次布局
            Sharedvar.InitForm(this);

            //图表跟着「可用空间」自动等比缩放：格子宽度一变，面板高度跟着变，格子永远是正方形
            tabPage1.SizeChanged += tabPage1_SizeChanged;
            FitChartPanel();

            Sharedvar.OnSendSignal += OnWorkThreadSignal;

            //读取本地job（目前 job 列表在设计器里写死，动态读取已注释）
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;

            InitParams();       //ini 里的值先填进输入框（job 加载后会被 job 真实值覆盖）
            ApplySettings();    //界面值同步给图表判定圆（job 还没加载，只改黄圈）
            InitWorkTread();    //加载 job，加载完内部会再读一次真实值回填
            _imgFolder = chosePathToolStripMenuItem.Text;   //后台线程要用，缓存成字段别跨线程读 UI

            //InitModbusTcpClient();

        }

        /// <summary>「偏移显示」页尺寸变了就重排图表面板</summary>
        private void tabPage1_SizeChanged(object sender, EventArgs e)
        {
            FitChartPanel();
        }

        /// <summary>
        /// 让图表面板铺满「偏移显示」页：宽高取较小值当正方形边长，面板 = 边长 × 边长。
        /// 空间一变（拖分栏、改行高）图表就等比缩放，四个方向都不会留白——
        /// 正方形只能取宽高里较小的那个，放大格子必须宽高一起给。
        /// </summary>
        private void FitChartPanel()
        {
            if (tabPage1 == null || tableLayoutPanel9 == null) return;
            int availW = tabPage1.ClientSize.Width - tabPage1.Padding.Horizontal;
            int availH = tabPage1.ClientSize.Height - tabPage1.Padding.Vertical;
            int side = Math.Min(availW, availH);
            if (side < 120) return;          //太小（还没布局完）就别动
            if (tableLayoutPanel9.Width != side) tableLayoutPanel9.Width = side;
            if (tableLayoutPanel9.Height != side) tableLayoutPanel9.Height = side;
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
                    _imgFolder = chosePathToolStripMenuItem.Text;   //同步给后台线程用的缓存
                }
                else if (kvp.Key == "判定半径")
                {
                    //半径在 ini 里存一份兜底；基准X/Y 和采样数量只以 job 为准，
                    //免得 ini 里的历史值（400/600）把 job 里正在用的 -5/-61 冲掉
                    tbRadius.Text = kvp.Value;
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

            //job 里的真实值读回界面（ini 里的值只是兜底），再统一写一次，
            //保证界面上看到的就是 job 正在用的值
            LoadSettingsFromJob();
            ApplySettings();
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
                        _lastResult = retValue == "True";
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

                        Sharedvar.CutPredImg(_imgFolder);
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
                        {
                            double ox, oy, oa;
                            if (TryParseXYA(retValue, out ox, out oy, out oa))
                            {
                                offsetScatter1.AddOffset(ox, oy, _lastResult);
                                //全量落 CSV：界面可以节流，数据一条都不能少
                                OffsetCsvLog.Write("current", ox, oy, oa);

                                int now = Environment.TickCount;
                                if (unchecked(now - _curUiTick) >= UiLogIntervalMs)
                                {
                                    _curUiTick = now;
                                    //saveFile:false —— 偏移值只进 dataoffset_日期.csv，不再往 Log.log 里灌
                                    userControl_Log1.LogMsg("current-XY:" + retValue, default, false);
                                }
                            }
                        }
                        break;
                    case "offset_XY":
                        {
                            double ax, ay, aa;
                            if (TryParseXYA(retValue, out ax, out ay, out aa))
                            {
                                offsetScatter1.AddAverage(ax, ay);
                                OffsetCsvLog.Write("offset", ax, ay, aa);

                                int now = Environment.TickCount;
                                if (unchecked(now - _offUiTick) >= UiLogIntervalMs)
                                {
                                    _offUiTick = now;
                                    userControl_Log1.LogMsg("offset-XY:" + retValue, Color.Green, false);
                                }
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
        }
        /// <summary>解析 out_XY / offset_XY：X、Y 必须有，角度（:Angle 后面）缺失时按 0 处理</summary>
        private static bool TryParseXYA(string s, out double x, out double y, out double a)
        {
            x = 0; y = 0; a = 0;
            if (string.IsNullOrEmpty(s)) return false;
            Match m = ReXYA.Match(s);
            if (!m.Success) return false;
            if (!TryD(m.Groups[1].Value, out x) || !TryD(m.Groups[2].Value, out y)) return false;
            TryD(m.Groups[3].Value, out a);   //角度可能是空串，解析失败就保持 0
            return true;
        }

        private static bool TryD(string s, out double v)
        {
            v = 0;
            double r;
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out r)) { v = r; return true; }
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, out r)) { v = r; return true; }
            return false;
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            BtnStarte(false);
            if (radioButton2.Checked)
            {
                try
                {
                    if (Sharedvar.IsFolderEmpty(_imgFolder))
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
                //原来这里会跳到 param1 页看日志，param1 的日志表格已删除，不再切页
                if (Sharedvar.IsFolderEmpty(_imgFolder))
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

        /// <summary>输入框失焦就提交：解析四个值 → 图表判定圆 + job 指定输出 + ini</summary>
        private void SettingBox_Leave(object sender, EventArgs e)
        {
            ApplySettings();
        }

        /// <summary>输入框里按回车也提交，不用非得点别处</summary>
        private void SettingBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;   //别让回车触发默认按钮
            ApplySettings();
        }

        /// <summary>
        /// 「设置」页四个参数统一提交：
        /// 判定半径 → 图表黄圈 + job 的「判断半径」；基准X/Y、采样数量 → job 对应的指定输出节点。
        /// job 没加载时只改界面，不报错。
        /// </summary>
        private void ApplySettings()
        {
            double radius = ParseBox(tbRadius, 10);
            double stdX = ParseBox(tbStdX, -5);
            double stdY = ParseBox(tbStdY, -61);
            int samples = (int)ParseBox(tbSamples, 5);

            if (offsetScatter1 != null) offsetScatter1.Tolerance = radius;   //界面黄圈

            if (workJobs != null)
            {
                //job 里「判断半径」「采样数量」是 Int 模式的指定输出，基准X/Y 是 String 模式，
                //写错属性不会报错但值进不去，所以按节点各自的模式分开写
                workJobs.SetOutputIntValue("判断半径", (int)Math.Round(radius));
                workJobs.SetOutputValue("StandardX", stdX.ToString("0.###"));
                workJobs.SetOutputValue("StandardY", stdY.ToString("0.###"));
                workJobs.SetOutputIntValue("采样数量", samples);
            }

            if (string.IsNullOrEmpty(comboBox1.Text)) return;
            Sharedvar.SaveParams("判定半径", radius.ToString("0"), comboBox1.Text);
        }

        /// <summary>job 加载后把四个指定输出的真实值读回界面</summary>
        private void LoadSettingsFromJob()
        {
            if (workJobs == null) return;
            FillBox(tbRadius, workJobs.GetOutputIntValue("判断半径"));
            FillBox(tbStdX, workJobs.GetOutputValue("StandardX"));
            FillBox(tbStdY, workJobs.GetOutputValue("StandardY"));
            FillBox(tbSamples, workJobs.GetOutputIntValue("采样数量"));
        }

        //参数类型写成完全限定：文件头同时 using 了 System.Windows.Controls 和 System.Windows.Forms，
        //裸写 TextBox 会有歧义，编译不过
        private static void FillBox(System.Windows.Forms.TextBox box, string value)
        {
            if (box == null || string.IsNullOrEmpty(value)) return;
            box.Text = value.Trim();
        }

        /// <summary>输入框取数：空或非法就返回默认值，不让界面卡在奇怪状态</summary>
        private static double ParseBox(System.Windows.Forms.TextBox box, double fallback)
        {
            if (box == null) return fallback;
            double v;
            if (!double.TryParse(box.Text.Trim(), out v)) return fallback;
            return v;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.label2.Text = "0";
            this.label4.Text = "0";
            this.label6.Text = "0";
            offsetScatter1.ClearAll();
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
            OffsetCsvLog.Close();   //先把 CSV 缓冲落盘，别丢最后不到 30 行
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
                    if (Sharedvar.IsFolderEmpty(_imgFolder))
                    {
                        _StartTimerFilder = false;
                        startime = Sharedvar.GetTime();
                        workJobs.StartWorkOnce();
                    }
                    Thread.Sleep(200);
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
                    _imgFolder = folder;   //同步给后台线程用的缓存
                    userControl_Log1.LogMsg($"设置路径： {folder}");
                    Sharedvar.SaveParams("ImagePath", folder, comboBox1.Text);
                }
            }

        }


    }
}
