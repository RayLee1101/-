using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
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
            long a = Convert.ToInt64(textBox1.Text);
            long b = Convert.ToInt64(textBox2.Text);
            long c = Convert.ToInt64(textBox3.Text);
            textBox4.Text = mod(a, b, c) + "";
        }

        public long mod(long a,long b,long c)
        {
            string bs = Convert.ToString(b, 2);
            long s = 1;
            for (int i = bs.Length - 1; i >= 0; i--)
            {
                s = s * s % c;
                if (bs[bs.Length - i - 1] == '1')
                {
                    s = a * s % c;
                }
            }
            return s;
        }
    }
}
