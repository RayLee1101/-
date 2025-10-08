using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int x = Convert.ToInt32(textBox1.Text);
            int p = Convert.ToInt32(textBox2.Text);
            int n = Convert.ToInt32(textBox3.Text);
            label4.Text = "餘數= " + GetResult(x, p, n);
        }

        private int GetResult(int x, int p, int n, int layer = 0)
        {
            if (p == 1)
            {
                return x % n;
            }
            if (x > n)
            {
                return GetResult(x % n, p, n);
            }
            if (p == 2)
            {
                return Convert.ToInt32(Math.Pow(x, p)) % n;
            }
            int a = 1;
            if (p % 2 != 0)
            {
                a = x;
            }
            return a * GetResult(Convert.ToInt32(Math.Pow(x, 2)), p / 2, n, layer + 1) % n;
        }
    }
}
