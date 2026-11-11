using System;

namespace VisionClosed
{
    /// <summary>
    /// 一行报文怎么拆成 X/Y：X 前缀 + 分隔符 + Y 前缀 + 后缀，四项全空 = 自动识别。
    /// 解析只在 UI 侧做，通讯类库只负责把原始字节送到这里。
    /// </summary>
    public sealed class ParseFormat
    {
        // 自动模式的分隔符：逗号/分号/空格/Tab/冒号/等号/括号，以及 X Y 标签
        private static readonly char[] AutoSeps =
        { ',', ';', ' ', '\t', ':', '=', '(', ')', '[', ']', 'X', 'x', 'Y', 'y' };

        public string XPrefix = "";
        public string Sep = "";
        public string YPrefix = "";
        public string Suffix = "";

        /// <summary>四项都空 = 自动识别</summary>
        public bool IsAuto => XPrefix.Length == 0 && Sep.Length == 0 && YPrefix.Length == 0 && Suffix.Length == 0;

        /// <summary>按当前格式把一行切成数字 token</summary>
        public string[] Tokens(string line)
        {
            string s = Strip(line);
            return Sep.Length > 0
                ? s.Split(new[] { Sep }, StringSplitOptions.RemoveEmptyEntries)
                : AutoTokens(s);
        }

        /// <summary>配置切不动时的兜底：自动识别所有常见分隔符</summary>
        public string[] AutoTokens(string line) => Strip(line).Split(AutoSeps, StringSplitOptions.RemoveEmptyEntries);

        /// <summary>
        /// 去前缀 + 去行尾结束符。
        /// Suffix 只能从尾部剥，不能全文 Replace：
        /// 用户把结束符设成 "." 时，全文替换会把 12.702 变成 12702。
        /// \r\n 已在按行切分时处理掉，这里不再管控制字符。
        /// </summary>
        private string Strip(string line)
        {
            string s = line;
            if (XPrefix.Length > 0) s = s.Replace(XPrefix, "", StringComparison.OrdinalIgnoreCase);
            if (YPrefix.Length > 0) s = s.Replace(YPrefix, "", StringComparison.OrdinalIgnoreCase);

            string suf = Suffix.Trim('\r', '\n');
            if (suf.Length > 0)
            {
                int end = s.Length;
                while (end > 0 && suf.IndexOf(s[end - 1]) >= 0) end--;
                s = s.Substring(0, end);
            }
            return s;
        }

        /// <summary>界面示例，一眼看出这套格式长什么样</summary>
        public string Sample()
        {
            if (IsAuto) return "自动：12.702,13.571 或 12.702 13.571";
            return "示例：" + XPrefix + "12.702" + Sep + YPrefix + "13.571" + Suffix;
        }
    }
}
