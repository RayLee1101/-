using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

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
            label4.Text = "";
            decimal input_num = numericUpDown1.Value;
            string input = Convert.ToString(input_num);
            int num = 0;
            for (int i = input.Length - 1; i >= 0; i--)
            {
                if(num % 3 == 0 && num != 0)
                    label4.Text = input[i] + "," + label4.Text;
                else
                    label4.Text = input[i] + label4.Text;
                num++;
            }
            label5.Text = NumberToChinese((int)input_num);
            int number = 12345;
            string chineseNumber = NumberToChinese(number);
            MessageBox.Show(chineseNumber);

        }
        static string NumberToChinese(int number)
        {
            CultureInfo culture = new CultureInfo("zh-TW", false);
            return string.Format(culture, "{0:N0}", number);
        }
    }
}
