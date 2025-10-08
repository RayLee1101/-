using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace _97_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<PointF> data = new List<PointF>()
        {
            new PointF(1.1f, 1.1f),
            new PointF(2.2f, 2.2f),
            new PointF(3.3f, 3.3f),
            new PointF(4.4f, 4.4f),
            new PointF(5.5f, 5.5f),
            new PointF(6.6f, 6.6f),
            new PointF(7.7f, 7.7f),
        };
        private void button1_Click(object sender, EventArgs e)
        {
            //int n = int.Parse(txtPoint.Text);
            int n = 7;
            //for (int i = 1; i <= n; i++)
            //{
            //    string[] dt = Interaction.InputBox($"請輸入第{i}點座標[x y]").Trim(new char[] { '[', ']' }).Split(' ');
            //    data.Add(new PointF(float.Parse(dt[0]), float.Parse(dt[0])));
            //}
            double m = (data.Sum(x => x.X * x.Y) - (data.Sum(x => x.X) * data.Average(x => x.Y))) / (data.Sum(x => x.X * x.X) - (data.Sum(x => x.X) * data.Average(x => x.X)));
            double b = data.Average(x => x.Y) - (m * data.Average(x => x.X));
            txtInput.Text = "線性回歸(Linear Regression)" + Environment.NewLine;
            txtInput.Text += "利用最小平方方法讓一條直線來逼近一些點" + Environment.NewLine;
            txtInput.Text += $"請輸入資料總點數:{n}" + Environment.NewLine;
            for (int i = 0; i < data.Count; i++)
            {
                txtInput.Text += $"請輸入每一點資料的x，y座標[x y]:[{data[i].X} {data[i].Y}]" + Environment.NewLine;
            }
            txtInput.Text += $"最小平方直線的回歸係數:" + Environment.NewLine;
            txtInput.Text += $"  斜率（m）     =     {m.ToString("0.000")}" + Environment.NewLine;
            txtInput.Text += $"  截距（b）     =     {b.ToString("0.000")}" + Environment.NewLine;
            txtInput.Text += $"  總資料點數   =           {n}" + Environment.NewLine;

            Pen p = new Pen(Color.Black, 2);
            p.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            Graphics g = pb.CreateGraphics();
            for (int i = 1; i <= 8; i++)
            {
                g.DrawLine(p, 50 + ((i - 1) * 70), 50, 50 + ((i - 1) * 70), 540);
                g.DrawString(i.ToString(), label1.Font, Brushes.Black, 45 + ((i - 1) * 70), 550);
                g.DrawLine(p, 50, 50 + ((i - 1) * 70), 540, 50 + ((i - 1) * 70));
                g.DrawString((9 - i).ToString(), label1.Font, Brushes.Black, 35, 40 + ((i - 1) * 70));
            }
            p.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            g.DrawLine(p, 50, 50, 50,540);
            g.DrawLine(p, 50, 50, 540, 50);
            g.DrawLine(p, 540, 50, 540, 540);
            g.DrawLine(p, 50, 540, 540, 540);
            Pen Rp = new Pen(Color.Red, 2);
            for (int i = 0; i < data.Count; i++)
            {
                g.DrawEllipse(Pens.Blue, 45 + (data[i].X - 1) * 70, 540 - (data[i].Y - 1) * 70, 5, 5);
                if (i >= 1)
                    g.DrawLine(Rp, 48 + (data[i].X - 1) * 70, 542 - (data[i].Y - 1) * 70, 48 + (data[i - 1].X - 1) * 70, 542 - (data[i - 1].Y - 1) * 70);
            }
        }
    }
}
