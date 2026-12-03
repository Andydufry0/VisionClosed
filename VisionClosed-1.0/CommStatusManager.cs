using System;
using System.Drawing;
using System.Windows.Forms;
using CommTool.Controls;

namespace VisionClosed
{
    /// <summary>
    /// 通讯状态管理器：管理相机和机器人的通讯状态灯显示。
    /// 职责：监听通讯状态变化、聚合状态、更新UI标签颜色。
    /// </summary>
    internal class CommStatusManager
    {
        private readonly Label _cameraLabel;
        private readonly Label _robotLabel;

        public CommStatusManager(Label cameraLabel, Label robotLabel)
        {
            _cameraLabel = cameraLabel;
            _robotLabel = robotLabel;
        }

        /// <summary>
        /// 绑定到通讯注册表，监听状态变化事件。
        /// </summary>
        public void Bind()
        {
            CommTool.Services.CommRegistry.OnSenderChanged -= OnSenderChanged;
            CommTool.Services.CommRegistry.OnSenderChanged += OnSenderChanged;
            CommTool.Services.CommRegistry.OnStatusChanged -= OnStatusChanged;
            CommTool.Services.CommRegistry.OnStatusChanged += OnStatusChanged;
            UpdateLabels();
        }

        /// <summary>
        /// 解绑事件监听。
        /// </summary>
        public void Unbind()
        {
            CommTool.Services.CommRegistry.OnSenderChanged -= OnSenderChanged;
            CommTool.Services.CommRegistry.OnStatusChanged -= OnStatusChanged;
        }

        private void OnSenderChanged(string name, bool registered)
        {
            RefreshStatus();
        }

        private void OnStatusChanged()
        {
            RefreshStatus();
        }

        private void RefreshStatus()
        {
            if (_cameraLabel.InvokeRequired)
            {
                _cameraLabel.BeginInvoke(new Action(UpdateLabels));
                return;
            }
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            // 相机 = 连进来的 TCP 服务器页；机器人 = 连出去的 TCP 客户端页。
            // 一一对应，不再按前缀混并（此前相机灯混入了机器人客户端状态、机器人灯错看 Modbus 页）。
            var states = CommTool.Services.CommRegistry.Statuses;
            var cam = StatusNavList.CommStatus.Stopped;
            var robot = StatusNavList.CommStatus.Stopped;
            for (int i = 0; i < states.Length; i++)
            {
                string name = states[i].Key;
                var s = ToNavStatus(states[i].Value);
                if (name == "TcpServerPage") cam = MergeStatus(cam, s);
                else if (name == "TcpClientPage") robot = MergeStatus(robot, s);
            }
            SetStatusColor(_cameraLabel, cam);
            SetStatusColor(_robotLabel, robot);
        }

        private static StatusNavList.CommStatus ToNavStatus(CommTool.Services.CommState s)
        {
            switch (s)
            {
                case CommTool.Services.CommState.Running: return StatusNavList.CommStatus.Running;
                case CommTool.Services.CommState.Connected: return StatusNavList.CommStatus.Connected;
                case CommTool.Services.CommState.Error: return StatusNavList.CommStatus.Error;
                default: return StatusNavList.CommStatus.Stopped;
            }
        }

        private static StatusNavList.CommStatus MergeStatus(StatusNavList.CommStatus a, StatusNavList.CommStatus b)
        {
            if (a == StatusNavList.CommStatus.Error || b == StatusNavList.CommStatus.Error) return StatusNavList.CommStatus.Error;
            if (a == StatusNavList.CommStatus.Running || b == StatusNavList.CommStatus.Running) return StatusNavList.CommStatus.Running;
            if (a == StatusNavList.CommStatus.Connected || b == StatusNavList.CommStatus.Connected) return StatusNavList.CommStatus.Connected;
            return StatusNavList.CommStatus.Stopped;
        }

        private static void SetStatusColor(Label lbl, StatusNavList.CommStatus status)
        {
            Color c = StatusNavList.StatusColor(status);
            if (lbl.BackColor.ToArgb() != c.ToArgb()) lbl.BackColor = c;
            // 阈值压到 125：中间灰（未连接/停止）配白字看不清，改配深字
            Color fg = (c.R * 299 + c.G * 587 + c.B * 114) / 1000 >= 125
                ? Color.FromArgb(40, 40, 40) : Color.White;
            if (lbl.ForeColor.ToArgb() != fg.ToArgb()) lbl.ForeColor = fg;
        }
    }
}
