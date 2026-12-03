using System;
using System.Globalization;
using System.Windows.Forms;

namespace VisionClosed
{
    /// <summary>
    /// 补偿下发器：判断是否需要下发、格式化报文、通过 TCP 客户端发给机械手臂。
    /// 职责单一：只负责「发不发」和「怎么发」，不管补偿值怎么算。
    /// </summary>
    internal class CompDispatcher
    {
        private const int SendFailLogIntervalMs = 2000;

        private readonly PointPanel[] _pts;
        private readonly double[] _lastAngComp;
        private readonly UserControl_Log _txtLog;
        private int _lastSendFailLogTick;
        private bool _robotHintShown;

        /// <summary>下发小数位（公共参数，两路共用）</summary>
        public int Decimals { get; set; } = 3;

        /// <summary>下发结束符（公共参数，两路共用）</summary>
        public string Ender { get; set; } = ";";

        public CompDispatcher(PointPanel[] pts, double[] lastAngComp, UserControl_Log txtLog)
        {
            _pts = pts;
            _lastAngComp = lastAngComp;
            _txtLog = txtLog;
        }

        /// <summary>
        /// 判断本路是否需要下发补偿：攒够了、没被全越限抑制、没落死区、并且本路「发送补偿值」是勾上的。
        /// 不满足就发 0（等于这一路原地不动），不影响另一路。
        /// </summary>
        public bool NeedComp(int i, bool ready)
        {
            if (!ready) return false;
            OffsetFilter flt = _pts[i].Filter;
            if (flt.LastSuppressed) return false;
            if (flt.LastInDeadband) return false;
            return _pts[i].SendEnabled;
        }

        /// <summary>
        /// 下发补偿报文：X1,Y1,角度1,X2,Y2,角度2 + 结束符。
        /// 需要补偿的点位发补偿值；不需要的点位整段发 0,0,0。
        /// </summary>
        public bool Send(Point2Df c0, bool need0, Point2Df c1, bool need1)
        {
            var sender = RobotSender();
            if (sender == null)
            {
                if (!_robotHintShown)
                {
                    _robotHintShown = true;
                    if (_txtLog != null && _txtLog.IsHandleCreated)
                        _txtLog.LogMsg("补偿未下发：机械手臂通道（TCP客户端）未连接，请打开通讯设置连接 TCP客户端",
                                       System.Drawing.Color.Red, false);
                }
                return false;
            }
            _robotHintShown = false;

            string ender = ParseFormat.Decode(Ender);
            string seg0 = need0 ? Format(c0.X) + "," + Format(c0.Y) + "," + AngleSeg(0) : "0,0,0";
            string seg1 = need1 ? Format(c1.X) + "," + Format(c1.Y) + "," + AngleSeg(1) : "0,0,0";
            string payload = seg0 + "," + seg1 + ender;

            if (!sender.SendString(payload))
            {
                if (_txtLog != null && _txtLog.IsHandleCreated &&
                    Environment.TickCount - _lastSendFailLogTick >= SendFailLogIntervalMs)
                {
                    _lastSendFailLogTick = Environment.TickCount;
                    _txtLog.LogMsg("发送补偿失败：" + payload, System.Drawing.Color.Red, false);
                }
                return false;
            }

            if (_txtLog != null && _txtLog.IsHandleCreated)
                _txtLog.LogMsg("发送补偿：" + payload, saveFile: false);
            return true;
        }

        /// <summary>
        /// 下发报文本点位的角度位：勾了「发送角度补偿」且角度通道有可用输出时发算出的角度补偿值，
        /// 否则发 0。角度通道整批被剔除、落角度死区、或 Reset 后无值时都不发角度。
        /// </summary>
        private string AngleSeg(int i)
        {
            if (!_pts[i].SendAngleEnabled) return "0";
            OffsetFilter flt = _pts[i].Filter;
            if (!flt.LastAngleValid || flt.LastAngleSuppressed || flt.LastAngleInDeadband) return "0";
            return Format((float)_lastAngComp[i]);
        }

        private string Format(float v) => v.ToString("F" + Decimals, CultureInfo.InvariantCulture);

        /// <summary>
        /// 机械手臂下发通道：必须是「TCP客户端」页连出来的那条。
        /// 按名字精确取发送器，不依赖注册顺序（ActiveSender 是第一个注册的，
        /// 两页都自启时是「TCP服务器」，会把补偿值广播回视觉软件，绝不能用）。
        /// </summary>
        private static CommTool.Services.CommSenderInfo RobotSender()
        {
            return CommTool.Services.CommRegistry.GetSender("TCP客户端");
        }

        /// <summary>
        /// 检查机械手臂下发通道是否可用（供外部调用，如参数变更时校验）
        /// </summary>
        public static bool IsRobotSenderAvailable()
        {
            return RobotSender() != null;
        }
    }
}
