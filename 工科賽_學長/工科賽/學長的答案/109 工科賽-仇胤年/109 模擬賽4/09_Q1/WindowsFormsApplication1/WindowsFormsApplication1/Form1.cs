using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HashSet<String> names = new HashSet<string>();
            string data = textBox1.Text;
            string[] list = data.Split('\n');
            List<line> lines = new List<line>();
            Dictionary<string, int> namex = new Dictionary<string, int>();
            foreach (string a in list)
            {
                string[] b = a.Split("-->".ToCharArray());
                string na = b[0];
                string l = b[3];
                string[] c = l.Split(':');
                string nb = c[0];
                string text = c[1];
                names.Add(na);
                names.Add(nb);
                lines.Add(new line(na,nb,text));
            }
            Bitmap img = new Bitmap(1000,500);
            Graphics g = Graphics.FromImage(img);
            int i = 0;
            Pen p = new Pen(Color.Black,2);
            foreach (string n in names)
            {
                int x = 100*i+10;
                namex.Add(n,x+40);
                g.DrawRectangle(p, x, 10, 80, 40);
                g.DrawRectangle(p, x, 450, 80, 40);
                g.DrawLine(p,x+40,50,x+40,450);
                g.DrawString(n, this.Font, Brushes.Black, new RectangleF(x+10, 20, 80, 40));
                g.DrawString(n, this.Font, Brushes.Black, new RectangleF(x+10, 460, 80, 40));
                i++;
            }
            i = 0;
            double pf = 400d / lines.Count();
            Pen dp = new Pen(Color.Black,2);
            dp.DashPattern = new float[] { 2,2};
            foreach (line l in lines)
            {
                int y = (int)(pf * i)+70;
                g.DrawLine(dp, namex[l.na], y, namex[l.nb], y);
                int x1 = namex[l.na];
                int x2 = namex[l.nb];
                int c = Math.Abs(x1 + x2)/2-25;
                g.DrawString(l.text,this.Font,Brushes.Black,c,y-14);
                if (x1 > x2)
                {
                    Point[] ps = new Point[3];
                    ps[0] = new Point(x2, y);
                    ps[1] = new Point(x2 + 10, y + 10);
                    ps[2] = new Point(x2 + 10, y - 10);
                    g.FillPolygon(Brushes.Black, ps);
                }
                else
                {
                    Point[] ps = new Point[3];
                    ps[0] = new Point(x2, y);
                    ps[1] = new Point(x2 - 10, y + 10);
                    ps[2] = new Point(x2 - 10, y - 10);
                    g.FillPolygon(Brushes.Black, ps);
                }
                i++;

            }
            pictureBox1.Image = img;
        }

        class line
        {
            public string na, nb;
            public string text;
            public line(string na, string nb, string text)
            {
                this.na = na;
                this.nb = nb;
                this.text = text;
            }
        }
    }
}
