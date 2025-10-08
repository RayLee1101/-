using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
            Random r = new Random();
            textBox1.Text = r.Next(0,2)+"";
            string a = "";
            for(int i = 1; i <= 8; i++)
            {
                a += r.Next(0,2);
            }
            textBox2.Text = a;
            a = "";
            for (int i = 1; i <= 23; i++)
            {
                a += r.Next(0, 2);
            }
            textBox3.Text = a;
            textBox4.Text = "";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int value = textBox1.Text == "1" ? -1 : 1;
            int m = (int)Math.Pow(2, Convert.ToInt32(textBox2.Text, 2) - 127);
            string data = textBox3.Text;
            data = new string(data.Reverse().ToArray());
            data = data.Substring(data.IndexOf("1"));
            data = new string(data.Reverse().ToArray());
            int k1 = Convert.ToInt32(data, 2);
            double k3 = (k1 / Math.Pow(2, data.Length));
            k3 += 1;
            double k2 = k3 * m;
            k2 = k2 * value;
            textBox4.Text = k2.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            System.Environment.Exit(0);
        }
    }
}
