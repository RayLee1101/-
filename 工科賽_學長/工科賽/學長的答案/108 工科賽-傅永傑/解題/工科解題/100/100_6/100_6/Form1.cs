using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _100_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            txtabf.Text = ra.Next(16, 53).ToString();
            txtbpaf.Text = ra.Next(1, 8).ToString() + "B";
        }

        private void txtbpaf_TextChanged(object sender, EventArgs e)
        {
            txtmsf.Text = "";
            txtabr.Text = "";
        }

        private void txtabf_TextChanged(object sender, EventArgs e)
        {
            txtabr.Text = "";
            txtmsf.Text = "";
        }

        private void txtmsr_TextChanged(object sender, EventArgs e)
        {
            txtabr.Text = "";
            txtmsf.Text = "";
        }
        string[] levelWord = new string[] { "", "KB", "MB", "GB", "TB" };
        private void button4_Click(object sender, EventArgs e)
        {
            int lines = Convert.ToInt32(txtabf.Text);
            int level = 0;
            if (lines >= 40)
                level = 4;
            else if (lines >= 30)
                level = 3;
            else if (lines >= 20)
                level = 2;
            else
                level = 1;
            lines = lines % (level * 10);
            int bytes = (int)Math.Pow(2, lines) * Convert.ToInt32(txtbpaf.Text[0].ToString());
            if(lines >= 7)
                level += (level == 4 ? 0 : 1);
            if(level < 4)
            {
                bytes = bytes % 1024;
            }
            txtmsf.Text = bytes + levelWord[level];
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            int level = ra.Next(1, 5);
            int bytes = 0;
            if (level == 4)
                txtmsr.Text = ra.Next(1, 32768).ToString() + levelWord[level];
            else
                txtmsr.Text = ra.Next(512, 1024).ToString() + levelWord[level];
            txtbpar.Text = ra.Next(1, 9).ToString() + "B";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int level = Array.IndexOf(levelWord, txtmsr.Text.Substring(txtmsr.Text.Length - 2, 2));
            int lines = 0;
            double k = ((Math.Pow(2, (level * 10))) / Convert.ToInt32(txtbpar.Text[0].ToString())) * Convert.ToInt32(txtmsr.Text.Substring(0, txtmsr.Text.Length - 2));
            for (int i = 0; i <= 32768; i++)
            {
                if(Math.Pow(2, i) > k)
                {
                    txtabr.Text = i.ToString();
                    break;
                }
            }
        }
    }
}
