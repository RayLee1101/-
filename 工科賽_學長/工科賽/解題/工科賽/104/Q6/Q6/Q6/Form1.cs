using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Q6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Filter = "txt files (*.txt)|*.txt";
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                var reader = new StreamReader(fileDialog.FileName, Encoding.Default);
                txt.Text = reader.ReadToEnd();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text == "")
            {
                MessageBox.Show("未輸入欲搜尋的字串", this.Text);
                return;
            }

            txt.DeselectAll();

            var regex = new Regex(txtSearch.Text);
            var matches = regex.Matches(txt.Text);
            txt.Text = txt.Text;
            foreach(Match match in matches)
            {
                txt.Select(match.Index, match.Length);
                txt.SelectionBackColor = Color.Yellow;
            }

            lblCount.Text = matches.Count.ToString();
        }
    }
}
