using Mvp.Csharp.Core;
using Mvp.Csharp.Core.Base;
using Mvp.Csharp.Tools.ConditionDetection;
using Mvp.Csharp.Tools.DataCode;
using Mvp.Csharp.Tools.DeepLearningOCR;
using Mvp.Csharp.Tools.FindCircle;
using Mvp.Csharp.Tools.ImageRGBtoGray;
using Mvp.Csharp.Tools.ImageSource;
using Mvp.Csharp.Tools.OutputValue;
using Mvp.Csharp.Tools.PatternMatch;
using Mvp.Csharp.Tools.ProcedureOutput;
using Mvp.Csharp.Tools.RingOpen;
using Mvp.Csharp.Tools.ShowResult;
using Mvp.Csharp.Tools.Statistics;
using Mvp.Csharp.Ui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace RRD_Vision._1._0
{
    public class WorkJobs
    {
        public MvpProject project = null;
        public MvpModule block = null;
        public ProcedureOutputTool mainTool = null;
        private int Index = 0;
        private MvpImageView mainview;
        ShowResultTool resultTool;
        


        public void InitMvpProject(MvpImageView _view, string _jobPath, int _index = 0)
        {
            mainview = _view;
            if (project != null)
            {
                if (project.IsRunning)
                {
                    project.StopAsync();
                }
            }
            if (_jobPath == null) return;

            Index = _index;
            project = null;
            block = null;

            try
            {
                project = MvpProject.Open(_jobPath);
                project.OnStoped += OnStopedComplated;
                if (project.SubModuleNames.Count == 0) return;
                block = MvpProject.Project[project.SubModuleNames[0]];
                block.OnRunResulted += OnRunResulted;//注册流程回调

                mainTool = MvpProject.Project.GetProcedureOutputTool("主流程1").As<ProcedureOutputTool>();
                resultTool = MvpProject.Project["主流程1.结果显示"].As<ShowResultTool>();
                mainview.BindModule(resultTool.ModuleId);

            }
            catch (Exception ex)
            {
                Sharedvar.SendSignal("WorkThread", "Error", ex.Message);
            }

        }

        public void SetParams(string str_0, string str_1)
        {
            var outputTool_1 = MvpProject.Project["主流程1.StandardX"].As<OutputValueTool>();
            var outputTool_2 = MvpProject.Project["主流程1.StandardY"].As<OutputValueTool>();

            outputTool_1.Input.InputValueByStr = str_0;
            outputTool_2.Input.InputValueByStr = str_1;
        }

        /// <summary>
        /// 写「指定输出」节点（OutputValue，String 模式）的值：StandardX / StandardY。
        /// 「判断半径」「采样数量」在 job 里是 Int 模式，走 SetOutputIntValue，写错属性不会报错、值也进不去。
        /// </summary>
        public void SetOutputValue(string nodeName, string value)
        {
            var tool = GetOutputTool(nodeName);
            if (tool == null) return;

            try
            {
                tool.Input.InputValueByStr = value;
            }
            catch (Exception ex)
            {
                Sharedvar.SendSignal("WorkThread", "Error", "设置「" + nodeName + "」失败：" + ex.Message);
            }
        }

        /// <summary>写 Int 模式的「指定输出」节点：判断半径 / 采样数量</summary>
        public void SetOutputIntValue(string nodeName, int value)
        {
            var tool = GetOutputTool(nodeName);
            if (tool == null) return;

            try
            {
                tool.Input.InputValueByInt = value;
            }
            catch (Exception ex)
            {
                Sharedvar.SendSignal("WorkThread", "Error", "设置「" + nodeName + "」失败：" + ex.Message);
            }
        }

        /// <summary>读 String 模式节点的当前值，启动时用它把 job 里的真实值填到设置页</summary>
        public string GetOutputValue(string nodeName)
        {
            var tool = GetOutputTool(nodeName);
            if (tool == null) return null;

            try
            {
                return tool.Input.InputValueByStr;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>读 Int 模式节点的当前值；节点模式不是 Int 时返回 null，界面保留原值不覆盖</summary>
        public string GetOutputIntValue(string nodeName)
        {
            var tool = GetOutputTool(nodeName);
            if (tool == null) return null;

            try
            {
                return tool.Input.InputValueByInt.ToString();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>按节点名取「指定输出」算子，取不到就报一次错、返回 null</summary>
        private OutputValueTool GetOutputTool(string nodeName)
        {
            if (project == null) return null;

            try
            {
                var tool = MvpProject.Project["主流程1." + nodeName].As<OutputValueTool>();
                if (tool == null)
                    Sharedvar.SendSignal("WorkThread", "Error", "job 里没有「" + nodeName + "」输出值节点");
                return tool;
            }
            catch (Exception ex)
            {
                Sharedvar.SendSignal("WorkThread", "Error", "找不到「" + nodeName + "」：" + ex.Message);
                return null;
            }
        }

        private void OnStopedComplated(object sender)
        {
            Sharedvar.SendSignal("WorkThread", "Stop");
        }

        public void StartWorkOnce()
        {
            //var Imgscr = MvpProject.Project["主流程1.图像源1"].As<ImageSourceTool>();
            //Imgscr.Input.
            project.RunOnceAsync();
        }
        public void StartWorkContinuous()
        {
            project.RunAsync();
        }
        public void StopWork()
        {
            project.StopAsync();
        }

        private void OnRunResulted(MvpModule moduleSender)
        {
            try
            {
                bool result = mainTool.Output.GetOutputBool("out_result");                
                Sharedvar.SendSignal("WorkThread", "Over", result.ToString());

                var _offsetAveragePoint = mainTool.Output.GetOutputPoint("out_offsetAveragePoint");
                var _offsetPoint = mainTool.Output.GetOutputPoint("out_offsetPoint");
                var _outAngle = mainTool.Output.GetOutputString("out_angle");
                var _offsetAngle = mainTool.Output.GetOutputString("out_offsetAngle");

                Sharedvar.SendSignal("WorkThread", "out_XY", $"(X={_offsetPoint.X:F3}, Y={_offsetPoint.Y:F3}):Angle{_outAngle}");
                if (_offsetAveragePoint.X != 0|| _offsetAveragePoint.Y != 0) 
                {
                    Sharedvar.SendSignal("WorkThread", "offset_XY", $"[X={_offsetAveragePoint.X:F3}, Y={_offsetAveragePoint.Y:F3}]:Angle{_offsetAngle}");
                }

            }
            catch (Exception ex)
            {
                Sharedvar.SendSignal("WorkThread", "Error", ex.Message);
            }
        }

        public void CleanUp()
        {
            if (project != null)
            {
                try
                {
                    MvpProject.Project.Save();
                    MvpProject.Close();
                    project.OnStoped -= OnStopedComplated;
                }
                catch (Exception ex)
                {
                    Sharedvar.SendSignal("WorkThread", "Error", ex.Message);
                }

            }
            if (block != null)
            {
                block.OnRunResulted -= OnRunResulted;
            }

            // 释放工具和项目引用
            mainTool = null;
            block = null;
            if (project != null)
            {
                project = null;
            }

        }


    }
}
