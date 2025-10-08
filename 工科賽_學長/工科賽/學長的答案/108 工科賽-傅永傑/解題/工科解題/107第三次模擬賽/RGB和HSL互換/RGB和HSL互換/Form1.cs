using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RGB和HSL互換
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtHue_KeyUp(object sender, KeyEventArgs e)
        {
            double H = 0;
            double.TryParse(txtHue.Text, out H);
            double S = 0;
            double.TryParse(txtSaturation.Text, out S);
            S = S / 100;
            double L = 0;
            double.TryParse(txtLightness.Text, out L);
            L = L / 100;
            if (S == 0)
            {
                txtRed.Text = (L / 100 * 255).ToString("0");
                txtGreen.Text = (L / 100 * 255).ToString("0");
                txtBlue.Text = (L / 100 * 255).ToString("0");
            }
            else
            {
                double C = (1 - Math.Abs(2 * L - 1)) * S;
                double X = C * (1 - Math.Abs((H / (double)60) % 2 - 1));
                double m = L - C / 2;
                double R2 = 0;
                double G2 = 0;
                double B2 = 0;
                if (H >= 0 && H < 60)
                {
                    R2 = C;
                    G2 = X;
                    B2 = 0;
                }
                else if (H >= 60 && H < 120)
                {
                    R2 = X;
                    G2 = C;
                    B2 = 0;
                }
                else if (H >= 120 && H < 180)
                {
                    R2 = 0;
                    G2 = C;
                    B2 = X;
                }
                else if (H >= 180 && H < 240)
                {
                    R2 = 0;
                    G2 = X;
                    B2 = C;
                }
                else if (H >= 240 && H < 300)
                {
                    R2 = X;
                    G2 = 0;
                    B2 = C;
                }
                else if (H >= 300 && H < 360)
                {
                    R2 = C;
                    G2 = 0;
                    B2 = X;
                }
                double r = ((R2 + m) * 255);
                double g = ((G2 + m) * 255);
                double b = ((B2 + m) * 255);
                if (r > 255)
                    r = 255;
                if (g > 255)
                    g = 255;
                if (b > 255)
                    b = 255;
                txtRed.Text = r.ToString("0");
                txtGreen.Text = g.ToString("0");
                txtBlue.Text = b.ToString("0");
                lblRed.BackColor = Color.FromArgb((int)r, 0, 0);
                lblGreen.BackColor = Color.FromArgb(0, (int)g, 0);
                lblBlue.BackColor = Color.FromArgb(0, 0, (int)b);
                lblColor.BackColor = Color.FromArgb((int)r, (int)g, (int)b);
            }
        }

        private void txtRed_KeyUp(object sender, KeyEventArgs e)
        {
            double r = 0;
            double.TryParse(txtRed.Text, out r);
            if (r > 255)
                r = 255;
            double g = 0;
            double.TryParse(txtGreen.Text, out g);
            if (g > 255)
                g = 255;
            double b = 0;
            double.TryParse(txtBlue.Text, out b);
            if (b > 255)
                b = 255;
            lblRed.BackColor = Color.FromArgb((int)r, 0, 0);
            lblGreen.BackColor = Color.FromArgb(0, (int)g, 0);
            lblBlue.BackColor = Color.FromArgb(0, 0, (int)b);
            lblColor.BackColor = Color.FromArgb((int)r, (int)g, (int)b);

            double R2 = r / 255;
            double G2 = g / 255;
            double B2 = b / 255;

            double Cmax = new double[] { R2, G2, B2 }.Max();
            double Cmin = new double[] { R2, G2, B2 }.Min();
            double triangle = Cmax - Cmin;

            double H = 0;
            if (triangle != 0)
            {
                if (Cmax == R2)
                    H = ((double)60 / (double)180 * Math.PI) * (((G2 - B2) / triangle) % 6);
                else if (Cmax == G2)
                    H = ((double)60 / (double)180 * Math.PI) * (((B2 - R2) / triangle) + 2);
                else if (Cmax == B2)
                    H = ((double)60 / (double)180 * Math.PI) * (((R2 - G2) / triangle) + 4);
            }
            txtHue.Text = (H * 180 / Math.PI).ToString("0");
            double S = 0;
            double L = ((Cmax + Cmin) / 2);
            if (triangle != 0)
                S = triangle / (1 - Math.Abs(2 * L - 1));
            txtSaturation.Text = Math.Round((S * 100), 1).ToString("0");
            txtLightness.Text = Math.Round((L * 100), 1).ToString("0");
        }
    }
}
