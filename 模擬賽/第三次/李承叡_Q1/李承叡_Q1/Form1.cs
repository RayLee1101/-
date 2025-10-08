using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 李承叡_Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public string symbol = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        public string symbol2 = "abcdefghijklmnopqrstuvwxyz";

        private void button1_Click(object sender, EventArgs e)
        {
            textBox4.Text = "";
            int a = Convert.ToInt32(textBox1.Text);
            int b = Convert.ToInt32(textBox2.Text);
            foreach(char c in textBox3.Text)
            {
                bool big = true;
                int num = symbol.IndexOf(c);
                if(num == -1)
                {
                    big = false;
                    num = symbol2.IndexOf(c);
                }
                int r = (a * num + b) % 26;
                if(big)
                    textBox4.Text += symbol.Substring(r,1);
                else
                    textBox4.Text += symbol2.Substring(r, 1);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox3.Text = "";
            int a = Convert.ToInt32(textBox1.Text);
            int b = Convert.ToInt32(textBox2.Text);
            foreach (char c in textBox4.Text)
            {
                bool big = true;
                int num = symbol.IndexOf(c);
                if(num == -1)
                {
                    big = false;
                    num = symbol2.IndexOf(c);
                }
                int r = 0;
                for (int x = 0; x < 26; x++)
                    if ((a * x + b) % 26 == num) r = x;
                if(big)
                    textBox3.Text += symbol.Substring(r, 1);
                else
                    textBox3.Text += symbol2.Substring(r, 1);
            }
        }
    }
}
