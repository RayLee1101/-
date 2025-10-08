using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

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
            PointF[] data = txtData.Text.Replace(@"\s+", "").Split(new string[] { "),(" }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim(new char[] { '(', ')' }).Split(',')).Select(x => new PointF(float.Parse(x[0]), float.Parse(x[1]))).ToArray();
            double sum = 0;
            data = test;
            for (int i = 1; i < data.Length; i++)
            {
                PointF now = data[i];
                PointF last = data[i - 1];
                sum += Math.Abs(last.X - now.Y) * Math.Abs(last.Y - now.X);
            }
        }
    }
}
