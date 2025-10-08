using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace _101_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Graphics g;
        private void Form1_Load(object sender, EventArgs e)
        {
            g = pb.CreateGraphics();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            g.Clear(pb.BackColor);
            g.DrawLine(Pens.Black, 20, 170, 420, 170);
            g.DrawLine(Pens.Black, 220, 20, 220, 320);
            for (int i = 0; i < 9; i++)
            {
                g.FillEllipse(Brushes.Black, new Rectangle(i * 50 - 2 + 20, 170 - 2, 4, 4));
                if(i == 4)
                {
                    g.DrawString("(0, 0)", lblfont.Font, Brushes.Black, i * 50 + 20, 170);
                }
                else if (i == 0)
                {
                    g.DrawString("(-40, 0)", lblfont.Font, Brushes.Black, i * 50 + 10, 170);
                }
                else if (i == 8)
                {
                    g.DrawString("(40, 0)", lblfont.Font, Brushes.Black, i * 50 + 10, 170);
                }
            }
            for (int i = 0; i < 7; i++)
            {
                g.FillEllipse(Brushes.Black, new Rectangle(220 - 2, i * 50 - 2 + 20, 4, 4));
                if (i == 0)
                {
                    g.DrawString("(30, 0)", lblfont.Font, Brushes.Black, 220, i * 50 + 20);
                }
                else if (i == 6)
                {
                    g.DrawString("(-30, 0)", lblfont.Font, Brushes.Black, 220, i * 50 + 20);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button2_Click(null, null);
            PointF s1 = new PointF(Convert.ToSingle(txtpos1.Text.Split(',')[0]), Convert.ToSingle(txtpos1.Text.Split(',')[1]));
            PointF s2 = new PointF(Convert.ToSingle(txtpos2.Text.Split(',')[0]), Convert.ToSingle(txtpos2.Text.Split(',')[1]));
            PointF e1 = new PointF(Convert.ToSingle(txtpos3.Text.Split(',')[0]), Convert.ToSingle(txtpos3.Text.Split(',')[1]));
            PointF e2 = new PointF(Convert.ToSingle(txtpos4.Text.Split(',')[0]), Convert.ToSingle(txtpos4.Text.Split(',')[1]));
            g.DrawLine(Pens.Black, 220 + (s1.X * 5), 170 - (s1.Y * 5), 220 + (s2.X * 5), 170 - (s2.Y * 5));
            g.DrawLine(Pens.Black, 220 + (e1.X * 5), 170 - (e1.Y * 5), 220 + (e2.X * 5), 170 - (e2.Y * 5));
            double m1 = (s2.Y - s1.Y) / (s2.X - s1.X);
            double m2 = (e2.Y - e1.Y) / (e2.X - e1.X);
            if(m1 != m2)
            {
                bool o = false;
                double k1 = m1 * s1.X - s1.Y;
                double k2 = m2 * e1.X - e1.Y;
                double ax = (k2 - k1) / (m2 - m1);
                double ay = m1 * ax - k1;
                if(ax >= Math.Min(s1.X, s2.X) && ax <= Math.Max(s1.X, s2.X))
                {
                    if (ay >= Math.Min(s1.Y, s2.Y) && ay <= Math.Max(s1.Y, s2.Y))
                    {
                        o = true;
                    }
                }
                if(o)
                {
                    txtlinestolines.Text = "有相交";
                    txtdit.Text = (Math.Floor(ax * 100) / 100).ToString() + "," + (Math.Floor(ay * 100) / 100).ToString();
                }
                else
                {
                    txtlinestolines.Text = "未相交";
                    txtdit.Text = "";
                }
            }
            else
            {
                txtlinestolines.Text = "未相交";
                txtdit.Text = "";
            }
        }
    }
}
