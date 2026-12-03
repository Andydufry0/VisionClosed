using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace VisionClosed
{
    /// <summary>
    /// 菜单「参数设置 → 点位 1 / 点位 2」弹窗：一次性编辑一个点位（左右两边的图表）的全部参数。
    /// 界面在 PointSettingsForm.Designer.cs 里用设计器（拖拉拽）方式搭建：
    /// Form → tlpRoot（说明行 / 内容区 / 按钮行）→ 内容区套 4 个 GroupBox，每组内一块四列 TableLayout。
    /// 行高全部 AutoSize 随字体自适应；列宽/行高在 VS 设计器里直接拖调；说明文字走悬停提示不占版面。
    /// 只作用于这一个点位，另一路不受影响；点确定后写回 PointPanel 并由主窗体落盘。
    /// </summary>
    public partial class PointSettingsForm : Form
    {
        private readonly PointPanel _panel;

        public PointSettingsForm(PointPanel panel)
        {
            _panel = panel;
            InitializeComponent();

            //设计器里放不了动态内容：点位名、下拉选项、事件绑定都在这里补
            Text = _panel.PointName + " · 参数设置";
            lblIntro.Text = "下面只改 " + _panel.PointName + " 这一路；另一路（另一个点位）的参数互不影响。";
            cboMethod.Items.AddRange(CompMethodText.Names);
            cboDir.Items.AddRange(new object[] { "正向（发偏差）", "反向（发修正量）" });
            cboMethod.SelectedIndexChanged += delegate { UpdateMethodParamUi(); };
            btnOk.Click += delegate { ApplyToPanel(); };

            LoadValues();
        }

        /// <summary>打开前把当前生效的数值灌进输入框</summary>
        private void LoadValues()
        {
            txtRange.Text = _panel.DisplayRange.ToString("0.###");
            txtSamples.Text = _panel.Samples.ToString();

            txtBase.Text = _panel.BaseOffset.ToString("0.###");
            txtXlo.Text = _panel.XLower.ToString("0.###");
            txtXhi.Text = _panel.XUpper.ToString("0.###");
            txtYlo.Text = _panel.YLower.ToString("0.###");
            txtYhi.Text = _panel.YUpper.ToString("0.###");
            txtRejX.Text = _panel.Filter.RejectX.ToString("0.###");
            txtRejY.Text = _panel.Filter.RejectY.ToString("0.###");

            cboMethod.SelectedIndex = (int)_panel.Filter.Method;   //选择变化会触发 UpdateMethodParamUi

            chkSend.Checked = _panel.SendEnabled;
            txtDeadX.Text = _panel.Filter.DeadbandX.ToString("0.###");
            txtDeadY.Text = _panel.Filter.DeadbandY.ToString("0.###");
            txtGainX.Text = _panel.Filter.GainX.ToString("0.###");
            txtGainY.Text = _panel.Filter.GainY.ToString("0.###");
            txtOffX.Text = _panel.Filter.OffsetX.ToString("0.###");
            txtOffY.Text = _panel.Filter.OffsetY.ToString("0.###");
            txtMaxStep.Text = _panel.Filter.MaxStep.ToString("0.###");
            cboDir.SelectedIndex = _panel.Invert ? 1 : 0;

            chkAngle.Checked = _panel.SendAngleEnabled;
            txtAngDb.Text = _panel.Filter.AngleDeadband.ToString("0.###");
            txtAngGain.Text = _panel.Filter.AngleGain.ToString("0.###");
            txtAngOff.Text = _panel.Filter.AngleOffset.ToString("0.###");
            txtAngStep.Text = _panel.Filter.AngleMaxStep.ToString("0.###");
            txtAngRej.Text = _panel.Filter.AngleReject.ToString("0.###");
        }

        /// <summary>点确定：全部写回本点位；数值非法的项维持原值并提示</summary>
        private void ApplyToPanel()
        {
            double range, deadX, deadY, gx, gy, ox, oy, maxStep;
            int samples;

            if (!NumParse.TryBox(txtRange, out range))
            {
                Warn("显示范围", txtRange.Text); return;
            }
            if (!int.TryParse(txtSamples.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out samples))
            {
                Warn("采样数量", txtSamples.Text); return;
            }

            // 基准值与 X/Y 判定范围（按相机原始值）
            double baseOff, xlo, xhi, ylo, yhi;
            if (!NumParse.TryBox(txtBase, out baseOff))
            {
                Warn("基准值", txtBase.Text); return;
            }
            if (!NumParse.TryBox(txtXlo, out xlo) || !NumParse.TryBox(txtXhi, out xhi))
            {
                Warn("X 判定范围", txtXlo.Text + " ~ " + txtXhi.Text); return;
            }
            if (xlo >= xhi)
            {
                MessageBox.Show("X 判定范围的下限必须小于上限：\"" + xlo + " ~ " + xhi + "\"",
                                "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!NumParse.TryBox(txtYlo, out ylo) || !NumParse.TryBox(txtYhi, out yhi))
            {
                Warn("Y 判定范围", txtYlo.Text + " ~ " + txtYhi.Text); return;
            }
            if (ylo >= yhi)
            {
                MessageBox.Show("Y 判定范围的下限必须小于上限：\"" + ylo + " ~ " + yhi + "\"",
                                "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!NumParse.TryBox(txtDeadX, out deadX))
            {
                Warn("X 不补偿区", txtDeadX.Text); return;
            }
            if (!NumParse.TryBox(txtDeadY, out deadY))
            {
                Warn("Y 不补偿区", txtDeadY.Text); return;
            }
            if (!NumParse.TryBox(txtGainX, out gx))
            {
                Warn("补偿系数 X", txtGainX.Text); return;
            }
            if (!NumParse.TryBox(txtGainY, out gy))
            {
                Warn("补偿系数 Y", txtGainY.Text); return;
            }
            if (!NumParse.TryBox(txtOffX, out ox))
            {
                Warn("补偿值 X", txtOffX.Text); return;
            }
            if (!NumParse.TryBox(txtOffY, out oy))
            {
                Warn("补偿值 Y", txtOffY.Text); return;
            }
            if (!NumParse.TryBox(txtMaxStep, out maxStep))
            {
                Warn("单步限幅", txtMaxStep.Text); return;
            }

            // 偏移量拦截阈值：X、Y 各一个，0 = 该轴不拦截；负数没有物理意义，直接挡住
            double rejX, rejY;
            if (!NumParse.TryBox(txtRejX, out rejX))
            {
                Warn("拦截阈值 X", txtRejX.Text); return;
            }
            if (!NumParse.TryBox(txtRejY, out rejY))
            {
                Warn("拦截阈值 Y", txtRejY.Text); return;
            }
            if (rejX < 0 || rejY < 0)
            {
                MessageBox.Show("「拦截阈值」不能是负数：X=\"" + txtRejX.Text + "\"  Y=\"" + txtRejY.Text
                                + "\"\r\n填 0 表示该轴不拦截。",
                                "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 角度补偿通道：发送开关 + 角度自己的参数（含拦截阈值）
            double angDb, angGain, angOff, angStep, angRej;
            if (!NumParse.TryBox(txtAngDb, out angDb))
            {
                Warn("角度不补偿区", txtAngDb.Text); return;
            }
            if (!NumParse.TryBox(txtAngGain, out angGain))
            {
                Warn("角度系数", txtAngGain.Text); return;
            }
            if (!NumParse.TryBox(txtAngOff, out angOff))
            {
                Warn("角度偏置", txtAngOff.Text); return;
            }
            if (!NumParse.TryBox(txtAngStep, out angStep))
            {
                Warn("角度单步", txtAngStep.Text); return;
            }
            if (!NumParse.TryBox(txtAngRej, out angRej))
            {
                Warn("拦截阈值(角度)", txtAngRej.Text); return;
            }
            if (angRej < 0)
            {
                MessageBox.Show("「拦截阈值(角度)」不能是负数：\"" + txtAngRej.Text
                                + "\"\r\n填 0 表示角度不拦截。",
                                "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 补偿方法及其参数：一阶滞后用平滑系数、限幅平均用限幅半径，其余方法无参数
            var method = (CompMethod)cboMethod.SelectedIndex;
            double alpha = _panel.Filter.SmoothAlpha;
            double radius = _panel.Filter.LimitRadius;
            if (method == CompMethod.ExpSmoothing && !NumParse.TryBox(txtMethodParam, out alpha))
            {
                Warn("平滑系数", txtMethodParam.Text); return;
            }
            if (method == CompMethod.LimitAverage && !NumParse.TryBox(txtMethodParam, out radius))
            {
                Warn("限幅半径", txtMethodParam.Text); return;
            }
            _panel.ApplyDialogMethod(method, alpha, radius);

            _panel.ApplyDialogRange(baseOff, xlo, xhi, ylo, yhi);
            _panel.ApplyDialogParams(range, samples, chkSend.Checked,
                                     deadX, deadY, gx, gy, ox, oy, maxStep,
                                     cboDir.SelectedIndex == 1);
            _panel.ApplyDialogAngle(chkAngle.Checked, angDb, angGain, angOff, angStep, angRej);
            _panel.ApplyDialogReject(rejX, rejY);
            DialogResult = DialogResult.OK;
        }

        private void Warn(string name, string bad)
        {
            MessageBox.Show("「" + name + "」不是有效数字：\"" + bad + "\"\r\n请改成数值后再点确定。",
                            "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static readonly string[] MethodHints =
        {
            "本批均值与上批输出加权，越大越跟手",
            "剔越限点，跳变超限沿用前值",
            "X/Y 各去一个最大最小值再平均",
            "本批窗口全部点取平均，每批输出一次"
        };

        private static string MethodHint(CompMethod m)
        {
            int i = (int)m;
            return i >= 0 && i < MethodHints.Length ? MethodHints[i] : "";
        }

        /// <summary>方法切换后：参数行显示对应参数名/值（悬停提示说明含义），没参数的方法整行隐藏</summary>
        private void UpdateMethodParamUi()
        {
            var m = (CompMethod)Math.Max(0, cboMethod.SelectedIndex);
            tip.SetToolTip(cboMethod, MethodHint(m));

            bool showAlpha = m == CompMethod.ExpSmoothing;
            bool showRadius = m == CompMethod.LimitAverage;
            bool show = showAlpha || showRadius;

            lblMethodParam.Text = showAlpha ? "平滑系数" : showRadius ? "限幅半径" : "方法参数";
            lblMethodParam.Visible = show;
            txtMethodParam.Visible = show;
            txtMethodParam.Text = showAlpha ? _panel.Filter.SmoothAlpha.ToString("0.##")
                                 : showRadius ? _panel.Filter.LimitRadius.ToString("0.###") : "";
            tip.SetToolTip(txtMethodParam, showAlpha ? "0.1=很平滑反应慢，1=完全跟本批"
                              : showRadius ? "本批相邻跳变超过它的点按野值剔除" : "");
        }
    }
}
