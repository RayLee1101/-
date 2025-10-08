using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _96_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int A = int.Parse(txtA.Text);
            int B = int.Parse(txtB.Text);
            int C = int.Parse(txtC.Text);
            double S = 1;
            string B_binary = Convert.ToString(B, 2);
            for (int i = 0; i < B_binary.Length; i++)
            {
                S = (S * S) % C;
                if (B_binary[i] == '1')
                    S = (A * S) % C;
            }
            txtAns.Text = S.ToString();
        }
    }
}
