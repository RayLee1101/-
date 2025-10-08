using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace _96_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double E = double.Parse(txtE1.Text);
            double N = double.Parse(txtN1.Text);
            string E_binary = Convert.ToString((int)E, 2);
            string ans = "";
            for (int i = 0; i < txtM1.Text.Length; i++)
            {
                int num = Strings.Asc(txtM1.Text[i]);
                if (num < 0)
                    num += 65536;
                double S = 1;
                for (int j = 0; j < E_binary.Length; j++)
                {
                    S = (S * S) % N;
                    if (E_binary[j] == '1')
                        S = (num * S) % N;
                }
                ans += S.ToString().PadLeft(5, '0');
            }
            txtC1.Text = ans.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double D = double.Parse(txtD2.Text);
            double N = double.Parse(txtN2.Text);
            string D_binary = Convert.ToString((int)D, 2);
            string ans = "";
            for (int i = 0; i < (txtC2.Text.Length / 5); i++)
            {
                double data = double.Parse(txtC2.Text.Substring(i * 5, 5));
                double S = 1;
                for (int j = 0; j < D_binary.Length ; j++)
                {
                    S = (S * S) % N;
                    if (D_binary[j] == '1')
                        S = (data * S) % N;
                }
                ans += Strings.Chr((int)S).ToString();
            }
            txtM2.Text = ans;
        }
    }
}
