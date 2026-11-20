using System;
using System.Collections.Generic;

namespace VisionClosed
{
    /// <summary>
    /// 一帧报文怎么拆成 X/Y：X前缀 + X数值 + 分隔符 + Y前缀 + Y数值 + 后缀。
    /// 界面上的三个框（前缀 / 分隔符 / 后缀）全部在这里真实参与解析；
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

        /// <summary>四项都空 = 完全自动识别</summary>
        public bool IsAuto => XPrefix.Length == 0 && Sep.Length == 0 && YPrefix.Length == 0 && Suffix.Length == 0;

        /// <summary>后缀是纯换行符时，按行分帧已经处理过，不再二次拆帧</summary>
        public bool SuffixIsLineBreak =>
            Suffix.Length > 0 && Suffix.Trim('\r', '\n').Length == 0;

        /// <summary>
        /// 后缀可能落在数值中间（例如 "." 与小数点冲突），这类后缀只能当「帧尾」，
        /// 不能当帧间分隔符，否则 12.7 会被切成 12 和 7。
        /// </summary>
        private bool SuffixIsFragile =>
            Suffix.Length > 0 && (Suffix.IndexOf('.') >= 0 || char.IsDigit(Suffix[0]));

        /// <summary>
        /// 用配置的后缀把一行拆成一帧或多帧，并剥掉帧尾后缀。
        /// 严格模式只接受带后缀的完整帧（末尾残帧丢弃）；自动模式保留残帧交给兜底解析。
        /// 后缀为空 / 纯换行符时，整行就是一帧。
        /// </summary>
        public string[] SplitFrames(string line, bool strict)
        {
            if (string.IsNullOrWhiteSpace(line)) return Array.Empty<string>();
            if (Suffix.Length == 0 || SuffixIsLineBreak) return new[] { line };

            // "." 这类后缀只从行尾剥一次，避免把小数点当帧尾
            if (SuffixIsFragile)
            {
                string t = line.TrimEnd('\r', '\n');
                if (t.EndsWith(Suffix, StringComparison.Ordinal))
                    return new[] { t.Substring(0, t.Length - Suffix.Length) };
                return strict ? Array.Empty<string>() : new[] { line };
            }

            string[] raw = line.Split(new[] { Suffix }, StringSplitOptions.None);
            bool complete = line.TrimEnd('\r', '\n').EndsWith(Suffix, StringComparison.Ordinal);
            var frames = new List<string>();
            for (int i = 0; i < raw.Length; i++)
            {
                string s = raw[i].Trim('\r', '\n', ' ', '\t');
                if (s.Length == 0) continue;
                // 最后一段且行尾没有后缀 = 不完整帧
                if (strict && i == raw.Length - 1 && !complete) continue;
                frames.Add(s);
            }
            return frames.ToArray();
        }

        /// <summary>
        /// 按界面配置把一帧切成数字 token。
        /// strict=true 时：X前缀不匹配开头 / 没配分隔符 → 返回空数组（调用方据此判解析失败）。
        /// 前缀只从开头剥，绝不全文 Replace（前缀设成数字时全文替换会篡改 12.702 → 2.702）。
        /// </summary>
        public string[] Tokens(string frame, bool strict)
        {
            string s = frame;
            if (XPrefix.Length > 0)
            {
                // 防呆：前缀本身是数字类字符、而报文也以数字开头时，说明用户把前缀误填成了
                // 数值的一部分（例如前缀填 "1"、报文 "12.702,13.571"）。这时绝不剥离，
                // 否则 12.702 会被截成 2.702。严格模式直接判格式不符。
                bool numericPrefix = IsNumberStart(XPrefix[0]);
                bool frameStartsNumber = s.Length > 0 && IsNumberStart(s[0]);
                if (numericPrefix && frameStartsNumber)
                {
                    if (strict) return Array.Empty<string>();
                }
                else if (s.StartsWith(XPrefix, StringComparison.OrdinalIgnoreCase))
                    s = s.Substring(XPrefix.Length);
                else if (strict)
                    return Array.Empty<string>();
            }

            string[] parts;
            if (Sep.Length > 0)
                parts = s.Split(new[] { Sep }, StringSplitOptions.RemoveEmptyEntries);
            else if (strict)
                return Array.Empty<string>();   // 严格模式下没配分隔符 = 没配格式
            else
                parts = AutoTokens(s);

            // Y 前缀（预留，目前界面没有对应控件）从每个 token 开头剥
            if (YPrefix.Length > 0)
            {
                for (int i = 0; i < parts.Length; i++)
                {
                    string p = parts[i].Trim();
                    if (p.StartsWith(YPrefix, StringComparison.OrdinalIgnoreCase))
                        p = p.Substring(YPrefix.Length);
                    parts[i] = p.Trim();
                }
            }
            return parts;
        }

        private static bool IsNumberStart(char c) =>
            char.IsDigit(c) || c == '.' || c == '+' || c == '-';

        /// <summary>自动识别：按所有常见分隔符切</summary>
        public string[] AutoTokens(string line) =>
            line.Split(AutoSeps, StringSplitOptions.RemoveEmptyEntries);

        /// <summary>
        /// 把下拉框/配置文件里保存的「显示文本」还原成真实字符：
        /// 「（空格）」→ 空格，「\\r\\n」→ 回车换行，「（无）」→ 空。
        /// 弹窗和主窗体共用这一份，免得两边各写一套映射走偏。
        /// </summary>
        public static string Decode(string text)
        {
            if (text == null) return "";
            switch (text.Trim())
            {
                case "（无）":
                case "(无)":
                case "无":
                    return "";
                case "（空格）":
                case "(空格)":
                    return " ";
                case "（Tab）":
                case "(Tab)":
                    return "\t";
                case "\\r\\n":
                    return "\r\n";
                case "\\n":
                    return "\n";
                case "\\r":
                    return "\r";
                case "\\t":
                    return "\t";
                default:
                    return text;
            }
        }

        /// <summary>界面示例，一眼看出这套格式长什么样</summary>
        public string Sample()
        {
            if (IsAuto) return "自动：12.702,13.571 或 12.702 13.571";
            return "示例：" + XPrefix + "12.702" + Sep + YPrefix + "13.571" + Suffix;
        }
    }
}
