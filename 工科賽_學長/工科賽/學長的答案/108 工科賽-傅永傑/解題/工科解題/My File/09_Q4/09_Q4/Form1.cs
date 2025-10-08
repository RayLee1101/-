using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Numerics;
using System.Text.RegularExpressions;

namespace _09_Q4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        PointF[] test = new PointF[]
        {
            new PointF(6.81f, 4.5f),
            new PointF(4.00f, 5.57f),
            new PointF(1.33f, 4.19f),
            new PointF(1.81f, 0.95f),
            new PointF(4.80f, 0.60f),
            new PointF(6.81f, 3.12f),
            new PointF(3.31f, 2.60f),
        };
        private void button1_Click(object sender, EventArgs e)
        {
            PointF[] data = Regex.Replace(txtData.Text, "[\\s]+", "").Split(new string[] { "),(" }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim(new char[] { '(', ')' }).Split(',')).Select(x => new PointF(float.Parse(x[0]), float.Parse(x[1]))).ToArray();
            double sum = 0;
            int j = data.Length - 1;
            for (int i = 0; i < data.Length; i++)
            {
                PointF now = data[j];
                PointF last = data[i];
                sum += now.X * last.Y - last.X * now.Y;
                j = i;
            }
            List<double> angle = new List<double>();
            List<double> line = new List<double>();
            for (int i = 1; i <= data.Length; i++)
            {
                float val1 = (((data[i - 1].Y - data[i == data.Length ? 0 : i].Y)) * ((data[i - 1].Y - data[i == data.Length ? 0 : i].Y)));
                float val2 = ((data[i - 1].X - data[i == data.Length ? 0 : i].X) * (data[i - 1].X - data[i == data.Length ? 0 : i].X));
                line.Add(Math.Round(Math.Sqrt(val1 + val2), 2));
            }
            for (int i = 0; i < data.Length; i++)
            {
                PointF last = data[i - 1 < 0 ? data.Length - 1 : i - 1];
                PointF now = data[i];
                PointF next = data[i + 1 == data.Length ? 0 : i + 1];
                double x1 = now.X - last.X;
                double y1 = now.Y - last.Y;
                double x2 = next.X - now.X;
                double y2 = next.Y - now.Y;
                double theta1 = Math.Atan2(y1, x1) * 180 / Math.PI;
                double theta2 = Math.Atan2(y2, x2) * 180 / Math.PI;
                double now_angle = (180 + theta1 - theta2 + 360);
                while (now_angle > 360)
                    now_angle -= 360;
                angle.Add(Math.Round(now_angle));
            }
            txtAns.Text = "";
            if (angle.Sum() > (line.Count - 2) * 180)
                angle = angle.Select(x => 360 - x).ToList();
            if (angle.All(x => x == angle.First()))
            {
                txtAns.Text += "正多邊形" + Environment.NewLine;
            }
            else if(angle.Any(x => x > 180))
            {
                txtAns.Text += "凹多邊形" + Environment.NewLine;
            }
            else
                txtAns.Text += "凸多邊形" + Environment.NewLine;
            txtAns.Text += "面積：" + Math.Round(Math.Abs(sum / 2), 2).ToString() + Environment.NewLine;
            txtAns.Text += "角度：" + String.Join(",", angle) + Environment.NewLine;
            txtAns.Text += "邊長：" + String.Join(",", line) + Environment.NewLine;
        }
    }
}
