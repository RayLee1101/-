using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Graphics graphics = pictureBox1.CreateGraphics();
            graphics.Clear(Color.White);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics graphics = pictureBox1.CreateGraphics();
            graphics.Clear(Color.White);
            float centerY = pictureBox1.Size.Height / 2f;
            graphics.DrawLine(Pens.Black, new PointF(0, centerY), new PointF(pictureBox1.Size.Width, centerY));
            float dy = pictureBox1.Size.Height / 4f;
            float dx = pictureBox1.Size.Width / ((float)Math.PI * 2f);
            List<PointF> pointFs = new List<PointF>();
            for (float i = 0; i <= (float)Math.PI * 2f; i+=0.1f)
            {
                float value = 0;
                if (radioButton1.Checked)
                {
                    value = (float)Math.Sin(i);
                } else
                {
                    value = (float)Math.Cos(i);
                }
                pointFs.Add(new PointF(i * dx, centerY - value * dy));
            }
            graphics.DrawCurve(Pens.Black, pointFs.ToArray());
        }
    }
}
