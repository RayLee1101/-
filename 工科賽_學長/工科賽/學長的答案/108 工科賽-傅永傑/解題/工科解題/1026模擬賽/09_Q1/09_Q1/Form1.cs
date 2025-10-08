using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace _09_Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string pattern = "(" + txtP.Text.Replace("!", "*").Replace("%", ".") + ")";
            if (Regex.IsMatch(txtS.Text, pattern))
                txtAns.Text = "相符";
            else
                txtAns.Text = "不相符";
        }
    }
}
