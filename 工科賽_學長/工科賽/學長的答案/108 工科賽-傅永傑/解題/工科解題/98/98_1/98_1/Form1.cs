using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _98_1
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
        List<string> allmod = new List<string>() { "Ld", "En", "Ih" };
        private void btnA_Click(object sender, EventArgs e)
        {
            btnA.Text = allmod.IndexOf(btnA.Text) == 2 ? allmod[0] : allmod[allmod.IndexOf(btnA.Text) + 1];
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            btnB.Text = allmod.IndexOf(btnB.Text) == 2 ? allmod[0] : allmod[allmod.IndexOf(btnB.Text) + 1];
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            btnC.Text = allmod.IndexOf(btnC.Text) == 2 ? allmod[0] : allmod[allmod.IndexOf(btnC.Text) + 1];
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            btnD.Text = allmod.IndexOf(btnD.Text) == 2 ? allmod[0] : allmod[allmod.IndexOf(btnD.Text) + 1];
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (btn.Count(x => x.Text == "En") != 1)
                return;
            Button now = btn.Single(x => x.Text == "En");
            for (int i = 0; i < txt.Length; i++)
            {
                if (btn[i].Text == "Ld")
                    txt[i].Text = txt[Array.IndexOf(btn, now)].Text;
            }
        }
        TextBox[] txt;
        Button[] btn;
        private void button1_Click(object sender, EventArgs e)
        {
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            for (int i = 0; i < 4; i++)
            {
                txt[i].Text = Convert.ToString(ra.Next(0, 256), 2).PadLeft(8, '0');
                btn[i].Text = "Ih";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txt = new TextBox[] { txtA, txtB, txtC, txtD };
            btn = new Button[] { btnA, btnB, btnC, btnD };
        }
    }
}
