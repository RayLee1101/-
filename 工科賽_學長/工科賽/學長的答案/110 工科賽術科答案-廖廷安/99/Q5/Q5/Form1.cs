using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = "";
            if (textBox1.Text.IndexOf("./") != -1)
            {
                input = System.IO.File.ReadAllText(Application.StartupPath + "\\" + textBox1.Text.Replace(".\\", ""));
            } else
            {
                input = System.IO.File.ReadAllText(textBox1.Text);
            }

            richTextBox1.Text = input;
            int index = richTextBox1.Text.IndexOf(textBox2.Text);
            textBox3.Text = index == -1 ? $"未找到{textBox2.Text}字串" : (index + 1).ToString();
        }
    }
}
