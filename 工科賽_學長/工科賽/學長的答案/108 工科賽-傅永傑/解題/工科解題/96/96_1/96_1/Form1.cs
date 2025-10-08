using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _96_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<Point> data = new List<Point>();
        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = pb.CreateGraphics();
            g.Clear(pb.BackColor);
            data = new List<Point>();
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            data.Add(new Point(ra.Next(23, 250), ra.Next(200, 250)));
            data.Add(new Point(ra.Next(23, 250), ra.Next(150, 200)));
            data.Add(new Point(ra.Next(23, 250), ra.Next(100, 150)));
            for (int i = 0; i < 3; i++)
            {
                g.FillEllipse(Brushes.Black, data[i].X, data[i].Y, 5, 5);
            }
            Point middle = data[1];
            Point high = data[0];
            Point low = data[2];
            non45 = 0;
            g.DrawLine(Pens.Black, high.X + n, middle.Y + n, high.X + n, high.Y + n);
            non45 += high.Y - middle.Y;
            g.DrawLine(Pens.Black, high.X + n, middle.Y + n, middle.X + n, middle.Y + n);
            non45 += Math.Abs(high.X - middle.X);
            g.DrawLine(Pens.Black, low.X + n, middle.Y + n, low.X + n, low.Y + n);
            non45 += middle.Y - low.Y;
            g.DrawLine(Pens.Black, low.X + n, middle.Y + n, middle.X + n, middle.Y + n);
            non45 += Math.Abs(middle.X - low.X);
            txtNon.Text = non45.ToString();
        }
        int n = 2;
        double on45 = 0;
        double non45 = 0;
        private void button2_Click(object sender, EventArgs e)
        {
            Point middle = data[1];
            Point high = data[0];
            Point low = data[2];
            Graphics g = pb.CreateGraphics();
            g.Clear(pb.BackColor);
            for (int i = 0; i < 3; i++)
            {
                g.FillEllipse(Brushes.Black, data[i].X, data[i].Y, 5, 5);
            }
            on45 = 0;
            Point new_high = new Point(high.X + ((high.X > middle.X ? -1 : 1) * (high.Y - middle.Y)), middle.Y);
            double distance = Math.Sqrt(Math.Pow(new_high.X - high.X, 2) + Math.Pow(new_high.Y - high.Y, 2)) + Math.Abs(new_high.X - middle.X);
            if (distance < (high.Y - middle.Y) + Math.Abs(middle.X - high.X) )
            {
                g.DrawLine(Pens.Black, high.X + n, high.Y + n, new_high.X + n, new_high.Y + n);
                g.DrawLine(Pens.Black, new_high.X + n, new_high.Y + n, middle.X + n, middle.Y + n);
                on45 += distance;
            }
            else
            {
                g.DrawLine(Pens.Black, high.X + n, middle.Y + n, high.X + n, high.Y + n);
                on45 += high.Y - middle.Y;
                g.DrawLine(Pens.Black, high.X + n, middle.Y + n, middle.X + n, middle.Y + n);
                on45 += Math.Abs(high.X - middle.X);
            }
            Point new_low = new Point(low.X + ((low.X > middle.X ? -1 : 1) * (middle.Y - low.Y)), middle.Y);
            distance = Math.Sqrt(Math.Pow(new_low.X - low.X, 2) + Math.Pow(new_low.Y - low.Y, 2)) + Math.Abs(new_low.X - middle.X);
            if (distance < (middle.Y - low.Y) + Math.Abs(middle.X - low.X))
            {
                g.DrawLine(Pens.Black, low.X + n, low.Y + n, new_low.X + n, new_low.Y + n);
                g.DrawLine(Pens.Black, new_low.X + n, new_low.Y + n, middle.X + n, middle.Y + n);
                on45 += distance;
            }
            else
            {
                g.DrawLine(Pens.Black, low.X + n, middle.Y + n, low.X + n, low.Y + n);
                on45 += middle.Y - low.Y;
                g.DrawLine(Pens.Black, low.X + n, middle.Y + n, middle.X + n, middle.Y + n);
                on45 += Math.Abs(middle.X - low.X);
            }
            txtOn.Text = on45.ToString("0");
            txtSaving.Text = ((non45 - on45) * 100 / non45).ToString("0.0") + "%";
        }
    }
}
