using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 五芒星
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            //Graphics g = e.Graphics;
            //Point[] points = new Point[14];
            //for (int i = 0; i < points.Length; i++)
            //{
            //    int d = 360 / points.Length;
            //    double x = 0, y = 0;
            //    if (i % 2 == 0)
            //    {
            //        x = 150 * Math.Cos(i * d * Math.PI / 180) + 150;
            //        y = 150 * Math.Sin(i * d * Math.PI / 180) + 150;
            //    }
            //    else
            //    {
            //        x = 75 * Math.Cos(i * d * Math.PI / 180) + 150;
            //        y = 75 * Math.Sin(i * d * Math.PI / 180) + 150;
            //    }
            //    points[i] = new Point((int)x, (int)y);
            //}
            //g.FillPolygon(new SolidBrush(Color.Blue), points);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            int n = (int)numericUpDown1.Value * 2;
            Point[] points = new Point[n];
            for (int i = 0; i < points.Length; i++)
            {
                int d = 360 / points.Length;
                double x = 0, y = 0;
                if (i % 2 == 0)
                {
                    x = 150 * Math.Cos(i * d * Math.PI / 180) + 150;
                    y = 150 * Math.Sin(i * d * Math.PI / 180) + 150;
                }
                else
                {
                    x = 75 * Math.Cos(i * d * Math.PI / 180) + 150;
                    y = 75 * Math.Sin(i * d * Math.PI / 180) + 150;
                }
                points[i] = new Point((int)x, (int)y);
            }
            g.FillPolygon(new SolidBrush(Color.Blue), points);
        }
    }
}
