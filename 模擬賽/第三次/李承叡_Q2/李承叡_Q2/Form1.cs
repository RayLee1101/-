using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 李承叡_Q2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            item.Add("麥當勞");
        }
        public List<string> item = new List<string>();

        private void button1_Click(object sender, EventArgs e)
        {
            item.Add(textBox2.Text);
            MessageBox.Show($"{textBox2.Text} 新增成功");
        }
    }
}
