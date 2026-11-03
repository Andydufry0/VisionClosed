using Microsoft.SqlServer.Server;
using Mvp.Csharp.Param.Params;
using Mvp.Csharp.Tools.SaveImage;
using Mvp.Csharp.Ui.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RRD_Vision._1._0
{
    public static class Sharedvar
    {
        public static string jobName;
        public static string PathConfig = "Data\\config.ini";
        //public static bool TCP_Switch = false;
        //public static string IP;
        //public static string Port;
        //public static Point2DF StanderPoint = new Point2DF();
        //public static Queue<Point2DF> _QueuePoints = new Queue<Point2DF>();
        //public static List<Point2DF> _points = new List<Point2DF>();



//-----信号----------------------------------------------------------------------------------------------------
        private static object _lockObj = new object();
        public static event Action<string, string, string> OnSendSignal;
        public static void SendSignal(string name = null, string cmd = null, string data = null)
        {
            lock (_lockObj)
            {
                OnSendSignal?.Invoke(name, cmd, data);
            }
        }

        //---------------------------------------------------------------------------------------------------------
        //------时间-----------------------------------------------------------------------------------------------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long GetTime()
        {
            return Stopwatch.GetTimestamp();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long DiffMs(long startRawTick)
        {
            var delta = Stopwatch.GetTimestamp() - startRawTick;
            return delta * 1000L / Stopwatch.Frequency;
        }
        //---------------------------------------------------------------------------------------------------------
        public static bool IsFolderEmpty(string folderPath)
        {
            if (!Directory.Exists(folderPath))
                return true;
            // 只要找到任意一个文件，直接判定不为空
            return Directory.EnumerateFiles(folderPath, "*.*", SearchOption.TopDirectoryOnly).Any();
        }
        public static void ClearFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
                return;

            // 获取目录下所有一级文件
            foreach (var file in Directory.GetFiles(folderPath))
            {
                File.Delete(file);
            }
        }

        public static void CutPredImg(string sourceFolder)
        {
            if (!Directory.Exists(sourceFolder)) return;

            var parent = new DirectoryInfo(sourceFolder).Parent;
            if (parent == null) return;

            string target = Path.Combine(parent.FullName, "predImg");
            if (!Directory.Exists(target)) Directory.CreateDirectory(target);

            foreach (var file in Directory.GetFiles(sourceFolder))
            {
                try
                {
                    string dest = Path.Combine(target, Path.GetFileName(file));
                    if (!File.Exists(dest))
                    {
                        File.Move(file, dest);
                    }
                }
                catch { }
            }
        }




        public static void InitForm(Form form)
        {
            var workArea = Screen.PrimaryScreen.WorkingArea;
            //最大化/最小化状态下不能改 Size：Form 会把新尺寸当成「还原尺寸」一并改掉，
            //WindowState 标记和窗口实际状态就不同步了——点标题栏最大化会先还原一次。
            if (form.WindowState == FormWindowState.Normal)
                form.Size = new Size(workArea.Width * 2 / 3, workArea.Height * 2 / 3);
            form.StartPosition = FormStartPosition.CenterScreen;
        }
        public static int SaveParams(string key, string value, string jobName = null)
        {
            // 读取现有配置文件内容，不存在则为空数组
            var lines = File.Exists(Sharedvar.PathConfig) ? File.ReadAllLines(Sharedvar.PathConfig) : new string[0];
            var newLines = new List<string>(lines);

            if (key == "规格切换" || key == "LevelPassword1" || key == "LevelPassword2")
            {
                bool found = false;
                // 查找并更新已存在的规格切换条目
                for (int i = 0; i < newLines.Count; i++)
                {
                    string line = newLines[i].Trim();
                    if (line.StartsWith($"[{key}=") && line.EndsWith("]"))
                    {
                        newLines[i] = $"[{key}={value}]";
                        found = true;
                        break;
                    }
                }
                // 不存在则添加新条目
                if (!found)
                {
                    newLines.Add($"[{key}={value}]");
                }

                // 保存修改
                try { File.WriteAllLines(Sharedvar.PathConfig, newLines); return 0; }
                catch { return -1; }
            }

            // 查找目标job分组位置
            int jobStart = -1;
            int nextJob = lines.Length; // 记录当前job分组的结束位置

            // 遍历查找[jobName]分组
            for (int i = 0; i < lines.Length; i++)
            {
                string trimmedLine = lines[i].Trim();
                if (trimmedLine == $"[{jobName}]")
                {
                    jobStart = i; // 记录找到的job分组位置

                    // 查找下一个分组的位置，确定当前job分组的范围
                    for (int j = i + 1; j < lines.Length; j++)
                    {
                        string nextLine = lines[j].Trim();
                        if (nextLine.StartsWith("[") && nextLine.EndsWith("]"))
                        {
                            nextJob = j;
                            break;
                        }
                    }
                    break;
                }
            }

            // 如果job分组不存在，创建新的[jobName]分组
            if (jobStart == -1)
            {
                newLines.Add($"[{jobName}]"); // 添加新分组
                jobStart = newLines.Count - 1;         // 更新job分组起始位置
                nextJob = newLines.Count;              // 新分组的结束位置为当前列表末尾
            }

            // 在job分组内查找并处理键值对
            bool keyFound = false;
            for (int i = jobStart + 1; i < nextJob; i++)
            {
                // 找到对应键则更新值
                if (lines[i].TrimStart().StartsWith($"{key} ="))
                {
                    newLines[i] = $"{key} = {value}";
                    keyFound = true;
                    break;
                }
            }

            // 未找到键则在分组末尾添加新键值对
            if (!keyFound)
            {
                newLines.Insert(nextJob, $"{key} = {value}");
            }

            // 保存所有修改
            try
            {
                File.WriteAllLines(Sharedvar.PathConfig, newLines);
                return 0;
            }
            catch
            {
                return -1;
            }
        }
        public static string GetGlobalVar(string _filePath, string _name)
        {
            // 检查文件是否存在
            if (!File.Exists(_filePath))
            {
                return null; // 或抛出异常，根据实际需求处理
            }

            // 读取文件所有行
            string[] lines = File.ReadAllLines(_filePath);

            // 遍历每一行查找规格切换配置
            foreach (string line in lines)
            {
                // 去除行首尾空格
                string trimmedLine = line.Trim();

                // 检查是否是规格切换配置行
                if (trimmedLine.StartsWith($"[{_name}=") && trimmedLine.EndsWith("]"))
                {
                    // 提取等号和右括号之间的内容
                    int startIndex = $"[{_name}=".Length;
                    int endIndex = trimmedLine.Length - 1; // 减去最后的"]"

                    if (startIndex < endIndex)
                    {
                        return trimmedLine.Substring(startIndex, endIndex - startIndex);
                    }
                    else
                    {
                        return string.Empty; // 空值情况
                    }
                }
            }

            // 未找到规格切换配置
            return null;
        }

        public static Dictionary<string, string> ReadPathParams(string _jobName, string _pathConfig)
        {
            // 创建空字典用于返回结果
            var config = new Dictionary<string, string>();

            // 验证参数
            if (string.IsNullOrEmpty(_jobName))
                return config;

            if (_pathConfig == null)
            {
                _pathConfig = "./";
            }

            // 检查目录是否存在，不存在则创建
            string dir = Path.GetDirectoryName(_pathConfig);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // 如果文件不存在，创建空文件并返回空字典
            if (!File.Exists(_pathConfig))
            {
                using (File.Create(_pathConfig)) { } // 使用using确保文件流被释放
                return config;
            }

            // 读取文件所有行
            string[] lines = File.ReadAllLines(_pathConfig);

            // 标记是否找到目标job分组
            bool foundJob = false;
            // 标记是否已离开目标job分组
            bool exitedJob = false;

            foreach (var line in lines)
            {
                // 处理行前先trim，便于判断
                string trimmedLine = line.Trim();

                // 如果已经找到目标job分组且未离开
                if (foundJob && !exitedJob)
                {
                    // 遇到新的分组标记，表示已离开当前job分组
                    if (trimmedLine.StartsWith("[") && trimmedLine.EndsWith("]"))
                    {
                        exitedJob = true;
                        break; // 跳出循环，无需继续处理
                    }

                    // 处理键值对
                    var parts = line.Split(new[] { '=' }, 2);
                    if (parts.Length == 2)
                    {
                        string key = parts[0].Trim();
                        string value = parts[1].Trim();
                        // 避免重复键，如果有重复，后面的会覆盖前面的
                        if (config.ContainsKey(key))
                            config[key] = value;
                        else
                            config.Add(key, value);
                    }
                }
                // 查找目标job分组
                else if (trimmedLine == $"[{_jobName}]")
                {
                    foundJob = true;
                }
            }

            // 如果没找到目标job分组，返回空字典
            return foundJob ? config : new Dictionary<string, string>();
        }

        public static List<string> GetJobFiles(string dir)
        {
            List<string> list = new List<string>();
            if (!Directory.Exists(dir)) return list;

            foreach (var f in Directory.GetFiles(dir, "*.job"))
                list.Add(Path.GetFileName(f));

            return list;
        }


        //---------------------------------------------------------------------------------------------------------
        //----VisionClosed----//
        //public static Point2DF GetOffSetPoint(double _x, double _y, int _pointnums=20, bool useSliding = false)
        //{
        //    Point2DF newPoint = new Point2DF((float)_x, (float)_y);
        //    if (useSliding)
        //    {
        //        Sharedvar._QueuePoints.Enqueue(newPoint);
        //        if (Sharedvar._QueuePoints.Count > _pointnums)
        //            Sharedvar._QueuePoints.Dequeue();

        //        if (Sharedvar._QueuePoints.Count == _pointnums)
        //        {
        //            var snapshot = Sharedvar._QueuePoints.ToList();
        //            return PointAverage(snapshot, Sharedvar.StanderPoint);
        //        }
        //    }
        //    else
        //    {
        //        Sharedvar._points.Add(newPoint);
        //        if (Sharedvar._points.Count >= _pointnums)
        //        {
        //            var result = PointAverage(Sharedvar._points, Sharedvar.StanderPoint);
        //            Sharedvar._points.Clear();
        //            return result;
        //        }
        //    }
        //    return new Point2DF(0, 0);
        //}

        //public static Point2DF PointAverage(List<Point2DF> points, Point2DF fixedReference, int removePercent = 30)
        //{
        //    if (points == null || points.Count < 2)
        //        return new Point2DF(0, 0);

        //    var sorted = points
        //        .Select(p => new { Point = p, Dist = (p.X - fixedReference.X) * (p.X - fixedReference.X) + (p.Y - fixedReference.Y) * (p.Y - fixedReference.Y) })
        //        .OrderBy(item => item.Dist)
        //        .Select(item => item.Point)
        //        .ToList();

        //    int keepCount = (int)(sorted.Count * (100.0 - removePercent) / 100.0);
        //    if (keepCount < 2) keepCount = 2;
        //    if (keepCount > sorted.Count) keepCount = sorted.Count;

        //    double sumX = 0, sumY = 0;
        //    for (int i = 0; i < keepCount; i++)
        //    {
        //        sumX += sorted[i].X- fixedReference.X;
        //        sumY += sorted[i].Y- fixedReference.Y;
        //    }
        //    return new Point2DF((float)(sumX / keepCount), (float)(sumY / keepCount));
        //}


    }

}
