using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _102_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtm.Text = "";
            txtn.Text = "";
            txtans.Text = "";
            lblGood.Visible = false;
            lbltext.Visible = false;
            lblWrong.Visible = false;
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            int first = ra.Next(1, 3);
            if (first == 1)
            {
                txtm.Text = ra.Next(11, 20).ToString();
                txtn.Text = ra.Next(11, 20).ToString();
            }
            else
            {
                txtm.Text = ra.Next(21, 30).ToString();
                txtn.Text = ra.Next(21, 30).ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblGood.Visible = false;
            lbltext.Visible = false;
            lblWrong.Visible = false;
            int q1 = Convert.ToInt32(txtm.Text);
            int q2 = Convert.ToInt32(txtn.Text);
            int q3 = Convert.ToInt32(txtans.Text);
            if (q1 * q2 == q3)
            {
                lblGood.Visible = true;
            }
            else
            {
                lblWrong.Visible = true;
                lbltext.Visible = true;
                string ans = "";
                int num = 0;
                int m1 = q1 + (q2 % 10);
                ans += $"(1) {q1}+{q2 % 10}={m1}\r\n";
                num += m1 * (q1 < 20 ? 10 : 20);
                ans += $"(2) {m1}X{(q1 < 20 ? 10 : 20)}={num}\r\n";
                int data = (q1 % 10) * (q2 % 10);
                ans += $"(3) {q1 % 10}X{q2 % 10}={data}\r\n";
                ans += $"(4) {num}+{data}={num + data}\r\n";
                lbltext.Text = ans;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            int first = ra.Next(1,3);
            if(first == 1)
            {
                txtm.Text = ra.Next(11,20).ToString();
                txtn.Text = ra.Next(11,20).ToString();
            }
            else
            {
                txtm.Text = ra.Next(21, 30).ToString();
                txtn.Text = ra.Next(21, 30).ToString();
            }
        }
    }
}
