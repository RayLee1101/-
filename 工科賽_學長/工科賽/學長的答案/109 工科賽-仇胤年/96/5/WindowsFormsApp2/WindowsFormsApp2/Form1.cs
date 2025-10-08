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

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int ie = Convert.ToInt32(textBox1.Text);
            int im = Convert.ToInt32(textBox2.Text);
            string data = textBox3.Text;
            string o = "";
            for(int i = 0; i <= data.Length - 1; i++)
            {
                int c = Strings.Asc(data[i]);
                if(c < 0)
                {
                    c += 65536;
                }
                long cc = mod(c,ie,im);
                string a = (cc + "").PadLeft(5,'0');
                o += a;
            }
            textBox4.Text = o;
        }

        public long mod(long a, long b, long c)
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

        private void button2_Click(object sender, EventArgs e)
        {
            int ie = Convert.ToInt32(textBox8.Text);
            int im = Convert.ToInt32(textBox7.Text);
            string data = textBox6.Text;
            string o = "";
            for(int i = 0; i < data.Length; i+=5)
            {
                string p = data.Substring(i, 5);
                long v = Convert.ToInt64(p);
                int vi = (int)mod(v,ie,im);
                o += Strings.Chr(vi);
            }
            textBox5.Text = o;
        }
    }
}
