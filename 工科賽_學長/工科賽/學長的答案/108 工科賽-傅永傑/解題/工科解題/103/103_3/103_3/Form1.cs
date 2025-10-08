using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _103_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random ra = new Random();
            txtb1.Text = "";
            txtb2.Text = "";
            for(int i = 0;i<8;i++)
            {
                txtb1.Text += ra.Next(0,2).ToString();
                txtb2.Text += ra.Next(0,2).ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int first1 = txtb1.Text[0].ToString() != "0" ? -1 : 1;
            int first2 = txtb2.Text[0].ToString() != "0" ? -1 : 1;
            string second1 = txtb1.Text.Substring(1, txtb1.Text.Length - 1);
            string second2 = txtb2.Text.Substring(1, txtb2.Text.Length - 1);
            int sum = (first1 == 1 ? convert(second1) : convert(second1) - 128) + (first2 == 1 ? convert(second2) : convert(second2) - 128);
            string data = Convert.ToString(sum, 2).PadLeft(8, '0').Substring(Convert.ToString(sum, 2).PadLeft(8, '0').Length - 8);
            txtb3.Text = data;
            lblTip.Text = "";
            if (data[0].ToString() == "1" && first1 == 1 && first2 == 1)
            {
                lblTip.Text = "overflow";
            }
            else if (data[0].ToString() == "0" && first1 == -1 && first2 == -1)
            {
                lblTip.Text = "underflow";
            }
        }

        int convert(string text)
        {
            return Convert.ToInt32(text, 2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int first1 = txtb1.Text[0].ToString() != "0" ? -1 : 1;
            int first2 = txtb2.Text[0].ToString() != "0" ? -1 : 1;
            int first3 = txtb3.Text[0].ToString() != "0" ? -1 : 1;
            string second1 = txtb1.Text.Substring(1, txtb1.Text.Length - 1);
            string second2 = txtb2.Text.Substring(1, txtb2.Text.Length - 1);
            string second3 = txtb3.Text.Substring(1, txtb3.Text.Length - 1);
            txtd1.Text = (first1 == 1 ? convert(second1) : convert(second1) - 128).ToString();
            txtd2.Text = (first2 == 1 ? convert(second2) : convert(second2) - 128).ToString();
            txtd3.Text = (first3 == 1 ? convert(second3) : convert(second3) - 128).ToString();
            lblTip2.Text = lblTip.Text == "underflow" ? "不足位" : lblTip.Text == "overflow" ? "溢位" : "";
        }
    }
}
