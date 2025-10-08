using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q5
{
    public partial class Form1 : Form
    {
        int[] check = { 0, 7, 4, 1, 8, 5, 2, 9, 6, 3 };

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<string> list = new List<string>();
            if (textBox1.Text != "" && textBox2.Text != "")
            {
                var range = Enumerable.Range(Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text) - Convert.ToInt32(textBox1.Text)).Select(x => x.ToString()).ToList();
                list.AddRange(range);
            }
            list.AddRange(textBox3.Text.Trim().Trim(',').Split(new char[] { ' ', ',' }).ToList());

            list = list.Select(x =>
            {
                var sum = x.ToCharArray().Select(y => y.ToString()).Select((y, index) => Convert.ToInt32(y) * (index + 1)).Sum();
                return x + (check[(sum % 10)]).ToString() + "@antu.edu.tw";
            }).ToList();
            richTextBox1.Text = string.Join(";", list);
        }
    }
}
