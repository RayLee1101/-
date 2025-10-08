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

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string data = File.ReadAllText(textBox1.Text);
            int a = data.IndexOf(textBox2.Text);
            if (a == -1)
            {
                textBox3.Text = "未找到該字串";
            }
            else
            {
                textBox3.Text = (a + 1) + "";
            }
            textBox4.Text = data;
        }
    }
}
