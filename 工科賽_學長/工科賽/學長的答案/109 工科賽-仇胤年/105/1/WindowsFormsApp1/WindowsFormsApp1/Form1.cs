using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int data = Convert.ToInt32(textBox1.Text);
            int basenum = Convert.ToInt32(textBox2.Text);
            List<string> num = new List<string>();
            while (data != 0)
            {
                int mod = Math.Abs(data % basenum);
                if (data < 0 && Math.Abs(data) < Math.Abs(basenum))
                    mod = data - basenum;
                data = (data - mod) / basenum;
                num.Add(Convert.ToString(mod, 16));
            }
            num.Reverse();
            textBox3.Text = string.Join(" ", num);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }
    }
}
