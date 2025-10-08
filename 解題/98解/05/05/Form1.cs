using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if(textBox1.Text != "")
            {
                int n = Convert.ToInt32(textBox1.Text);
                groupBox1.Text = $"清輸入{n}個點座標：x和y值";
                
                groupBox1.Visible = true ;
                groupBox2.Visible = true ;
            }
            else
            {
                groupBox1.Visible = false;
                groupBox2.Visible = false;
            }
        }
    }
}
