using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _100_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n = Convert.ToInt32(this.textBox1.Text);
            string c = this.textBox2.Text;
            Color color = Color.Black;
            if (c == "R")
            {
                color = Color.Red;
            }else if(c == "G")
            {
                color = Color.Green;
            }else if(c == "L")
            {
                color = Color.Blue;
            }
            Graphics g = this.pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            Pen pen = new Pen(color, 1);
            List<Point> points = new List<Point>();
            int r = 150;
            int cx = 150;
            int cy = 150;
            for (int i=1;i<=n;i++)
            {
                int x = Convert.ToInt32(r * Math.Cos(Math.PI * 2 / n * (i - 1)) + cx);
                int y = Convert.ToInt32(r * Math.Sin(Math.PI * 2 / n * (i - 1)) + cy);
                points.Add(new Point(x,y));
            }
            foreach(Point p in points)
            {
                foreach (Point p2 in points)
                {
                    if (p == p2)
                    {
                        break;
                    }
                    g.DrawLine(pen, p, p2);
                }
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
