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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double input = Convert.ToDouble(textBox1.Text);
            string sign = input > 0 ? "0" : "1";
            input = Math.Abs(input);
            int integer = Convert.ToInt32(Math.Floor(input));
            double fraction = input % 1;
            string strInt = Convert.ToString(integer, 2);
            if (strInt.Length > 15)
            {
                textBox2.Text = "overflow";
                return;
            }
            strInt = strInt.PadLeft(15, '0');

            string strFra = "";
            int curr = -1;
            while (fraction > 0)
            {
                if (Math.Pow(2, curr) <= fraction)
                {
                    strFra += "1";
                    fraction -= Math.Pow(2, curr);
                } else
                {
                    strFra += "0";
                }
                curr -= 1;
            }
            if (strFra.Length > 8)
            {
                textBox2.Text = "overflow";
                return;
            }
            strFra = strFra.PadRight(8, '0');
            textBox2.Text = $"{sign}{strInt}.{strFra}";
        }
    }
}
