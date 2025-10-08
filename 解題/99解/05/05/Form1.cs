using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _05
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string path = textBox1.Text;
            StreamReader sr = new StreamReader(path);
            string content = sr.ReadToEnd();
            string search = textBox2.Text;
            if(content != null)
            {
                textBox5.Text = content;
                content = content.Replace("\r\n", " ");
                int index = content.IndexOf(search);
                if (index != -1)
                    textBox3.Text = (index + 1).ToString();
                else
                    textBox3.Text = $"未找到{search}字串";
            }
        }
    }
}
