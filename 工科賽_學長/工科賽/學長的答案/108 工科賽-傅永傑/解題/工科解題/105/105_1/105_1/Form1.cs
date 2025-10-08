using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _105_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtans.Text = "";
            txtbottom.Text = "";
            txtdata.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<string> num = new List<string>();
            int data = int.Parse(txtdata.Text);
            int basenum = int.Parse(txtbottom.Text);
            while(data != 0)
            {
                int mod = Math.Abs(data % basenum);
                if (data < 0 && Math.Abs(data) < Math.Abs(basenum))
                    mod = data - basenum;
                data = (data - mod) / basenum;
                num.Add(Convert.ToString(mod, 16));
            }
            num.Reverse();
            txtans.Text = string.Join(" ", num);
        }
    }
}
