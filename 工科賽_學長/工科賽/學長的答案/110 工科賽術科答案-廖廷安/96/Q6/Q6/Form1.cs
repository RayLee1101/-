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
            int E = Convert.ToInt32(textBox1.Text);
            long n = Convert.ToInt64(textBox2.Text);
            string binary = Convert.ToString(E, 2);
            string input = textBox3.Text;
            var arr = input.Select(x =>
            {
                int arc = Strings.Asc(x.ToString());
                if (arc < 0)
                {
                    arc += 65536;
                }
                long sum = 1;
                for (int i = 0; i < binary.Length; i++)
                {
                    sum = (sum * sum) % n;
                    if (binary.Substring(i, 1) == "1")
                    {
                        sum = (arc * sum) % n;
                    }
                }
                return sum.ToString().PadLeft(5, '0');
            }).ToArray();
            textBox4.Text = string.Join("", arr);
        }

        private long GetResult(long m, int e, int n)
        {
            if (e == 1)
            {
                return m % n;
            }
            if (m > n)
            {
                return GetResult(m % n, e, n);
            }
            if (e == 2)
            {
                return Convert.ToInt64(Math.Pow(m, e)) % n;
            }
            long a = 1;
            if (e % 2 != 0)
            {
                a = m;
            }
            return a * GetResult(Convert.ToInt64(Math.Pow(m, 2)), e / 2, n) % n;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int d = Convert.ToInt32(textBox8.Text);
            int n = Convert.ToInt32(textBox7.Text);
            string binary = Convert.ToString(d, 2);
            List<string> list = new List<string>();
            for (int i = 0; i < textBox5.Text.Length / 5; i++)
            {
                string s = textBox5.Text.Substring(i * 5, 5);
                long arc = Convert.ToInt64(s);
                long sum = 1;
                for (int j = 0; j < binary.Length; j++)
                {
                    sum = (sum * sum) % n;
                    if (binary.Substring(j, 1) == "1")
                    {
                        sum = (arc * sum) % n;
                    }
                }
                list.Add(Strings.Chr((int)sum).ToString());
            }
            textBox6.Text = string.Join("", list);
        }
    }
}
