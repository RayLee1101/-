using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _97_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ans = "";
            double data = double.Parse(txtReal.Text);
            if (data < 0)
                ans = "1";
            else
                ans = "0";
            data = Math.Abs(data);
            ans += Convert.ToString((int)Math.Floor(data), 2).PadLeft(15, '0');
            ans += ".";
            double decimals = data % 1;
            while(decimals != 0)
            {
                decimals *= 2;
                if (decimals >= 1.0)
                {
                    ans += "1";
                    decimals -= Math.Floor(decimals);
                }
                else
                    ans += "0";
            }
            if (ans.Length > 24)
                txtBinary.Text = "overflow";
            else
                txtBinary.Text = ans.PadRight(25, '0');
        }
    }
}
