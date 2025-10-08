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
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double diff = Math.Abs(Convert.ToDouble(textBox1.Text) - Convert.ToDouble(textBox2.Text));
            int maxValue = Convert.ToInt32(diff * Math.Pow(10, Convert.ToInt32(textBox3.Text)));
            int times = 0;
            while (Math.Pow(2, times) < maxValue)
            {
                times += 1;
            }

            string input = textBox4.Text;
            string format = "0.";
            for (int i = 0; i < Convert.ToInt32(textBox3.Text); i++)
            {
                format += "0";
            }
            if (input.IndexOf(".") == -1)
            {
                int value = Convert.ToInt32(input, 2);
                double result = Convert.ToDouble(textBox1.Text) + value * diff / (Math.Pow(2, times) - 1);
                lb_ans.Text = "Ans = " + result.ToString(format);
            }
            else
            {
                double value = Convert.ToDouble(input);
                value -= Convert.ToDouble(textBox1.Text);
                double a = (Math.Pow(2, times) - 1) / diff;
                value *= a;
                value = Math.Ceiling(value);
                Console.WriteLine(Convert.ToString(Convert.ToInt32(value), 2));
                lb_ans.Text = "Ans = " + Convert.ToString(Convert.ToInt32(value), 2);
            }
        }

        private double BinaryToDouble(string input)
        {
            double sum = 0d;
            for (int i = 0; i < input.Length; i++)
            {
                if (input.Substring(i, 1) == "1")
                {
                    sum += Math.Pow(2, (i - 1) * -1);
                }
            }
            return sum;
        }
    }
}
