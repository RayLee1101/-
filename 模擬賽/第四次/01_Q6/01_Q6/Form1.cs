using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01_Q6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n = Convert.ToInt32(textBox1.Text);
            List<string> ans = new List<string>();
            ans.Add("1");
            string last = "";
            for(int i = 1; i <= n; i++)
            {
                last = Convert.ToString(ans[i - 1][0]);
                string _ans = "";
                int num = 0;
                foreach(char c in ans[i - 1])
                {
                    if(Convert.ToString(c) != last)
                    {
                        _ans += num + last;
                        last = Convert.ToString(c);
                        num = 1;
                    }
                    else
                    {
                        num++;
                    }
                }
                _ans += num + last;
                ans.Add(_ans);
            }
            textBox2.Text = string.Join("\r\n", ans);
        }
    }
}
