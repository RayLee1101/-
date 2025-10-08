using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _100_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtnetwork.Text = "";
            txtcanip.Text = "";
            txtbroadcast.Text = "";
            string[] data = txtip.Text.Split('/');
            string ip = String.Join("", data[0].Split('.').Select(x => BTDORDTB(x, true)));
            string network = ip.Substring(0, Convert.ToInt32(data[1])).PadRight(32, '0');
            for(int i = 1;i <= 32;i += 8)
            {
                txtnetwork.Text += BTDORDTB(network.Substring(i - 1, 8), false) + ".";
            }
            txtnetwork.Text = txtnetwork.Text.Substring(0, txtnetwork.Text.Length - 1);
            string broad = ip.Substring(Convert.ToInt32(data[1]), 32 - Convert.ToInt32(data[1]));
            string code = "";
            for(int i = 0;i<broad.Length;i++)
            {
                code += Convert.ToInt32(broad[i].ToString()) | 1;
            }
            broad = ip.Substring(0, Convert.ToInt32(data[1])) + code;
            for (int i = 1; i <= 32; i += 8)
            {
                txtbroadcast.Text += BTDORDTB(broad.Substring(i - 1, 8), false) + ".";
            }
            txtbroadcast.Text = txtbroadcast.Text.Substring(0, txtbroadcast.Text.Length - 1);
            txtcanip.Text = (Math.Pow(2, 32 - Convert.ToInt32(data[1])) - 2).ToString();

        }

        private string BTDORDTB(string num, bool method)
        {
            if(method)
            {
                return Convert.ToString(Convert.ToInt32(num), 2).PadLeft(8, '0');
            }
            else
            {
                return Convert.ToInt32(num, 2).ToString();
            }
        }
    }
}
