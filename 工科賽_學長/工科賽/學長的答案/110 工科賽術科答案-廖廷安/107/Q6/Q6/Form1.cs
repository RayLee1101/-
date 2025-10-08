using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q6
{
    public partial class Form1 : Form
    {
        string[] numberCode = { "10", "01", "11", "001", "000" };
        string[] engCode = { "A", "B", "C", "D", "E" };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_random1_Click(object sender, EventArgs e)
        {
            string h = "";
            Random random = new Random();
            int len = random.Next(26, 48);
            while(h.Length < len)
            {
                h += numberCode[random.Next(0, 4)];
            }
            tb_h1.Text = h;
            tb_d1.Text = "";
            tb_c1.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string h = "";
            Random random = new Random();
            int len = random.Next(26, 50);
            while (h.Length < len)
            {
                
                h += random.Next(0, 2).ToString();
            }
            tb_h2.Text = h;
            tb_d2.Text = "";
            tb_c2.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string h1 = tb_h1.Text;
            string h2 = tb_h2.Text;
            bool pass = true;
            int index = 0;
            int len = 2;
            string r1 = "", r2 = "";
            while (index < h1.Length && pass)
            {
                if (h1.Length < len + index)
                {
                    pass = false;
                    continue;
                }
                string str = h1.Substring(index, len);
                int i = Find(str);
                if (str.Length == 2 && i == -1)
                {
                    len = 3;
                } else if (str.Length == 2 && i == -1)
                {
                    pass = false;
                } else
                {
                    index += index == 0 ? len - 1 : len;
                    len = 2;
                    r1 += engCode[i];
                }
            }
            if (pass)
            {
                tb_c1.Text = "合理";
                tb_d1.Text = r1;
            } else
            {
                tb_c1.Text = "不合理";
            }

            pass = true;
            len = 2;
            index = 0;
            while (index < h2.Length && pass)
            {
                if (h2.Length < len + index)
                {
                    pass = false;
                    continue;
                }
                string str = h2.Substring(index, len);
                int i = Find(str);
                if (str.Length == 2 && Find(str) == -1)
                {
                    len = 3;
                }
                else if (str.Length == 3 && i == -1)
                {
                    pass = false;
                }
                else
                {
                    index += index == 0 ? len - 1 : len;
                    len = 2;
                    r2 += engCode[i];
                }
            }
            if (pass)
            {
                tb_c2.Text = "合理";
                tb_d2.Text = r2;
            }
            else
            {
                tb_c2.Text = "不合理";
            }
        }

        private int Find(string input)
        {
            return numberCode.ToList().FindIndex(x => x == input);
        }
    }
}
