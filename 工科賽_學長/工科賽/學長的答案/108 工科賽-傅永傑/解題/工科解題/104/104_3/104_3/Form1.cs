using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _104_3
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
            txtAns.Text = "";
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            txtSign.Text = ra.Next(0, 2).ToString();
            txtExponent.Text = Convert.ToString(ra.Next(0, 256), 2).PadLeft(8, '0');
            txtMantissa.Text = "";
            for (int i = 0; i < 23; i++)
            {
                txtMantissa.Text += ra.Next(0, 2).ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int value = txtSign.Text == "1" ? -1 : 1;
            int middle = (int)Math.Pow(2, Convert.ToInt32(txtExponent.Text, 2) - 127);
            string data = txtMantissa.Text;
            data = new string(data.Reverse().ToArray());
            data = data.Substring(data.IndexOf("1"));
            data = new string(data.Reverse().ToArray());
            int k1 = Convert.ToInt32(data, 2);
            double k3 = (k1 / Math.Pow(2, data.Length));
            k3 += 1;
            double k2 = k3 * middle;
            k2 *= value;
            txtAns.Text = k2.ToString();
        }
    }
}
