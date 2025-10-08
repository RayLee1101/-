using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            float time = (float)Convert.ToDouble(textBox1.Text);
            int inputF = Convert.ToInt32(textBox2.Text);
            int outputF = Convert.ToInt32(textBox3.Text);
            int hei = Convert.ToInt32(textBox4.Text);

            List<PointF> pointFs = new List<PointF>();
            float centerY = pictureBox1.Size.Height / 2f;
            for (float t = 0; t < 20; t += time)
            {
                float y = (float)(Math.Cos(outputF * t) * hei * Math.Cos(inputF * t));
                pointFs.Add(new PointF(pictureBox1.Size.Width / 20f * t, centerY - (centerY / hei * y)));
            }
            pictureBox1.CreateGraphics().Clear(Color.White);
            pictureBox1.CreateGraphics().DrawLines(Pens.Black, pointFs.ToArray());
        }
    }
}
