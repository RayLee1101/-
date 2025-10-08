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
            int n = Convert.ToInt32(textBox1.Text);
            Color color = new Color();
            switch(textBox2.Text)
            {
                case "B":
                    color = Color.Black;
                    break;
                case "R":
                    color = Color.Red;
                    break;
                case "G":
                    color = Color.Green;
                    break;
                case "L":
                    color = Color.Blue;
                    break;
            }

            Graphics graphics = pictureBox1.CreateGraphics();
            graphics.Clear(Color.White);
            Pen pen = new Pen(color, 2);
            Point center = new Point(pictureBox1.Size.Width / 2, pictureBox1.Size.Height / 2);
            int deg = 360 / n;
            Point[] points = new Point[n];
            for (int i = 0; i < n; i++)
            {
                points[i] = GetNewPoint(center, 150, deg * i);
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = i; j < n; j++)
                {
                    graphics.DrawLine(pen, points[i], points[j]);
                }
            }
        }

        private Point GetNewPoint(Point point, int len, int deg)
        {
            point.X += Convert.ToInt32(Math.Cos(deg / (180 / Math.PI)) * len);
            point.Y -= Convert.ToInt32(Math.Sin(deg / (180 / Math.PI)) * len);
            return point;
        }
    }
}
