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
