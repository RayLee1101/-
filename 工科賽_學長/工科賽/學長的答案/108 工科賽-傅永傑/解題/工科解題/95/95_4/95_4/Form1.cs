using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _95_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comCalculate_Click(object sender, EventArgs e)
        {
            double A = double.Parse(txtA.Text);
            double B = double.Parse(txtB.Text);
            double C = double.Parse(txtC.Text);
            lblFunction.Text = $"{A}x²+{B}x+{C}=0";
            if(A == 0 && B == 0 && C != 0)
            {
                txtX1.Text = "無解";
                txtX2.Text = "";
                return;
            }
            if (A == 0 && B == 0 && C == 0)
            {
                txtX1.Text = "無限多組解";
                txtX2.Text = "";
                return;
            }
            if(A == 0 && B != 0)
            {
                txtX2.Text = "只有一解";
                txtX1.Text = Math.Round((-C / B), 2).ToString("0.00");
                return;
            }
            if (Math.Pow(B, 2) - 4 * A * C == 0)
            {
                txtX2.Text = "同根";
                txtX1.Text = Math.Round((-B / (2 * A)), 2).ToString("0.00");
            }
            else if(Math.Pow(B, 2) - 4 * A * C > 0)
            {
                double x1 = (-B + Math.Sqrt(Math.Pow(B, 2) - 4 * A * C)) / 2 * A;
                double x2 = (-B - Math.Sqrt(Math.Pow(B, 2) - 4 * A * C)) / 2 * A;
                if(x1 == x2)
                {
                    txtX1.Text = Math.Round(x1, 2).ToString("0.00");
                    txtX2.Text = "同根";
                }
                else
                {
                    txtX1.Text = Math.Round(x1, 2).ToString("0.00");
                    txtX2.Text = Math.Round(x2, 2).ToString("0.00");
                }
            }
            else if (Math.Pow(B, 2) - 4 * A * C < 0)
            {
                double x11 = (-B / (2 * A));
                double x12 = (Math.Sqrt(4 * A * C - Math.Pow(B, 2)) / (2 * A));
                txtX1.Text = Math.Round(x11, 2).ToString("0.00") + "+" + Math.Round(x12, 2).ToString("0.00") + "i";
                txtX2.Text = Math.Round(x11, 2).ToString("0.00") + "-" + Math.Round(x12, 2).ToString("0.00") + "i";
            }
        }
    }
}
