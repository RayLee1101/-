using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            map.Add("10","A");
            map.Add("01","B");
            map.Add("11", "C");
            map.Add("001", "D");
            map.Add("000", "E");
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        Dictionary<string, string> map = new Dictionary<string, string>();
        private void button1_Click(object sender, EventArgs e)
        {
            List<string> keys = new List<string>(map.Keys);
            Random r = new Random();
            int l = r.Next(26,50);
            string o = "";
            while (true)
            {
                string s = keys[r.Next(0,5)];
                if (s.Length + o.Length > l && s.Length + o.Length >= 26)
                {
                    break;
                }
                o += s;
                if (o.Length >= l)
                {
                    break;
                }
            }
            textBox1.Text = o;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Random r = new Random();
            int l = r.Next(26, 50);
            string o = "";
            for(int i = 1; i <= l; i++)
            {
                o += r.Next(0,2)+"";
            }
            textBox6.Text = o;
        }

        public string decode(string data)
        {
            string o = "";
            List<string> keys = new List<string>(map.Keys);

            while (true)
            {
                bool c = false;
                foreach (string k in keys)
                {
                    if (data.StartsWith(k)) {
                        o += map[k];
                        data = data.Substring(k.Length);
                        c = true;
                    }
                }
                if (!c)
                {
                    break;
                }
            }
            if (data.Length != 0)
            {
                return "";
            }
            return o;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string t1 = decode(textBox1.Text);
            if (t1 == "")
            {
                textBox2.Text = "不合理";
            }
            else
            {
                textBox2.Text = "";
            }
            textBox3.Text = t1;

            string t2 = decode(textBox6.Text);
            if (t2 == "")
            {
                textBox5.Text = "不合理";
            }
            else
            {
                textBox5.Text = "";
            }
            textBox4.Text = t2;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            System.Environment.Exit(0);
        }
    }
}
