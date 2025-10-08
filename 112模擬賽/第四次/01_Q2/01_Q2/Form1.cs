using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01_Q2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string value = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            int old_v = Convert.ToInt32(textBox1.Text);
            string old_n = textBox2.Text;
            int new_v = Convert.ToInt32(textBox3.Text);
            bool state = true;
            int new_n = 0;
            for(int i = 0; i < old_n.Length; i++)
            {
                int index = value.IndexOf(old_n[i]);
                if (index >= old_v)
                    state = false;
                new_n += index * (int)Math.Pow(old_v, old_n.Length - i - 1);
            }

            List<string> ans = new List<string>();

            while(true)
            {
                ans.Add(Convert.ToString(value[new_n % new_v]));
                new_n /= new_v;
                if(new_n < new_v)
                {
                    ans.Add(Convert.ToString(value[new_n]));
                    break;
                }
            }
            ans.Reverse();
            if(state)
                textBox4.Text = string.Join("", ans);
            else
                textBox4.Text = "輸入數字錯誤";
        }
    }
}
