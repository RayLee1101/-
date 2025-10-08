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
        int errorTimes = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            if (textBox1.Text == "***")
            {
                errorTimes = 0;
                textBox1.ForeColor = Color.Black;
                textBox1.Text = "";
                textBox2.Text = "";
                return;
            }
            else if (errorTimes >= 3)
            {
                textBox1.ForeColor = Color.Red;
                textBox1.Text = "???";
                MessageBox.Show("輸入超過3次");
                return;
            }
            if (input.ToCharArray().Any(x => "0123456789".IndexOf(x) == -1))
            {
                errorTimes += 1;
                MessageBox.Show("輸入錯誤");
                return;
            }
            int inp = Convert.ToInt32(input);
            if (inp < 1 || inp > 10)
            {
                errorTimes += 1;
                MessageBox.Show("輸入錯誤");
                return;
            }
            textBox2.Text = "";

            for (int i = 0; i < inp; i++)
            {
                for (int j = 0; j < i + 1; j++)
                {
                    if (j == 0)
                    {
                        textBox2.Text += (inp - i).ToString();
                    }
                    else
                    {
                        textBox2.Text += "1";
                    }
                    textBox2.Text += " ";
                }
                textBox2.Text += "\r\n";
            }
        }
    }
}
