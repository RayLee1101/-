using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 廖廷安_Q2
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
            string abc = "qwertyuiopasdfghjklzxcvbnm";
            string num = "0123456789";
            var split = input.ToCharArray().Select(x => x.ToString()).ToList();
            int a = 0;
            int n = 0;
            split.ForEach(x =>
            {
                if (abc.IndexOf(x) != -1)
                {
                    a += 1;
                }
                else if (num.IndexOf(x) != -1)
                {
                    n += 1;
                }
            });
            lb_diff_length.Text = $"{a}, {n}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            string abc = "qwertyuiopasdfghjklzxcvbnm";
            string num = "0123456789";
            var split = input.ToCharArray().Select(x => x.ToString()).ToList();
            int a = 0;
            int n = 0;
            split.ForEach(x =>
            {
                if (abc.IndexOf(x) != -1)
                {
                    a += 1;
                }
                else if (num.IndexOf(x) != -1)
                {
                    n += 1;
                }
            });

            int score = 0;
            if (a > 0 && n > 0)
            {
                score += 1;
            }
            if (a > n)
            {
                score += 1;
            }
            if (input.Length >= 12)
            {
                score += 1;
            }
            lb_result.Text = score == 3 ? "strong" : "weak";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            lb_result.Text = "";
            lb_diff_length.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
