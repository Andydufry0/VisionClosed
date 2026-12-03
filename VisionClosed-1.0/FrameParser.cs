using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace VisionClosed
{
    /// <summary>
    /// 报文解析辅助方法：全角归一化、数字提取、可见字符转换、段数降级。
    /// 从 MainForm 拆出，减少主文件体积。
    /// </summary>
    internal static class FrameParser
    {
        /// <summary>匹配数字的正则（编译缓存）</summary>
        private static readonly Regex NumRx = new Regex(@"[-+]?\d*\.?\d+", RegexOptions.Compiled);

        /// <summary>全角标点归一化为半角</summary>
        public static string Normalize(string line)
            => line.Replace('，', ',').Replace('；', ';').Replace('：', ':')
                   .Replace('＝', '=').Replace('（', '(').Replace('）', ')');

        /// <summary>从字符串中提取所有数字（正则兜底）</summary>
        public static string[] Numbers(string s)
        {
            var mc = NumRx.Matches(s);
            var arr = new string[mc.Count];
            for (int i = 0; i < mc.Count; i++) arr[i] = mc[i].Value;
            return arr;
        }

        /// <summary>把字符串里的控制字符转成可见形式（日志用）</summary>
        public static string ToVisible(string s)
        {
            var sb = new System.Text.StringBuilder(s.Length + 8);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '\r') sb.Append("\\r");
                else if (c == '\n') sb.Append("\\n");
                else if (c == '\t') sb.Append("\\t");
                else if (c < 32 || c == 127) sb.Append("<0x").Append(((int)c).ToString("X2")).Append('>');
                else sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>把字符串里的空白字符转成可见形式（日志用）</summary>
        public static string ToText(string s)
        {
            if (s == null) return "";
            return s.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t")
                    .Replace(" ", "（空格）");
        }

        /// <summary>
        /// 根据数字个数构建 VisionFrame，支持段数降级：
        /// 7个 = X1,Y1,A1,X2,Y2,A2,标志；6个 = 缺标志；5个 = 少一个角度；
        /// 4个 = 两组XY；3个 = 只有点位1+角度；2个 = 只有点位1。
        /// </summary>
        public static VisionFrame BuildVisionFrame(List<double> values)
        {
            VisionFrame f = new VisionFrame();
            int n = values.Count;
            
            if (n < 2) return f;
            
            f.X1 = (float)values[0];
            f.Y1 = (float)values[1];

            if (n >= 7)
            {
                f.A1 = (float)values[2];
                f.X2 = (float)values[3];
                f.Y2 = (float)values[4];
                f.A2 = (float)values[5];
                f.Flag = (int)Math.Round(values[6]);
                f.HasPoint2 = true;
            }
            else if (n == 6)
            {
                f.A1 = (float)values[2];
                f.X2 = (float)values[3];
                f.Y2 = (float)values[4];
                f.A2 = (float)values[5];
                f.Flag = 0;
                f.HasPoint2 = true;
            }
            else if (n == 5)
            {
                f.A1 = (float)values[2];
                f.X2 = (float)values[3];
                f.Y2 = (float)values[4];
                f.Flag = 0;
                f.HasPoint2 = true;
            }
            else if (n == 4)
            {
                f.X2 = (float)values[2];
                f.Y2 = (float)values[3];
                f.Flag = 0;
                f.HasPoint2 = true;
            }
            else if (n == 3)
            {
                f.A1 = (float)values[2];
                f.Flag = 0;
            }
            else
            {
                f.Flag = 0;
            }

            return f;
        }
    }
}
