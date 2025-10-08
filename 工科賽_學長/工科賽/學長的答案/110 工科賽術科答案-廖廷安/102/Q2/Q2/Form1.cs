using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q2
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
            double value = random.Next(0, 10000);
            double value2 = random.Next(0, 1000000);
            textBox1.Text = ((value * value2) / 100000).ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            int i = (int)Math.Floor(Convert.ToDouble(input));
            double d = Convert.ToDouble("0." + input.Split('.').Last());
            string result = Convert.ToString(i, 2);
            result += ".";
            int t = -1;
            double ha = 0;
            while (d != 0 && ha < 10)
            {
                if (d >= Math.Pow(2, t))
                {
                    d -= Math.Pow(2, t);
                    result += "1";
                } else
                {
                    result += "0";
                }
                ha += 1;
                t -= 1;
            }
            textBox2.Text = result;
            textBox3.Text = result.TrimEnd('0');
            Console.WriteLine(result);
        }
    }
}
