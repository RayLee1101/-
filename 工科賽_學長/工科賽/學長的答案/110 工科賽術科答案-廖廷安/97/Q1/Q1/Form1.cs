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
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Bitmap bitmap = new Bitmap(pictureBox1.Size.Width, pictureBox1.Size.Height);
            Graphics graphics = Graphics.FromImage(bitmap);

            float min = (float)Convert.ToDouble(textBox1.Text);
            float max = (float)Convert.ToDouble(textBox2.Text);
            float centerX = pictureBox1.Size.Width / 2f;
            float centerY = (pictureBox1.Size.Height / 7f) * 6f - 10;
            float dx = ((float)pictureBox1.Size.Width - 25) / (max - min);
            float dy = (float)(pictureBox1.Size.Height) / 26f;
            for (float i = min; i <= max; i++)
            {
                if (i == 0)
                {
                    graphics.DrawLine(Pens.Black, new PointF(centerX, 0), new PointF(centerX, pictureBox1.Size.Height));
                    continue;
                }
                if (i % 5 == 0 && i != 0)
                {
                    graphics.DrawString(i.ToString(), new Font("微軟正黑體", 9), Brushes.Black, new PointF(centerX + i * dx - 4.5f, centerY));
                    graphics.DrawLine(Pens.Black, new PointF(centerX + i * dx, centerY), new PointF(centerX + i * dx, centerY - 8));
                }
                else
                {
                    graphics.DrawLine(Pens.Black, new PointF(centerX + i * dx, centerY), new PointF(centerX + i * dx, centerY - 4));
                }
            }

            graphics.DrawLine(Pens.Black, new PointF(0, centerY), new PointF(pictureBox1.Size.Width, centerY));
            for (float i = -4; i <= 20; i += 1)
            {
                if (i % 4 == 0 && i != 0)
                {
                    graphics.DrawString((i / 4 * 0.2f).ToString(), new Font("微軟正黑體", 9), Brushes.Black, new PointF(centerX - 24, centerY - i * dy - 8));
                    graphics.DrawLine(Pens.Black, new PointF(centerX, centerY - i * dy), new PointF(centerX + 8, centerY - i * dy));
                }
                else
                {
                    graphics.DrawLine(Pens.Black, new PointF(centerX, centerY - i * dy), new PointF(centerX + 4, centerY - i * dy));
                }
            }

            List<PointF> pointFs = new List<PointF>();
            for (float i = min; i <= max; i++)
            {
                float sinc = 0;
                if (i == 0)
                {
                    sinc = 1;
                } else
                {
                    sinc = ((float)Math.Sin(i)) / i;
                }
                pointFs.Add(new PointF(centerX + i * dx, centerY - sinc * dy * 20));
            }
            graphics.DrawCurve(Pens.Red, pointFs.ToArray());

            pictureBox1.Image = bitmap;
        }
    }
}
