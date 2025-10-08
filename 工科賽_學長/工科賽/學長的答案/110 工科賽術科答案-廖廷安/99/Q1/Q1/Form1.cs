using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var range = Enumerable.Range(1, 40).ToList();
            range = range.OrderBy(x => Guid.NewGuid().GetHashCode()).ToList();
            Random random = new Random(Guid.NewGuid().GetHashCode());
            string binary = "";
            binary = string.Join("", range.Select(x => x % 10 == 0 ? 1 : 0));
            textBox1.Text = binary;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var split = textBox1.Text.Split('1').ToList();
            textBox2.Text = string.Join(" ", split.Select(x => Convert.ToString(x.Length, 2))).TrimEnd('0').TrimEnd();
            textBox3.Text = ((1d * textBox2.Text.Length) / (1d * textBox1.Text.Length) * 100).ToString() + "%";
        }
    }
}
