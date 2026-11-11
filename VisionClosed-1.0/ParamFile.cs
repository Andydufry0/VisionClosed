using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace VisionClosed
{
    /// <summary>
    /// 参数落盘，照 VisionClosed 的 Sharedvar.SaveParams / ReadPathParams 那套 ini 写法：
    /// 一个 section 里一堆 "key = value"，读的时候只认自己那个 section，
    /// 文件不存在就建，解析不了的行直接跳过，不让坏文件把程序卡死。
    /// </summary>
    public static class ParamFile
    {
        private const string Section = "[VisionClosed]";

        /// <summary>配置文件路径：exe 同目录 Data\config.ini</summary>
        public static readonly string Path = System.IO.Path.Combine(AppContext.BaseDirectory, "Data", "config.ini");

        /// <summary>读本程序的参数段，返回空字典表示没配过</summary>
        public static Dictionary<string, string> Load()
        {
            var kv = new Dictionary<string, string>();
            if (!File.Exists(Path)) return kv;

            bool inSection = false;
            string[] lines;
            try { lines = File.ReadAllLines(Path); }   //默认会识别并吃掉 BOM
            catch { return kv; }

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line[0] == ';' || line[0] == '#') continue;

                //遇到新 section 就退出自己的段
                if (line[0] == '[' && line[line.Length - 1] == ']')
                {
                    if (inSection) break;
                    inSection = line == Section;
                    continue;
                }
                if (!inSection) continue;

                int eq = line.IndexOf('=');
                if (eq <= 0) continue;

                string key = line.Substring(0, eq).Trim();
                string val = line.Substring(eq + 1).Trim();
                if (key.Length > 0) kv[key] = val;
            }
            return kv;
        }

        /// <summary>写本程序的参数段，其它段原样保留</summary>
        public static bool Save(IDictionary<string, string> kv)
        {
            try
            {
                string dir = System.IO.Path.GetDirectoryName(Path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

                var head = new List<string>();
                var tail = new List<string>();
                if (File.Exists(Path))
                {
                    //把别人的段留在原处，只替换自己这一段
                    string[] old = File.ReadAllLines(Path);
                    bool inSection = false, seen = false;
                    for (int i = 0; i < old.Length; i++)
                    {
                        string line = old[i].Trim();
                        bool isHeader = line.Length > 1 && line[0] == '[' && line[line.Length - 1] == ']';
                        if (isHeader)
                        {
                            if (line == Section) { inSection = true; seen = true; continue; }
                            inSection = false;
                        }
                        if (inSection) continue;
                        if (seen) tail.Add(old[i]);
                        else head.Add(old[i]);
                    }
                }

                var sb = new StringBuilder();
                for (int i = 0; i < head.Count; i++) sb.AppendLine(head[i]);
                if (head.Count > 0 && head[head.Count - 1].Trim().Length > 0) sb.AppendLine();

                sb.AppendLine(Section);
                foreach (var pair in kv) sb.AppendLine(pair.Key + " = " + pair.Value);
                sb.AppendLine();

                for (int i = 0; i < tail.Count; i++) sb.AppendLine(tail[i]);

                File.WriteAllText(Path, sb.ToString(), new UTF8Encoding(false));   //不带 BOM，免得下次读不到 section
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
