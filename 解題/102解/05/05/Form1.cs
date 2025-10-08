using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _05
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int m = Convert.ToInt32(textBox1.Text);
            int n = Convert.ToInt32(textBox2.Text);
            int res = Convert.ToInt32(textBox3.Text);
            if(m * n == res)
            {
                label6.Text = "Very Good!";
            }
            else
            {
                label5.Text = "is wrong";
                label7.Text = $"(1){m}+{n % 10}={m + n % 10}\r\n";
                label8.Text = $"(2){m + n % 10}X{m - m % 10}={(m + n % 10) * (m - m % 10)}";
                label9.Text = $"(3){m % 10 }X{n % 10}={m % 10 * n % 10}";
                label10.Text = $"(4){(m + n % 10) * (m - m % 10)}+{m % 10 * n % 10}={m * n}";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label5.Text = ""; label6.Text = ""; label7.Text = ""; label8.Text = ""; label9.Text = ""; label10.Text = "";
            textBox1.Text = ""; textBox2.Text = ""; textBox3.Text = "";
        }
    }
}
