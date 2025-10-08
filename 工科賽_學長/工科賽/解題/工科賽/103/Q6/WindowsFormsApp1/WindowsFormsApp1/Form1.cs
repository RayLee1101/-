using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var x = int.Parse(txtX.Text);
            var p = int.Parse(txtP.Text);
            var n = BigInteger.Parse(txtN.Text);
            var bigInteger = BigInteger.Pow(x, p) % n;
            label2.Text = bigInteger.ToString();
        }
    }
}
