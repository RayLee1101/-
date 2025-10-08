using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Dynamic;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Pen penBlack = new System.Drawing.Pen(Color.FromArgb(0, 0, 0));
        Pen penRed = new System.Drawing.Pen(Color.FromArgb(255, 0, 0));
        Pen penGreen = new System.Drawing.Pen(Color.FromArgb(0, 255, 0));
        Pen penBlue = new System.Drawing.Pen(Color.FromArgb(0, 0, 255));

        private PointF GetNewPoint(PointF p, int angle, int length)
        {
            p.X += (float)( Math.Cos(angle * Math.PI / 180) * length);
            p.Y -= (float)(Math.Sin(angle * Math.PI / 180) * length);
            return p;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            Pen p = new System.Drawing.Pen(Color.FromArgb(128,128,128));
            Point p1 = new System.Drawing.Point(100, 100);
            Point p2 = new System.Drawing.Point(200, 200);
            g.DrawLine(p,p1,p2);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            Point p = new System.Drawing.Point(100,100);
            PointF p1 = GetNewPoint(p,0,100);
            PointF p2 = GetNewPoint(p, 120, 100);
            PointF p3 = GetNewPoint(p, 240, 100);
            g.DrawLine(penBlack, p1,p2);
            Thread.Sleep(1000);
            g.DrawLine(penBlack, p2, p3);
            Thread.Sleep(1000);
            g.DrawLine(penBlack, p3, p1);
            Thread.Sleep(1000);

            g.DrawLine(penRed,p,p1);
            g.DrawLine(penRed,p,p2);
            g.DrawLine(penRed, p, p3);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            PointF p = new System.Drawing.PointF(100, 100);
            PointF p1 = GetNewPoint(p, 45, 100);
            PointF p2 = GetNewPoint(p, 135, 100);
            PointF p3 = GetNewPoint(p, 225, 100);
            PointF p4 = GetNewPoint(p, 315, 100);
            g.DrawLine(penBlack, p1, p2);
            Thread.Sleep(1000);
            g.DrawLine(penBlack, p2, p3);
            Thread.Sleep(1000);
            g.DrawLine(penBlack, p3, p4);
            Thread.Sleep(1000);
            g.DrawLine(penBlack, p4, p1);
            Thread.Sleep(1000);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            Point p = new System.Drawing.Point(100, 100);
            g.DrawEllipse(penBlack,p.X,p.Y,150,150);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            PointF p = new System.Drawing.PointF(250, 250);
            Pen pen = new System.Drawing.Pen(Color.Black);
            int n = 3;
            n = Convert.ToInt32(txtLine.Text);
            g.Clear(Color.White);
            
            switch (txtColor.Text)
            {
                case "R":
                    pen.Color = Color.Red;
                    break;
                case "G":
                    pen.Color = Color.Green;
                    break;
                case "B":
                    pen.Color = Color.Blue;
                    break;
            }
            for (int i = 0; i < n; i++) {
                for (int j = i+1; j < n; j++) {
                    g.DrawLine(
                            pen,
                            GetNewPoint(p,360 / n * i,150),
                            GetNewPoint(p,360 / n * j,150)
                        );
                    Thread.Sleep(500);
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            PointF p = new System.Drawing.PointF(250, 250);

            g.Clear(Color.White);
            g.DrawLine(penRed, p, GetNewPoint(p, 90 - DateTime.Now.Hour * 30, 120));
            g.DrawLine(penGreen, p, GetNewPoint(p, 90 - DateTime.Now.Minute * 6, 100));
            g.DrawLine(penBlue, p, GetNewPoint(p, 90 - DateTime.Now.Second * 6, 80));

            g.DrawEllipse(penBlack, p.X - 125, p.Y - 125, 250,250);

            Font f = new Font("Calibri",18,FontStyle.Bold);
            PointF newP = new PointF(p.X-16,p.Y-16);
            for (int i = 1; i < 13; i++)
            {
                g.DrawString(i.ToString(),f,Brushes.Black,GetNewPoint(newP,90 - i * 30,145));
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }
    }
}
