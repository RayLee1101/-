using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            textBox1.Text = random.Next(0, 1).ToString();
            textBox2.Text = Convert.ToString(random.Next(0, 256), 2).PadLeft(8, '0');
            textBox3.Text = Convert.ToString(random.Next(0, Convert.ToInt32(Math.Pow(2, 23))), 2).PadRight(23, '0');
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int a = textBox1.Text == "0" ? 1 : -1;
            int b = Convert.ToInt32(textBox2.Text, 2) - 127;
            string c = "1." + textBox3.Text;
            c = (BinaryConverter(c) * Math.Pow(2, b) * a).ToString();
            textBox4.Text = c;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private double BinaryConverter(string binary)
        {
            int pointIndex = binary.IndexOf(".");
            double result = 0;
            for (int i = pointIndex; i > pointIndex - binary.Length; i--)
            {
                string s = binary.Substring(pointIndex - i, 1);
                if (i > 0 && s == "1")
                {
                    result += Math.Pow(2, i - 1);
                }
                else if (i < 0 && s == "1")
                {
                    result += Math.Pow(2, i);
                }
            }
            return result;
        }
    }
}
