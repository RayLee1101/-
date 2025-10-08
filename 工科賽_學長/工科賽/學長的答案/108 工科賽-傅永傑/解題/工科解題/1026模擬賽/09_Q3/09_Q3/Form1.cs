using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _09_Q3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<PointF> data = new List<PointF>();
        private void button1_Click(object sender, EventArgs e)
        {
            string[] point = txtData.Text.Split(new string[] { "),(" }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim(new char[] { '(' ,')'})).ToArray();
            for (int i = 0; i < point.Length; i++)
            {
                float[] dd = point[i].Split(',').Select(x => float.Parse(x) * 100).ToArray();
                data.Add(new PointF(dd[0], dd[1]));
            }
            Pen p = new Pen(Color.Blue, 3);
            Pen pdit = new Pen(Color.Blue, 20);
            g.DrawPolygon(p, data.ToArray());
            float area = 0;
            for (int i = data.Count - 1, j = 0; j < data.Count; i = j++)
            {
                area += (data[i].X / 100) * (data[j].Y / 100);
                area -= (data[i].Y / 100) * (data[j].X / 100);
            }
            lblAns.Text = (Math.Abs(area) / 2).ToString();
        }

        Graphics g;
        private void button2_Click(object sender, EventArgs e)
        {
            g.Clear(pb.BackColor);
            txtData.Text = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            g = pb.CreateGraphics();
        }
    }
}
