using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            int n = Convert.ToInt32(textBox1.Text);
            string c = textBox2.Text;
            Pen pen;
            if (c == "B")
                pen = new Pen(Color.Black);
            else if(c == "R")
                pen = new Pen(Color.Red);
            else if(c == "G")
                pen = new Pen(Color.Green);
            else
                pen = new Pen(Color.Blue);
            List<Point> points = new List<Point>();
            for(int i = 0; i < n; i++)
            {
                double k = 360 / n * i * Math.PI / 180;
                int x = (int)(200 * Math.Cos(k)) + 250; 
                int y = (int)(200 * Math.Sin(k)) + 250; 
                Point p = new Point(x, y);
                points.Add(p);
            }
            for(int i = 0; i <  points.Count; i++)
            {
                for(int j = i; j < points.Count; j++)
                {
                    g.DrawLine(pen, points[i].X, points[i].Y, points[j].X, points[j].Y);
                }
            }
        }
    }
}
