using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _96_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int R = int.Parse(txtR.Text);
            int G = int.Parse(txtG.Text);
            int B = int.Parse(txtB.Text);
            double r = R / (R + G + B);
            double g = G / (R + G + B);
            double b = B / (R + G + B);
            double h = 0;
            if(b <= g)
                h = Math.Acos((0.5 * ((r - g) + (r - b))) / Math.Pow(Math.Pow(r - g, 2) + (r - b) * (g - b), 1 / 2));
            else
                h = (2 * Math.PI) - Math.Acos((0.5 * ((r - g) + (r - b))) / Math.Pow(Math.Pow(r - g, 2) + (r - b) * (g - b), 1 / 2));
            double s = 1 - 3 * (new double[] { r, g, b }).Min();
            double i = (double)(R + G + B) / (3 * 255);
            double H = h * 180 / Math.PI;
            double S = s * 255;
            double I = i * 255;
            txtH.Text = H.ToString();
            txtS.Text = S.ToString();
            txtI.Text = I.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            float H = float.Parse(txtH.Text);
            float S = float.Parse(txtS.Text);
            float I = float.Parse(txtI.Text);
            if (H < 120)
            {
            }
            else if (H >= 120 && H < 240)
            {
                H -= 120;
            }
            else if(H >= 240 && H < 360)
            {   
                H -= 240;
            }
            float i = I / 255;
            float s = S / 255;
            float h = (float)(H * Math.PI / 180);
            int x = (int)(i * (1 - s));
            int y = (int)(i * (1 + (s * Math.Cos(h) / Math.Cos(Math.PI / 3 - h))));
            int z = 3 * (int)i - (x + y);
            float r = 0;
            float g = 0;
            double b = 0;
            if(int.Parse(txtH.Text) < 120)
            {
                b = x;
                r = y;
                g = z;
            }
            else if(int.Parse(txtH.Text) >= 120 && int.Parse(txtH.Text) < 240)
            {
                r = x;
                g = y;
                b = z;
            }
            else if (int.Parse(txtH.Text) >= 240 && int.Parse(txtH.Text) < 360)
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
            txtR.Text = (r).ToString();
            txtG.Text = (g).ToString();
            txtB.Text = (b).ToString();
        }
    }
}
