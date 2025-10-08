using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _94_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int count = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            txtData.ForeColor = Color.Black;
            if (count == 3 && txtData.Text == "***")
            {
                count = 0;
                txtData.Text = "";
                lblTip.Text = "";
                lblTip2.Text = "";
                return;
            }
            else if(count == 3)
            {
                txtData.ForeColor = Color.Red;
                txtData.Text = "???";
                return;
            }
            int data = 0;
            lblTip.Text = "";
            lblTip2.Text = "";
            if (!int.TryParse(txtData.Text, out data))
            {
                lblTip.Text = "輸入錯誤";
                count += 1;
                if(count == 3)
                {
                    lblTip2.Text = "輸入超過3次";
                }
            }
            else
            {
                if(data > 10)
                {
                    lblTip.Text = "輸入錯誤";
                    count += 1;
                }
                else
                {
                    txtAns.Text = "";
                    for (int i = data; i >= 1; i--)
                    {
                        txtAns.Text += i.ToString();
                        for (int j = 0; j < data - i; j++)
                        {
                            txtAns.Text += " 1";
                        }
                        txtAns.Text += Environment.NewLine;
                    }
                }
            }
        }
    }
}
