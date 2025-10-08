using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _101_1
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
            g.TranslateTransform((float)pb.Width / 2, (float)pb.Height / 2);
            g.RotateTransform(45F);
            g.TranslateTransform(-((float)pb.Width / 4), -((float)pb.Height / 4));
            int x1 = Convert.ToInt32(txtfirst.Text);
            int x2 = Convert.ToInt32(txtsecond.Text);
            for (int i = 0; i < Math.Floor((double)x1 / 10); i++)
            {
                g.DrawLine(Pens.Red, 10 + (5 * i), 0, 10 + (5 * i), 100);
            }
            for (int i = 0; i < Math.Floor((double)x1 % 10); i++)
            {
                g.DrawLine(Pens.Red, 60 + (5 * i), 0, 60 + (5 * i), 100);
            }
            for (int i = 0; i < Math.Floor((double)x2 % 10); i++)
            {
                g.DrawLine(Pens.Blue, 0, 10 + (5 * i), 100, 10 + (5 * i));
            }
            for (int i = 0; i < Math.Floor((double)x2 / 10); i++)
            {
                g.DrawLine(Pens.Blue, 0, 95 - (5 * i), 100, 95 - (5 * i));
            }
        }
    }
}
