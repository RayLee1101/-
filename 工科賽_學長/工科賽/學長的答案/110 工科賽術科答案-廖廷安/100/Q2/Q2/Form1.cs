using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            var split = input.Split('/').ToList();
            int b = Convert.ToInt32(split.Last());
            string address = "";
            split = split.First().Split('.').ToList();
            for (int i = 0; i < split.Count; i++)
            {
                int a = Convert.ToInt32(split[i]);
                address += Convert.ToString(a, 2).PadLeft(8, '0');
            }
            address = address.Substring(0, b);
            address = address.PadRight(32, '0');
            int[] ip = new int[4];
            for (int i = 0; i < 4; i++)
            {
                try
                {
                    string a = address.Substring(i * 8, 8).PadRight(8, '0');
                    ip[i] = Convert.ToInt32(a, 2);
                }
                catch (Exception)
                {
                    continue;
                }
            }
            textBox2.Text = string.Join(".", ip);
            string bit = "";
            for (int i = 32 - b; i >= 0; i--)
            {
                bit += "1";
            }
            bit = bit.PadLeft(32, '0');
            for (int i = 0; i < 4; i++)
            {
                ip[i] |= Convert.ToInt32(bit.Substring(i * 8, 8), 2);
            }
            textBox3.Text = string.Join(".", ip);
            textBox4.Text = (Math.Pow(2, 32 - b) - 2).ToString();
        }
    }
}
