using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VisionClosed
{
    /// <summary>
    /// 滑动开关：一条圆角轨道加一个圆钮，左关右开，切换时钮滑过去。
    /// 关：轨道灰、钮在左、写"关"；开：轨道绿、钮在右、写"开"。
    /// 只做外观和 Checked 状态，业务逻辑走 CheckedChanged。
    /// </summary>
    public class ToggleSwitch : Control
    {
        private readonly Timer _anim;      //滑钮动画
        private float _pos;                //钮位置 0=关 1=开
        private bool _checked;

        /// <summary>状态变了</summary>
        public event EventHandler CheckedChanged;

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint
                     | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            Size = new Size(72, 26);
            Cursor = Cursors.Hand;
            TabStop = true;
            Font = new Font("微软雅黑", 8.5F);

            _anim = new Timer();
            _anim.Interval = 15;
            _anim.Tick += Anim_Tick;
        }

        /// <summary>打开时的轨道颜色</summary>
        public Color OnColor = Color.FromArgb(99, 153, 34);

        /// <summary>关闭时的轨道颜色</summary>
        public Color OffColor = Color.FromArgb(190, 190, 190);

        /// <summary>开/关状态</summary>
        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked == value) return;
                _checked = value;
                _anim.Start();

                EventHandler h = CheckedChanged;
                if (h != null) h(this, EventArgs.Empty);
            }
        }

        private void Anim_Tick(object sender, EventArgs e)
        {
            float target = _checked ? 1f : 0f;
            float d = target - _pos;
            if (Math.Abs(d) < 0.02f)
            {
                _pos = target;
                _anim.Stop();
            }
            else
            {
                _pos += d * 0.35f;
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = Width, h = Height;
            int d = h - 6;                                  //圆钮直径
            Rectangle track = new Rectangle(0, 0, w - 1, h - 1);

            using (GraphicsPath path = RoundRect(track, h / 2))
            using (SolidBrush brush = new SolidBrush(Blend(OffColor, OnColor, _pos)))
                g.FillPath(brush, path);

            int x = 3 + (int)(_pos * (w - d - 6));
            using (SolidBrush knob = new SolidBrush(Color.White))
                g.FillEllipse(knob, x, 3, d, d);
            using (Pen edge = new Pen(Color.FromArgb(55, 0, 0, 0)))
                g.DrawEllipse(edge, x, 3, d, d);

            //字写在钮的另一边，钮压住的半边不写
            string text = _checked ? "开" : "关";
            RectangleF area = _checked
                ? new RectangleF(0, 0, w - d - 6, h)
                : new RectangleF(d + 6, 0, w - d - 6, h);

            using (StringFormat fmt = new StringFormat())
            {
                fmt.Alignment = StringAlignment.Center;
                fmt.LineAlignment = StringAlignment.Center;
                using (SolidBrush tb = new SolidBrush(_checked ? Color.White : Color.FromArgb(90, 90, 90)))
                    g.DrawString(text, Font, tb, area, fmt);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left) Checked = !Checked;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                Checked = !Checked;
                e.Handled = true;
            }
        }

        /// <summary>圆角矩形路径，半径按高度一半算就是胶囊形</summary>
        private static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            if (d <= 0 || d > r.Height || d > r.Width)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>两色按 t（0-1）插值，动画过渡用</summary>
        private static Color Blend(Color a, Color b, float t)
        {
            if (t <= 0) return a;
            if (t >= 1) return b;
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _anim != null)
            {
                _anim.Stop();
                _anim.Tick -= Anim_Tick;
                _anim.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
