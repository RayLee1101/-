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

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var random = new Random(Guid.NewGuid().GetHashCode());
            txtS.Text = random.Next(0, 1).ToString();
            txtE.Text = Convert.ToString(random.Next(0,255),2).PadLeft(8,'0');
            txtM.Text = Convert.ToString(random.Next(0, Math.Pow(2,23).toInt()), 2).PadLeft(23, '0');

            txtRealNum.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var S = txtS.Text == "0" ? 1 : -1;
            var pow = Convert.ToInt32(txtE.Text, 2) - 127;
            var m = binaryConverter($"1.{txtM.Text}");

            var result = (m * S * Math.Pow(2, pow)).ToString();
            txtRealNum.Text = result;
        }

        private double binaryConverter(string value)
        {
            var split = value.Split('.').ToList();
            double result = 0;
            for (int i = split[0].Length - 1; i >= 0; i--)
            {
                var num = split[0][i].ToString().toInt();
                if(num == 1)
                {
                    result += Math.Pow(2, i);
                }
            }

            for (int i = 1; i <= split[1].Length; i++)
            {
                var num = split[1][i - 1].ToString().toInt();
                if (num == 1)
                {
                    result += Math.Pow(2, -i);
                }
            }

            return result;
        }
    }

    static class Extensions
    {
        public static int toInt(this object obj)
        {
            return Convert.ToInt32(obj);
        }
    }
}
