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

namespace _06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public string content = "";
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                string path = ofd.FileName;
                Encoding encoding = Encoding.UTF8;
                content = File.ReadAllText(path, encoding);
                richTextBox1.Text = content;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.Select(0, richTextBox1.TextLength);
            richTextBox1.SelectionBackColor = Color.White;
            string str = textBox2.Text;
            int index = richTextBox1.Find(str, 0, RichTextBoxFinds.None);
            int n = 0;
            while (index != -1)
            {
                richTextBox1.Select(index, str.Length);
                richTextBox1.SelectionBackColor = Color.Yellow;
                index = richTextBox1.Find(str, index + 1, RichTextBoxFinds.None);
                n++;
            }
            num.Text = n.ToString();
        }
    }
}
