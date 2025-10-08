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

namespace _06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int E = Convert.ToInt32(E1.Text);
            int N = Convert.ToInt32(N1.Text);
            byte[] unicode = Encoding.Unicode.GetBytes(textBox3.Text);
            string ans = "";
            foreach(byte b in unicode)
            {
                if(b != 0)
                {
                    int M = Convert.ToInt32(b);
                    ans += BigInteger.ModPow(M, E, N);
                }
            }
            textBox4.Text = ans;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int E = Convert.ToInt32(E2.Text);
            int N = Convert.ToInt32(N2.Text);
            
        }
    }
}
