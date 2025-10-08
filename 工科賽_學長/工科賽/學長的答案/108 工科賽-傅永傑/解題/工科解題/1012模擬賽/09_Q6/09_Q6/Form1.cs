using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _09_Q6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Graphics g;
        Point A = new Point();
        Point B = new Point();
        Point C = new Point();
        private void button1_Click(object sender, EventArgs e)
        {
            g.Clear(pb.BackColor);
            g.DrawLine(Pens.Black, 0, 200, 400, 200);
            for (int i = 0; i < 21; i++)
            {
                g.FillEllipse(Brushes.Black, i * 20 - 2, 200 - 2, 4, 4);
            }
            g.DrawLine(Pens.Black, 200, 0, 200, 400);
            for (int i = 0; i < 21; i++)
            {
                g.FillEllipse(Brushes.Black, 200 - 2, i * 20 - 2, 4, 4);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PointGet();
            g.FillEllipse(Brushes.Red, 200 + (A.X * 20) - 3, 200 - (A.Y * 20) - 3, 6, 6);
            g.DrawString("A", label1.Font, Brushes.Black, 200 + (A.X * 20), 200 - (A.Y * 20));
            g.FillEllipse(Brushes.Blue, 200 + (B.X * 20) - 3, 200 - (B.Y * 20) - 3, 6, 6);
            g.DrawString("B", label1.Font, Brushes.Black, 200 + (B.X * 20), 200 - (B.Y * 20));
            g.FillEllipse(Brushes.Green, 200 + (C.X * 20) - 3, 200 - (C.Y * 20) - 3, 6, 6);
            g.DrawString("C", label1.Font, Brushes.Black, 200 + (C.X * 20), 200 - (C.Y * 20));
        }

        void PointGet()
        {
            A = new Point(int.Parse(txtA1.Text), int.Parse(txtA2.Text));
            B = new Point(int.Parse(txtB1.Text), int.Parse(txtB2.Text));
            C = new Point(int.Parse(txtC1.Text), int.Parse(txtC2.Text));
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            g = pb.CreateGraphics();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            PointGet();
            g.DrawLine(Pens.Yellow, 200 + (A.X * 20), 200 - (A.Y * 20), 200 + (B.X * 20), 200 - (B.Y * 20));
            g.DrawLine(Pens.DarkBlue, 200 + (C.X * 20), 200 - (C.Y * 20), 200 + (B.X * 20), 200 - (B.Y * 20));
            g.DrawLine(Pens.Cyan, 200 + (A.X * 20), 200 - (A.Y * 20), 200 + (C.X * 20), 200 - (C.Y * 20));
        }

        private void button3_Click(object sender, EventArgs e)
        {
            g.Clear(pb.BackColor);
            g.DrawLine(Pens.Black, 0, 200, 400, 200);
            for (int i = 0; i < 21; i++)
            {
                g.FillEllipse(Brushes.Black, i * 20 - 2, 200 - 2, 4, 4);
            }
            g.DrawLine(Pens.Black, 200, 0, 200, 400);
            for (int i = 0; i < 21; i++)
            {
                g.FillEllipse(Brushes.Black, 200 - 2, i * 20 - 2, 4, 4);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            PointGet();
            lbl1.Text = (Math.Abs(A.X * B.Y + B.X * C.Y + C.X * A.Y - A.Y * B.X - B.Y * C.X - C.Y * A.X) / 2).ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            PointGet();
            double c = Math.Sqrt(Math.Pow((A.X - B.X), 2) + Math.Pow((A.Y - B.Y), 2));
            double a = Math.Sqrt(Math.Pow((C.X - B.X), 2) + Math.Pow((C.Y - B.Y), 2));
            double b = Math.Sqrt(Math.Pow((A.X - C.X), 2) + Math.Pow((A.Y - C.Y), 2));
            lbl2.Text = (Math.Acos((Math.Pow(b, 2) + Math.Pow(c, 2) - Math.Pow(a, 2)) / (2 * b * c)) * 180 / Math.PI).ToString("0");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            PointGet();
            double c = Math.Sqrt(Math.Pow((A.X - B.X), 2) + Math.Pow((A.Y - B.Y), 2));
            double a = Math.Sqrt(Math.Pow((C.X - B.X), 2) + Math.Pow((C.Y - B.Y), 2));
            double b = Math.Sqrt(Math.Pow((A.X - C.X), 2) + Math.Pow((A.Y - C.Y), 2));
            lbl3.Text = (Math.Acos((Math.Pow(a, 2) + Math.Pow(c, 2) - Math.Pow(b, 2)) / (2 * a * c)) * 180 / Math.PI).ToString("0");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            PointGet();
            double c = Math.Sqrt(Math.Pow((A.X - B.X), 2) + Math.Pow((A.Y - B.Y), 2));
            double a = Math.Sqrt(Math.Pow((C.X - B.X), 2) + Math.Pow((C.Y - B.Y), 2));
            double b = Math.Sqrt(Math.Pow((A.X - C.X), 2) + Math.Pow((A.Y - C.Y), 2));
            lbl4.Text = (Math.Acos((Math.Pow(b, 2) + Math.Pow(a, 2) - Math.Pow(c, 2)) / (2 * b * a)) * 180 / Math.PI).ToString("0");
        }
    }
}
