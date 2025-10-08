using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace _01
{
    public partial class Form1 : Form
    {
        public int num = 0;
        public Form1()
        {
            InitializeComponent();
            button6.Text = "投幣\n(deposit)";
            textBox1.Text = num.ToString("0.0");
        }
        private void button6_Click(object sender, EventArgs e)
        {
            if(radioButton1.Checked == true)
            {
                num += 5;
            }
            if (radioButton2.Checked == true)
            {
                num += 10;
            }
            if (radioButton3.Checked == true)
            {
                num += 50;
            }
            textBox1.Text = num.ToString("0.0");
        }
        public void buy(int i,string name)
        {
            if (num >= i)
            {
                num -= i;
                textBox1.Text = num.ToString("0.0");
                label6.Text = label6.Text + "送出" + name + " ";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            buy(35, "Cola");
        }
        private void button2_Click(object sender, EventArgs e)
        {
            buy(30, "PEPSO");
        }
        private void button3_Click(object sender, EventArgs e)
        {
            buy(25, "Diet PEPSO");
        }
        private void button4_Click(object sender, EventArgs e)
        {
            buy(30, "Diet Cola");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0.0";
            label6.Text = label6.Text + " 退還" + num + "元";
        }
    }
}
