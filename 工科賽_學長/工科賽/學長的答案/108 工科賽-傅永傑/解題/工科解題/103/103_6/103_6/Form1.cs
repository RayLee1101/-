using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _103_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtX.Text = "";
            txtP.Text = "";
            txtN.Text = "";
            lblAns.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int x = int.Parse(txtX.Text);
            int p = int.Parse(txtP.Text);
            int n = int.Parse(txtN.Text);

            int t = x;
            p--;
            while(p > 1)
            {
                t = (t * t) % n;
                p /= 2;
            }

            lblAns.Text = ((t * x) % n).ToString();
        }
    }
}
