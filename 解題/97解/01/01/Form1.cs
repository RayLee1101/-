using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            int MinX = Convert.ToInt32(textBox1.Text);
            int MaxX = Convert.ToInt32(textBox2.Text);
            g.DrawString("sinc(x)", label1.Font, new SolidBrush(Color.Black), 425, 5);
            g.DrawString("x", label1.Font, new SolidBrush(Color.Black), MaxX * 20 + 435, 320);
            float[] arr = new float[] { 1f, 0.8f, 0.6f, 0.4f, 0.2f, -0.2f };
            g.DrawLine(new Pen(Color.Black), 425, 35, 425, 395);
            g.DrawLine(new Pen(Color.Black), MinX * 20 + 425, 335, MaxX * 20 + 425, 335);
            for (float i = 1; i >= -0.2f; i = (float)Math.Round(i - (float)0.05, 2))
            {
                g.DrawLine(new Pen(Color.Black), 425, (float)(35 + (1 - i) * 300), 430, (float)(35 + (1 - i) * 300));
                if (i != 0 && arr.Contains(i))
                    g.DrawString(i.ToString(), label1.Font, new SolidBrush(Color.Black), 390, (float)(35 + (1 - i) * 300 - 10));
            }
            List<PointF> ans = new List<PointF>();
            for (int i = MinX; i <= MaxX; i++)
            {
                if (i == 0) ans.Add(new PointF(425, 35));
                else ans.Add(new PointF(i * 20 + 425, (float)(35 + (1 - Math.Sin(i) / i) * 300)));
                g.DrawLine(new Pen(Color.Black), i * 20 + 425, 335, i * 20 + 425, 325);
                if (i != 0 && i % 5 == 0)
                    g.DrawString(i.ToString(), label1.Font, new SolidBrush(Color.Black), i * 20 + 420, 345);
            }
            g.DrawCurve(Pens.Red, ans.ToArray());
        }
    }
}
