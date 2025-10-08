using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 文字搜尋及取代
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "txt files (*.txt)|*.txt";
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                var streamReader = new StreamReader(dialog.FileName, Encoding.Default);
                richTextBox1.Text = streamReader.ReadToEnd();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var search = txtSearch.Text;
            if(string.IsNullOrEmpty(search))
            {
                MessageBox.Show("未輸入欲搜尋的字串", this.Text);
                return;
            }

            var regex = new Regex(search);
            var matches = regex.Matches(richTextBox1.Text);
            richTextBox1.Text = richTextBox1.Text;
            foreach(Match match in matches)
            {
                richTextBox1.Select(match.Index, match.Length);
                richTextBox1.SelectionBackColor = Color.Yellow;
            }

            lblSearchCount.Text = matches.Count.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var search = txtSearch.Text;
            var replace = txtReplace.Text;
            if (string.IsNullOrEmpty(search))
            {
                MessageBox.Show("未輸入欲搜尋的字串", this.Text);
                return;
            }

            if (string.IsNullOrEmpty(replace))
            {
                MessageBox.Show("未輸入取代後的字串", this.Text);
                return;
            }

            var text = richTextBox1.Text;
            var originCount = text.Count();
            var replaceCount = richTextBox1.Text.Replace(search, "").Count();
            var replaceNum = (originCount - replaceCount) / search.Length;

            lblReplaceCount.Text = replaceNum.ToString();
            richTextBox1.Text = richTextBox1.Text.Replace(search, replace);
        }
    }
}
