using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02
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
            int sum = 0;
            string isbn10 = textBox1.Text;
            for (int i = 0; i < input.Length; i++)
                sum += (10 - i) * Convert.ToInt32(Convert.ToString(input[i]));
            string n = (11 - sum % 11).ToString();
            if (n == "10")
                n = "X";
            else if (n == "11")
                n = "0";
            textBox2.Text = isbn10.Substring(0, 3) + "-" + isbn10.Substring(3, 4) + "-" + isbn10.Substring(7, 2) + "-" + n;

            string isbn13 = "978" + textBox1.Text;
            sum = 0;
            for(int i = 0; i < isbn13.Length; i++)
            {
                if (i % 2 == 0)
                    sum += Convert.ToInt32(Convert.ToString(isbn13[i]));
                else
                    sum += Convert.ToInt32(Convert.ToString(isbn13[i])) * 3;
            }
            int num = 0;
            if(sum % 10 != 0)
                num = 10 - sum % 10;
            textBox3.Text = "978-"+isbn10.Substring(0, 3) + "-" + isbn10.Substring(3, 4) + "-" + isbn10.Substring(7, 2) + "-" + num;
        }
    }
}
