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

namespace _99_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader(txtFileName.Text);
            txtAns.Text = sr.ReadToEnd();
            int index = txtAns.Text.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ").IndexOf(txtSearch.Text);
            if(index == -1)
            {
                txtDistance.Text = $"未找到{txtSearch.Text}字串";
            }
            else
            {
                txtDistance.Text = (index + 1).ToString();
            }
        }
    }
}
