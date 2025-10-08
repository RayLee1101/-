using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Numerics;

namespace _05
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BigInteger a = BigInteger.Parse(textBox1.Text);
            BigInteger b = BigInteger.Parse(textBox2.Text);
            BigInteger c = BigInteger.Parse(textBox3.Text);

            BigInteger ans = BigInteger.ModPow(a,b,c);
            textBox4.Text = ans.ToString();
        }
    }
}
