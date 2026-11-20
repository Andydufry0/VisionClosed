using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace VisionClosed
{
    /// <summary>
    /// 数字解析统一入口：全部按 InvariantCulture 解析，拒绝 NaN / Infinity。
    /// 配置文件、参数弹窗、点位面板共用这一份，语义保持一致。
    /// </summary>
    public static class NumParse
    {
        /// <summary>解析字符串数字；null / 空串 / 非数字 / NaN / Infinity 都返回 false</summary>
        public static bool Try(string s, out double v)
        {
            v = 0;
            if (s == null) return false;
            return double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v)
                   && !double.IsNaN(v) && !double.IsInfinity(v);
        }

        /// <summary>解析输入框里的数字</summary>
        public static bool TryBox(TextBox box, out double v)
        {
            if (box == null) { v = 0; return false; }
            return Try(box.Text, out v);
        }

        /// <summary>从配置字典取一个数字，取不到 / 不是数字都返回 false</summary>
        public static bool FromDict(Dictionary<string, string> kv, string key, out double v)
        {
            v = 0;
            string s;
            return kv.TryGetValue(key, out s) && Try(s, out v);
        }
    }
}
