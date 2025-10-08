using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _99_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] data = new string[] { "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "1", "1", "1", "1", };
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            data = data.OrderBy(x => ra.Next()).ToArray();
            string dat = String.Join("", data);
            txtOriginal.Text = dat;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string dat = txtOriginal.Text;
            List<string> ans = new List<string>();
            int top = 0;
            while (true)
            {
                int index = dat.IndexOf("1");
                if (index != -1)
                {
                    int length = index - top;
                    top = index + 1;
                    StringBuilder sb = new StringBuilder(dat);
                    sb[index] = '0';
                    dat = sb.ToString();
                    ans.Add(Convert.ToString(length, 2));
                }
                else
                {
                    int length = dat.Length - top;
                    if(length != 0)
                        ans.Add(Convert.ToString(length, 2));
                    break;
                }
            }
            txtCompress.Text = String.Join(" ", ans);
            txtRate.Text = ((double)txtCompress.Text.Length / txtOriginal.Text.Length * 100).ToString() + "%";
        }
    }
}
