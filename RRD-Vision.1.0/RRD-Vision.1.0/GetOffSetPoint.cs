using Mvp.Csharp.Param.Params;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RRD_Vision._1._0
{
    public class GetOffSetPoint
    {
        // ========== 滑动窗口模式 队列一一对应 ==========
        public  Queue<Point2DF> _qXY = new Queue<Point2DF>();
        public  Queue<float> _qAng = new Queue<float>();

        // ========== 批量采集模式 List一一对应 ==========
        public  List<Point2DF> _lstXY = new List<Point2DF>();
        public  List<float> _lstAng = new List<float>();

        public  float _angle;
        public  int RemovePercent = 30;

        public  Point2DF GetOffSet(Point2DF _pt, float _angle, Point2DF _std_pt, int _pointnums = 20, bool useSliding = false)
        {
            if (useSliding)
            {
                _qXY.Enqueue(_pt);
                _qAng.Enqueue(_angle);

                if (_qXY.Count > _pointnums)
                {
                    _qXY.Dequeue();
                    _qAng.Dequeue();
                }

                if (_qXY.Count == _pointnums)
                {
                    List<Point2DF> xyList = _qXY.ToList();
                    List<float> angList = _qAng.ToList();
                    return CalcAverage(xyList, angList, _std_pt, RemovePercent);
                }
            }
            else
            {
                _lstXY.Add(_pt);
                _lstAng.Add(_angle);

                if (_lstXY.Count >= _pointnums)
                {
                    Point2DF ret = CalcAverage(_lstXY, _lstAng, _std_pt, RemovePercent);
                    _lstXY.Clear();
                    _lstAng.Clear();
                    return ret;
                }
            }

            _angle = 0f;
            return new Point2DF(0f, 0f);
        }

        private Point2DF CalcAverage(List<Point2DF> xyList, List<float> angList, Point2DF std_pt, int removePercent)
        {
            int count = xyList.Count;
            if (count < 2)
            {
                _angle = 0f;
                return new Point2DF(0f, 0f);
            }

            List<int> indexList = new List<int>();
            for (int i = 0; i < count; i++)
            {
                indexList.Add(i);
            }

            indexList.Sort((idxA, idxB) =>
            {
                Point2DF a = xyList[idxA];
                Point2DF b = xyList[idxB];

                double dx1 = a.X - std_pt.X;
                double dy1 = a.Y - std_pt.Y;
                double distA = dx1 * dx1 + dy1 * dy1;

                double dx2 = b.X - std_pt.X;
                double dy2 = b.Y - std_pt.Y;
                double distB = dx2 * dx2 + dy2 * dy2;

                return distA.CompareTo(distB);
            });

            int keepCount = (int)(count * (100.0 - removePercent) / 100.0);
            if (keepCount < 2) keepCount = 2;
            if (keepCount > count) keepCount = count;

            double sumOffsetX = 0.0;
            double sumOffsetY = 0.0;
            float sumAngleVal = 0f;

            for (int i = 0; i < keepCount; i++)
            {
                int realIdx = indexList[i];
                Point2DF p = xyList[realIdx];
                float angVal = angList[realIdx];

                sumOffsetX += p.X - std_pt.X;
                sumOffsetY += p.Y - std_pt.Y;
                sumAngleVal += angVal;
            }

            float avgOffX = (float)(sumOffsetX / keepCount);
            float avgOffY = (float)(sumOffsetY / keepCount);
            _angle = sumAngleVal / (float)keepCount;

            return new Point2DF(avgOffX, avgOffY);
        }




    }
}
