using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03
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
            if(b <= g)  
                h = Math.Acos((0.5 * ((r - g) + (r - b))) / Math.Pow(Math.Pow(r - g, 2) + (r - b) * (g - b), 0.5));
            else
                h = (2 * Math.PI) - Math.Acos(0.5 * ((r - g) + (r - b)) / Math.Pow((Math.Pow(r - g, 2) + (r - b) * (g - b)), 0.5));
            double s =  1 - 3 * Math.Min(r, Math.Min(g, b));
            double i = (double)(R+G+B) / (3 * 255);

            double H = h * 180 / Math.PI;
            double S = s * 255;
            double I = i * 255; 
            textBox4.Text = H.ToString();
            textBox5.Text = S.ToString();
            textBox6.Text = I.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            float H = float.Parse(textBox4.Text);
            float S = float.Parse(textBox5.Text);
            float I = float.Parse(textBox6.Text);

            if (H >= 120 && H < 240)
            {
                H -= 120;
            }
            else if (H >= 240 && H < 360)
            {
                H -= 240;
            }

            float h = (float)(H * Math.PI / 180);
            float s = S / 255;
            float i = I / 255;

            int x = (int)(i * (1 - s));
            int y = (int)(i * (1 + (s * Math.Cos(h) / Math.Cos(Math.PI / 3 - h))));
            int z = 3 * (int)i - (x + y);
            
            double r = 0, g = 0, b = 0;
            if (int.Parse(textBox4.Text) < 120)
            {
                b = x;
                r = y;
                g = z;
            }
            else if (int.Parse(textBox4.Text) >= 120 && int.Parse(textBox4.Text) < 240)
            {
                r = x;
                g = y;
                b = z;
            }
            else if (int.Parse(textBox4.Text) >= 240 && int.Parse(textBox4.Text) < 360)
            {
                g = x;
                b = y;
                r = z;
            }
            r *= 255;
            g *= 255;
            b *= 255;
            if (r > 255)
                r = 255;
            else if (r < 0)
                r = 0;
            if (g > 255)
                g = 255;
            else if (g < 0)
                g = 0;
            if (b > 255)
                b = 255;
            else if (b < 0)
                b = 0;
            textBox1.Text = r.ToString();
            textBox2.Text = g.ToString();
            textBox3.Text = b.ToString();

        }
    }
}
