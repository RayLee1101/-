using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comCalculate_Click(object sender, EventArgs e)
        {
            int a = Convert.ToInt32(txtA.Text);
            int b = Convert.ToInt32(txtB.Text);
            int c = Convert.ToInt32(txtC.Text);
            lblFunction.Text = "";
            txtX1.Text = "";
            txtX2.Text = "";

            if (a == 0 && b == 0 && c == 0)
            {
                lblFunction.Text = "";
                txtX1.Text = "無限多解";
                return;
            }

            if (a == 0 && b == 0 && c != 0)
            {
                txtX1.Text = "無解";
                lblFunction.Text = $"({a})x2+({b})x+({c})=0";
                return;
            }

            if (a == 0 && b != 0)
            {
                txtX2.Text = "只有一解";
                txtX1.Text = $"{-1d * (double)c / (double)b}";
                return;
            }

            double x = -1d * b;
            double y = Math.Pow(b, 2) - (4 * a * c);
            double z = 2d * a;
            if (a != 0 && b != 0 && y == 0)
            {
                double r1 = x / z;
                txtX1.Text = $"{r1}";
                txtX2.Text = "同根";
                return;
            }

            if (a != 0 && b != 0 && y > 0)
            {
                double r1 = (x + Math.Sqrt(y)) / z;
                double r2 = (x - Math.Sqrt(y)) / z;
                txtX1.Text = $"{r1}";
                txtX2.Text = $"{r2}";
                return;
            }

            if (a != 0 && b != 0 && y < 0)
            {
                txtX1.Text = $"{(x / z).ToString("0.00")}+{(Math.Sqrt(y * -1d) / z).ToString("0.00")}i";
                txtX2.Text = $"{(x / z).ToString("0.00")}-{(Math.Sqrt(y * -1d) / z).ToString("0.00")}i";
            }
        }
    }
}
