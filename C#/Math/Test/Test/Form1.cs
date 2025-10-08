using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1 = (double)(numericUpDown1.Value);
            double num2 = (double)(numericUpDown2.Value);
            int max = 1;
            int min = (int)(num1);
            for(int i = 2; i < num1; i++)
            {
                if (num1 % i == 0 && num2 % i == 0)
                {
                    max = i;
                }
            }
            label6.Text = max.ToString();
            while (min % num1 == 0 && min % num2 == 0)
            {
                min++;
            }
            label7.Text = min.ToString();
            for(int i = 2; i <= num2; i++)
            {
                while (num2 % i == 0 && num1 % i == 0)
                {
                    num2 /= i;
                    num1 /= i;
                }
            }
            label8.Text = num1 + " / " + num2;
        }
    }
}
