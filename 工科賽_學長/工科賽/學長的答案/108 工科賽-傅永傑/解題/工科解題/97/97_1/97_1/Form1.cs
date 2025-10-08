using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _97_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = pb.CreateGraphics();
            g.DrawLine(Pens.Black, 475, 30, 475, 270);
            int Maxx = int.Parse(txtMax.Text);
            int Minx = int.Parse(txtMin.Text);
            List<PointF> ans = new List<PointF>();
            for (double i = Minx; i <= Maxx; i += 1)
            {
                if (i == 0)
                    ans.Add(new PointF(475, 30));
                else
                    ans.Add(new PointF((float)i * 20 + 475, 230 - ((float)((Math.Sin(i) / i) * 160))));
                if(i != 0 && i % 5 == 0)
                    g.DrawString(i.ToString(), label1.Font, Brushes.Black, (float)i * 20 + 475, 240);
                g.DrawLine(Pens.Black, (float)i * 20 + 475, 235, (float)i * 20 + 475, 225);
            }
            float[] draw = new float[] { 1,0.8f,0.6f,0.4f,0.2f,-0.2f };
            for (float i = 1; i >= -0.2f; i = (float)Math.Round(i - (float)0.05, 2))
            {
                if(Array.IndexOf(draw, i) != -1)    
                    g.DrawString(i.ToString(), label1.Font, Brushes.Black, 450, 225 - (i * 200));
                g.DrawLine(Pens.Black, 470, 230 - (i * 200), 480, 230 - (i * 200));
            }
            g.DrawLine(Pens.Black, Minx * 20 + 475, 230, Maxx * 20 + 475, 230);
            g.DrawCurve(Pens.Red, ans.ToArray());
        }
    }
}
