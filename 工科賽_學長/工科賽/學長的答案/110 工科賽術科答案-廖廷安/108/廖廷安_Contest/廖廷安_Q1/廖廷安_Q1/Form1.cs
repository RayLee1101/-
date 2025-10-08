using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 廖廷安_Q1
{
    public partial class Form1 : Form
    {
        int balance;
        string reuslt = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_deposit_Click(object sender, EventArgs e)
        {
            if (rb_5.Checked)
            {
                balance += 5;
            }
            else if (rb_10.Checked)
            {
                balance += 10;
            }
            else if (rb_50.Checked)
            {
                balance += 50;
            }
            tb_balance.Text = balance.ToString("N1");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (balance < 35)
            {
                return;
            }
            if (lb_reuslt.Text != "")
            {
                lb_reuslt.Text += ", ";
            }
            lb_reuslt.Text += "送出Cola";
            balance -= 35;
            tb_balance.Text = balance.ToString("N1");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (balance < 30)
            {
                return;
            }
            if (lb_reuslt.Text != "")
            {
                lb_reuslt.Text += ", ";
            }
            lb_reuslt.Text += "送出PEPSO";
            balance -= 30;
            tb_balance.Text = balance.ToString("N1");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (balance < 25)
            {
                return;
            }
            if (lb_reuslt.Text != "")
            {
                lb_reuslt.Text += ", ";
            }
            lb_reuslt.Text += "送出Diet Cola";
            balance -= 25;
            tb_balance.Text = balance.ToString("N1");

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (balance < 30)
            {
                return;
            }
            if (lb_reuslt.Text != "")
            {
                lb_reuslt.Text += ", ";
            }
            lb_reuslt.Text += "送出Diet PEPSO";
            balance -= 30;
            tb_balance.Text = balance.ToString("N1");
        }

        private void btnRefund_Click(object sender, EventArgs e)
        {
            if (balance == 0)
            {
                lb_reuslt.Text = "";
            } else
            {
                if (lb_reuslt.Text.Contains("元"))
                {
                    lb_reuslt.Text = "";
                }
                lb_reuslt.Text += " 退還" + balance.ToString() + "元";
                balance = 0;
                tb_balance.Text = balance.ToString("N1");
            }
        }

        private void btn_end_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
