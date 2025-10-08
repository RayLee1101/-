using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _09_Q2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtAns.Text = new DateTime(1970, 1, 1).AddSeconds(double.Parse(txtData.Text)).ToString("yyyy/MM/dd HH:mm:ss");
        }
    }
}
