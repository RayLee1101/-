using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button2_Click(sender, e);
            int a = Convert.ToInt32(textBox1.Text);
            int b = Convert.ToInt32(textBox2.Text);
            string[] str = new string[] { "0","1","2","3","4","5","6","7","8","9","A","B","C", "D", "E", "F","G", "H", "I", "J" };
            while(a != 0)
            {
                int c = a % b;
                a /= b;
                if(c < 0)
                {
                    c += Math.Abs(b);
                    a++;
                }
                textBox3.Text = str[c] + " " + textBox3.Text;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }

    }
}
