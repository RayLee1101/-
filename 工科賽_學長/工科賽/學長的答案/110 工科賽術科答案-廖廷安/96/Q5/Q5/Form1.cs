using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int a = Convert.ToInt32(textBox1.Text);
            int b = Convert.ToInt32(textBox2.Text);
            int c = Convert.ToInt32(textBox3.Text);
            textBox4.Text = GetResult(a, b, c).ToString();
        }

        private long GetResult(long a, int b, int c, int layer = 0)
        {
            if (b == 1)
            {
                return a % c;
            }
            if (a > c)
            {
                return GetResult(a % c, b, c);
            }
            if (b == 2)
            {
                return Convert.ToInt64(Math.Pow(a, b)) % c;
            }
            long x = 1;
            if (b % 2 != 0)
            {
                x = a;
            }
            return x * GetResult(Convert.ToInt64(Math.Pow(a, 2)), b / 2, c, layer + 1) % c;
        }
    }
}
