using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _97_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double ans = 0;
        string last = "";
        string symbol = "";
        bool clearResult = false;
        private void Form1_Load(object sender, EventArgs e)
        {
            txtAns.Text = "";
        }

        private void btn_ac_Click(object sender, EventArgs e)
        {
            ans = 0;
            last = "";
            txtAns.Text = ans.ToString();
        }
        private void SetNumber(string num)
        {
            if (clearResult)
            {
                clearResult = false;
                txtAns.Text = "";
            }
            if (txtAns.Text == "0")
            {
                txtAns.Text = "";
            }
            txtAns.Text += num;
        }
        private void btn_9_Click(object sender, EventArgs e)
        {
            SetNumber(((Button)sender).Text);
        }

        private void btn_p_Click(object sender, EventArgs e)
        {
            clearResult = true;
            symbol = ((Button)sender).Text;
            last = txtAns.Text;
        }

        private void btn_log_Click(object sender, EventArgs e)
        {
            clearResult = true;
            SetNumber(Math.Log10(Convert.ToDouble(txtAns.Text)).ToString());
        }

        private void btn_ans_Click(object sender, EventArgs e)
        {
            if (symbol == "+")
            {
                ans = Convert.ToDouble(last) + Convert.ToDouble(txtAns.Text);
            }
            else if (symbol == "-")
            {
                ans = Convert.ToDouble(last) - Convert.ToDouble(txtAns.Text);
            }
            else if (symbol == "x")
            {
                ans = Convert.ToDouble(last) * Convert.ToDouble(txtAns.Text);
            }
            else if (symbol == "/")
            {
                ans = Convert.ToDouble(last) / Convert.ToDouble(txtAns.Text);
            }
            txtAns.Text = ans.ToString();
        }

        private void Form1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {

        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= Convert.ToChar(Keys.NumPad0) && e.KeyChar >= Convert.ToChar(Keys.NumPad9))
            {
                SetNumber(e.KeyChar.ToString());
            }
        }
    }
}
