using System;

namespace VisionClosed
{
    /// <summary>
    /// 一帧视觉报文：两个点位各一组 X / Y / 角度，外加一个作用于整帧的标志。
    /// 报文格式：X1,Y1,A1,X2,Y2,A2,标志
    /// 标志：1 = OK，2 = NG，3 = 无值（无产品）。0 表示报文没带标志（老格式兼容）。
    /// </summary>
    public struct VisionFrame
    {
        public float X1, Y1, A1;
        public float X2, Y2, A2;

        /// <summary>整帧判定标志：1=OK 2=NG 3=无产品 0=报文未带</summary>
        public int Flag;

        /// <summary>报文里有没有第二个点位的数据</summary>
        public bool HasPoint2;

        /// <summary>无产品：整帧丢弃，两路都不进窗口、不计数</summary>
        public bool NoProduct { get { return Flag == 3; } }

        /// <summary>报文带了有效判定</summary>
        public bool HasFlag { get { return Flag == 1 || Flag == 2; } }
    }
}
