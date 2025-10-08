using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q1
{
    public partial class Form1 : Form
    {
        PointF[] pointFs;
        PointF center;
        int dh;
        double[] diss;

        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            pointFs = new PointF[2];
            center = new PointF(random.Next(20, pictureBox1.Size.Width - 40), pictureBox1.Size.Height / 2);
            dh = random.Next(20, (pictureBox1.Size.Height - 20) / 2);
            diss = new double[2];

            Graphics graphics = pictureBox1.CreateGraphics();
            graphics.Clear(Color.White);
            graphics.FillEllipse(Brushes.Black, new RectangleF(new PointF(center.X - 4, center.Y - 4), new Size(8, 8)));

            for (int i = 0; i < pointFs.Length; i++)
            {
                int a = i == 0 ? -1 : 1;
                PointF pointF = new PointF(random.Next(20, pictureBox1.Size.Width - 40), center.Y + a * dh);
                pointFs[i] = pointF;
                double dis = DrawNon45(graphics, pointF, center);
                graphics.FillEllipse(Brushes.Black, new RectangleF(new PointF(pointF.X - 4, pointF.Y - 4), new Size(8, 8)));
                diss[i] = dis;
            }
            textBox2.Text = diss.Sum().ToString();
        }

        private double DrawNon45(Graphics graphics, PointF p1, PointF center)
        {
            float dy = center.Y - p1.Y;
            float dx = center.X - p1.X;
            graphics.DrawLine(Pens.Black, new PointF(center.X, center.Y), new PointF(center.X - dx, center.Y));
            graphics.DrawLine(Pens.Black, new PointF(center.X - dx, center.Y), new PointF(center.X - dx, center.Y - dy));
            return Math.Abs(dy) + Math.Abs(dx);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double origin = diss.Sum();
            Graphics graphics = pictureBox1.CreateGraphics();
            graphics.Clear(Color.White);

            graphics.FillEllipse(Brushes.Black, new RectangleF(new PointF(center.X - 4, center.Y - 4), new Size(8, 8)));

            for (int i = 0; i < pointFs.Length; i++)
            {
                PointF pointF = pointFs[i];
                graphics.FillEllipse(Brushes.Black, new RectangleF(new PointF(pointF.X - 4, pointF.Y - 4), new Size(8, 8)));

                PointF newP = new PointF(pointF.X + (center.X > pointF.X ? 1 : -1) * dh, pointF.Y + (center.Y > pointF.Y ? 1 : -1) * dh);
                if (GetDis(pointF, newP) + GetDis(newP, center) < diss[i])
                {
                    graphics.DrawLine(Pens.Black, pointF, newP);
                    graphics.DrawLine(Pens.Black, center, newP);
                    diss[i] = GetDis(pointF, newP) + GetDis(newP, center);
                } else
                {
                    DrawNon45(graphics, pointF, center);
                }
            }
            double newSum = diss.Sum();
            textBox4.Text = newSum.ToString("0");
            textBox6.Text = ((origin - newSum) / origin * 100d).ToString("0.0") + "%";
        }

        private void DrawOn45(Graphics graphics, PointF p1, PointF center)
        {
            graphics.DrawLine(Pens.Black, p1, center);
        }

        private double GetDis(PointF p1, PointF p2)
        {
            return Math.Sqrt(Math.Pow(p1.X - p2.X, 2) + Math.Pow(p1.Y - p2.Y, 2));
        }
    }
}
