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

namespace _104_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string data = "";
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "txt files(*.txt)|*.txt";
            ofd.InitialDirectory = Environment.CurrentDirectory;
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                FileStream fs = new FileStream(ofd.FileName, FileMode.Open);
                StreamReader sr = new StreamReader(fs, Encoding.Default);
                data = sr.ReadToEnd();
                richTextBox1.Text = data;
                fs.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(textBox2.Text != "")
            {
                richTextBox1.Text = "";
                richTextBox1.Text = data;
                int start = 0;
                int end = richTextBox1.Text.LastIndexOf(textBox2.Text);
                int times = 0;
                while (start < end)
                {
                    richTextBox1.Find(textBox2.Text, start, richTextBox1.TextLength, RichTextBoxFinds.MatchCase);
                    richTextBox1.SelectionBackColor = Color.Yellow;
                    start = richTextBox1.Text.IndexOf(textBox2.Text, start) + 1;
                    times += 1;
                }
                label3.Text = times.ToString();
            } else
            {
                MessageBox.Show("未輸入欲搜尋的字串");
            }
        }
    }
}
