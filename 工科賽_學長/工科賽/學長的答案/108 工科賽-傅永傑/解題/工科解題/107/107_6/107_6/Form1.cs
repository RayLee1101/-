using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _107_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[] numar = new string[] {"10", "01", "11", "001", "000" };
        string[] wordar = new string[] { "A", "B", "C", "D", "E" };
        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RandomSet(txt1_1);
        }

        private void RandomSet(TextBox txt)
        {
            string text = "";
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            for (int i = 0; i < 49; i++)
            {
                text += new string[] {"0","1" }[ra.Next(0,2)];
            }
            txt.Text = text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RandomSet(txt2_1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string text = "";
            string ans = "";
            for (int i = 0; i < txt1_1.Text.Length; i++)
            {
                text += txt1_1.Text[i].ToString();
                if (Array.IndexOf(numar, text) != -1)
                {
                    ans += wordar[Array.IndexOf(numar, text)];
                    text = "";
                } else if(text.Length > 3)
                {
                    txt1_2.Text = "不合理";
                    text = "";
                    break;
                }
            }
            if(text != "")
            {
                txt1_2.Text = "不合理";
                text = "";
            } else
            {
                txt1_3.Text = ans;
            }
            ans = "";
            for (int i = 0; i < txt2_1.Text.Length; i++)
            {
                text += txt2_1.Text[i].ToString();
                if (Array.IndexOf(numar, text) != -1)
                {
                    ans += wordar[Array.IndexOf(numar, text)];
                    text = "";
                }
                else if (text.Length > 3)
                {
                    txt2_2.Text = "不合理";
                    break;
                }
            }
            if (text != "")
            {
                txt2_2.Text = "不合理";
            }
            else
            {
                txt2_3.Text = ans;
            }
            ans = "";
        }
    }
}
