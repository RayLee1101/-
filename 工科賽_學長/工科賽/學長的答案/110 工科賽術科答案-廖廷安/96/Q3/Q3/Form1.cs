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

        private void button1_Click(object sender, EventArgs e)
        {
            int R = Convert.ToInt32(textBox1.Text);
            int G = Convert.ToInt32(textBox2.Text);
            int B = Convert.ToInt32(textBox3.Text);

            double r = R / (R + G + B);
            double g = G / (R + G + B);
            double b = B / (R + G + B);

            double h = 0;
            if (b <= g)
            {
                h = Math.Acos((0.5 * ((r - g) + (r - b))) / Math.Pow(Math.Pow(r - g, 2) + (r - b) * (g - b), 0.5));
            }
            else
            {
                h = 2 * Math.PI - Math.Acos((0.5 * ((r - g) + (r - b))) / Math.Pow(Math.Pow(r - g, 2) + (r - b) * (g - b), 0.5));
            }
            double s = 1 - 3 * new double[] { r, g, b }.Min();
            double i = (R + G + B) / (3d * 255d);
            double H = h * 180d / Math.PI;
            double S = s * 255;
            double I = i * 255;
            textBox4.Text = I.ToString();
            textBox5.Text = S.ToString();
            textBox6.Text = H.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double H = Convert.ToDouble(textBox6.Text);
            double S = Convert.ToDouble(textBox5.Text);
            double I = Convert.ToDouble(textBox4.Text);

            double h = H * Math.PI / 180d;
            double s = S / 255d;
            double i = I / 255d;

            double x = i * (1 - s);
            double y = i * (1 + (s * Math.Cos(h)) / (Math.Cos(Math.PI / 3 - h)));
            double z = 3 * (int)i - (x + y);

            double r = 0, g = 0, b = 0;
            if (h < 2 * Math.PI / 3)
            {
                b = x;
                r = y;
                g = z;
            } else if (h < Math.PI * 4 / 3)
            {
                h -= Math.PI * 2 / 3;
                y = i * (1 + (s * Math.Cos(h)) / (Math.Cos(Math.PI / 3 - h)));
                z = 3 * (int)i - (x + y);
                r = x;
                g = y;
                b = z;
            } else if (h < Math.PI * 2)
            {
                h -= Math.PI * 4 / 3;
                y = i * (1 + (s * Math.Cos(h)) / (Math.Cos(Math.PI / 3 - h)));
                z = 3 * (int)i - (x + y);
                g = x;
                b = y;
                r = z;
            }
            if (r < 0)
            {
                r = 0;
            }
            if (b < 0)
            {
                b = 0;
            }
            if (g < 0)
            {
                g = 0;
            }
            r *= 255;
            g *= 255;
            b *= 255;
            textBox1.Text = r.ToString();
            textBox2.Text = g.ToString();
            textBox3.Text = b.ToString();
        }
    }
}
