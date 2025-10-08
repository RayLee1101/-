using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _93_7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<PointF> data = new List<PointF>();
            float time = float.Parse(txtTime.Text);
            float input_percent = float.Parse(txtInput.Text);
            float load_percent = float.Parse(txtLoad.Text);
            float amplitude = float.Parse(txtAmplitude.Text);

            for (float i = 0; i < 10; i += time)
            {
                float k = (float)(Math.Cos(input_percent * i) * amplitude * Math.Cos(load_percent * i));
                data.Add(new PointF(480 * i / 10, 55 - (55 / amplitude * k) + 20));
            }
            Graphics g = pb.CreateGraphics();
            g.Clear(Color.White);
            g.DrawLines(Pens.Black, data.ToArray());
        }
    }
}
