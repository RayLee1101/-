using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _103_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] checkcode = new int[] { 0,7,4,1,8,5,2,9,6,3 };
            txtAns.Text = "";
            for (int i = Convert.ToInt32(txtbottom.Text); i <= Convert.ToInt32(txttop.Text); i++)
            {
                string data = i.ToString();
                int total = data.Select((x, index) => Convert.ToInt32(x.ToString()) * (index + 1)).Sum();
                txtAns.Text += data + checkcode[(total % 10)].ToString() + "@antu.edu.tw; ";
                if ((i - Convert.ToInt32(txtbottom.Text) + 1) % 3 == 0)
                    txtAns.Text += Environment.NewLine;
            }
            string text = txtspecial.Text.Replace(' ',',');
            string[] newdata = text.Split(',');
            for (int i = 0; i < newdata.Length; i++)
            {
                if (newdata[i] == "")
                    continue;
                string data = newdata[i];
                int total = data.Select((x, index) => Convert.ToInt32(x.ToString()) * (index + 1)).Sum();
                txtAns.Text += data + checkcode[(total % 10)].ToString() + "@antu.edu.tw; ";
            }
            txtAns.Text = txtAns.Text.Substring(0,txtAns.Text.Length - 2);
        }
    }
}
