using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _98_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int n = 0;
        List<TextBox> tbx = new List<TextBox>();
        List<TextBox> tby = new List<TextBox>();
        List<TextBox> test = new List<TextBox>();
        double[] cx = new double[] { 0, 1.5,2.0,2.5,1.5,3.0,1.0,2.0,3.5 };
        double[] cy = new double[] { 0, 1.5,1.0,1.75,2.0,2.0,3.5,3.0,3.0 };
        private void txtquantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<PointF> pf = new List<PointF>();
            for (int i = 0; i < tbx.Count; i++)
            {
                pf.Add(new PointF(float.Parse(tbx[i].Text), float.Parse(tby[i].Text)));
            }
            PointF testp = new PointF(float.Parse(test[0].Text), float.Parse(test[1].Text));
            List<double> max = pf.Select(x => Math.Sqrt(Math.Pow(testp.X - x.X, 2) + Math.Pow(testp.Y - x.Y, 2))).ToList();
            txtMax.Text = max.Max().ToString();
            lblMax.Text = $"測試點與第x{ (max.IndexOf(max.Max()) + 1)}點距離最遠";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<PointF> pf = new List<PointF>();
            for (int i = 0; i < tbx.Count; i++)
            {
                pf.Add(new PointF(float.Parse(tbx[i].Text), float.Parse(tby[i].Text)));
            }
            PointF testp = new PointF(float.Parse(test[0].Text), float.Parse(test[1].Text));
            List<double> min = pf.Select(x => Math.Sqrt(Math.Pow(testp.X - x.X, 2) + Math.Pow(testp.Y - x.Y, 2))).ToList();
            txtMin.Text = min.Min().ToString();
            lblMin.Text = $"測試點與第x{ (min.IndexOf(min.Min()) + 1)}點距離最近";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            List<PointF> pf = new List<PointF>();
            for (int i = 0; i < tbx.Count; i++)
            {
                pf.Add(new PointF(float.Parse(tbx[i].Text), float.Parse(tby[i].Text)));
            }
            PointF testp = new PointF(float.Parse(test[0].Text), float.Parse(test[1].Text));
            List<double> avg = pf.Select(x => Math.Sqrt(Math.Pow(testp.X - x.X, 2) + Math.Pow(testp.Y - x.Y, 2))).ToList();
            txtAvg.Text = avg.Average().ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Graphics g = pb.CreateGraphics();
            g.Clear(pb.BackColor);
            g.DrawString("y", label1.Font, Brushes.Blue, 20, 0);
            g.DrawString("x", label1.Font, Brushes.Blue, 380, 370);
            List<PointF> pf = new List<PointF>();
            if(test.Count != 0)
                pf.Add(new PointF(float.Parse(test[0].Text), float.Parse(test[1].Text)));
            for (int i = 0; i < tbx.Count; i++)
            {
                pf.Add(new PointF(float.Parse(tbx[i].Text), float.Parse(tby[i].Text)));
            }
            for (int i = 0; i < 13; i++)
            {
                if (i % 2 == 0)
                    g.DrawString((i / 2).ToString(),label1.Font, Brushes.Blue, 15 + (i * 30), 383);
                g.DrawLine(Pens.Blue, 20 + (i * 30), 380, 20 + (i * 30), 20);
            }
            for (int i = 0; i < 13; i++)
            {
                if (i % 2 == 0)
                    g.DrawString((i / 2).ToString(), label1.Font, Brushes.Blue, 10, 395 - (20 + (i * 30)));
                g.DrawLine(Pens.Blue, 380, 20 + (i * 30), 20, 20 + (i * 30));
            }
            for (int i = 0; i < pf.Count; i++)
            {
                g.FillEllipse(i == 0 ? Brushes.Green : Brushes.Red, (float)17.5 + pf[i].X * 60, (float)377.5 - (pf[i].Y * 60), 5, 5);
                g.DrawString("x" + (i == 0 ? "" : (i + 1).ToString()), label1.Font, Brushes.Black, pf[i].X * 60 + (float)22.5, (float)367.5 - (pf[i].Y * 60));
            }
            g.DrawLine(Pens.Black, 20, 20, 380, 20);
            g.DrawLine(Pens.Black, 20, 20, 20, 380);
            g.DrawLine(Pens.Black, 380, 20, 380, 380);
            g.DrawLine(Pens.Black, 20, 380, 380, 380);
        }
    }
}
