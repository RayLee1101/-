using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 自動販賣機程式
{
    public partial class Form1 : Form
    {
        private List<string> buyList = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var isRb5Check = rb5.Checked;
            var isRb10Check = rb10.Checked;
            var isRb50Check = rb50.Checked;

            if(isRb5Check)
            {
                addBalance(5);
            } else if(isRb10Check)
            {
                addBalance(10);
            } else if(isRb50Check)
            {
                addBalance(50);
            }
        }

        private void addBalance(double money)
        {
            var balance = txtBalance.Text.toDouble();
            balance += money;
            txtBalance.Text = balance.ToString() + ".0";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            buy(35, "Cola");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            buy(30, "PEPSO");
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            buy(25, "Diet PEPSO");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            buy(30, "Diet Cola");
        }

        public void buy(int money, string name)
        {
            var balance = txtBalance.Text.toDouble();
            if (balance < money)
            {
                return;
            }

            balance -= money;
            txtBalance.Text = balance.ToString() + ".0";

            buyList.Add(name);
            txtRefound.Text = $"送出 {name}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var stringList = new List<string>();
            buyList.ForEach(x =>
            {
                stringList.Add("送出 " + x);
            });
            var balance = txtBalance.Text.toDouble().ToString();

            buyList.Clear();
            txtBalance.Text = "0.0";
            txtRefound.Text = string.Join(",", stringList) + " 退還" + balance + "元";
        }
    }

    public static class Extension {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }

        public static double toDouble(this string str)
        {
            return Convert.ToDouble(str);
        }
    }
}
