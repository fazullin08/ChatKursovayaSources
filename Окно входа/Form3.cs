using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Окно_входа
{
    public partial class Form3 : Form
    {
         private Timer animTimer;
        private float x, y;
        private float speed = 6f;            // Скорость анимации прямоугольника
        private const int RectWidth = 70;
        private const int RectHeight = 500;

        private int passesDone = 0;
        private const int PassesTarget = 2;

        public Form3()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(506, 483);
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);

            this.BackgroundImageLayout = ImageLayout.Stretch;

            x = -RectHeight;
            y = -RectHeight;

            animTimer = new Timer { Interval = 16 };
            animTimer.Tick += AnimTimer_Tick;
            animTimer.Start();
        }
        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            x += speed;
            y += speed;

           
            if (x > this.ClientSize.Width * 0.7f)
            {
                passesDone++;

                if (passesDone >= PassesTarget)
                {
                    animTimer.Stop();
                    var next = new FormRegister();
                    next.Show();
                    this.Hide();
                    return;
                }

                // Мгновенный рестарт второй анимации
                x = -RectHeight;
                y = -RectHeight;
            }

            Invalidate();


        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            g.Clear(Color.Black);

            float cx = x + RectHeight / 2f;
            float cy = y + RectHeight / 2f;

            var state = g.Save();

            g.TranslateTransform(cx, cy);
            g.RotateTransform(45f);

            var rect = new RectangleF(-RectWidth / 2f, -RectHeight / 2f, RectWidth, RectHeight);

            using (var path = new GraphicsPath())
            {
                path.AddRectangle(rect);
                g.SetClip(path);

                var inner = g.Save();
                g.ResetTransform();

                if (this.BackgroundImage != null)
                {
                    g.DrawImage(this.BackgroundImage,
                                new Rectangle(0, 0, this.ClientSize.Width, this.ClientSize.Height));
                }
                else
                {
                    using (var brush = new LinearGradientBrush(
                        new PointF(rect.Left, rect.Top),
                        new PointF(rect.Right, rect.Bottom),
                        Color.FromArgb(255, 0, 200, 255),
                        Color.FromArgb(255, 255, 0, 200)))
                    {
                        g.FillRectangle(brush, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
                    }
                }

                g.Restore(inner);
            }

            g.Restore(state);
        }

        
        private void DrawInsideContent(Graphics g)
        {
            
        }
        
        
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
