using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Bitmap img = new Bitmap(700,300);
            Graphics g = Graphics.FromImage(img);
            g.FillRectangle(Brushes.White,0,0,700,300);
            Pen p = new Pen(Color.Black, 1);
            g.DrawLine(p, 50, 50, 50, 250);
            g.DrawLine(p, 50, 250,650,250);
            string[] ht = new string[] {
                "1.5",
                "1.0",
                "0.5",
                "0.0",
                "-0.5"
            };
            string[] vt = new string[] {
                "-3.0",
                "-2.5",
                "-2.0",
                "-1.5",
                "-1.0",
                "-0.5",
                "0.0",
                "0.5",
                "1.0",
                "1.5",
                "2.0",
                "2.5",
                "3.0"
            };
            for (int i=0;i<=20;i++)
            {
                if (i % 5 == 0)
                {
                    g.DrawLine(p, 50, i * 10 + 50, 42, i * 10 + 50);
                    g.DrawString(ht[i / 5],this.Font,Brushes.Black,20,i*10+45);
                }
                else
                {
                    g.DrawLine(p, 50, i * 10+50, 45, i * 10 + 50);
                }
            }

            for (int i = 0; i <= 60; i++)
            {
                if (i % 5 == 0)
                {
                    g.DrawLine(p, i * 10 + 50, 250, i * 10 + 50, 258);
                    g.DrawString(vt[i / 5],this.Font,Brushes.Black, i * 10 + 40, 260);
                }
                else
                {
                    g.DrawLine(p, i * 10 + 50, 250, i * 10 + 50, 255);
                }
            }
            g.DrawString("Time(秒)", this.Font, Brushes.Black,330,280);
            Pen dp = new Pen(Color.Black,1);
            dp.DashPattern = new float[]{ 5 ,5};
            g.DrawLine(dp, 50,200,650,200);
            n = Convert.ToInt32(textBox1.Text);
            double ev = Convert.ToDouble(textBox2.Text);
            Point last = new Point((int)cx(-3), (int)cy(y(-3)));
            for(double t = -3+ev; t <= 3; t += ev)
            {
                double v = y(t);
                Point np = new Point((int)cx(t), (int)cy(y(t)));
                g.DrawLine(p,last,np);
                last = np;
            }


            pictureBox1.Image = img;
        }

        int n = 0;

        public double y(double t)
        {
            double a = 0.5;
            for(int k = 1; k <= n; k += 2)
            {
                a += 2 / (k * Math.PI) * Math.Cos(k * Math.PI * t + ((Math.Pow(-1, (k - 1) / 2) - 1) * (Math.PI / 2)));
            }
            return a;
        }

        public double cy(double v)
        {
            return (1.5 - v) / 2 * 200 + 50;
        }

        public double cx(double v)
        {
            return Math.Abs(-3 - v) / 6 * 600 + 50;
        }
    }
}
