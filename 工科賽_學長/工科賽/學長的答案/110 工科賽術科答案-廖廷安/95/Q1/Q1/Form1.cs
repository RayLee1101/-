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

        private void button1_Click(object sender, EventArgs e)
        {
            long input = Convert.ToInt64(textBox1.Text);
            List<long> list = new List<long>();
            for (long i = 2; i <= input; i++)
            {
                int counter = 0;
                for (long j = 2; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        counter += 1;
                        break;
                    }
                }
                if (counter == 0)
                {
                    list.Add(i);
                }
            }

            label2.Text = $"直數個數有 {list.Count} 個";
            list.Reverse();
            list = list.Take(3).OrderBy(x => x).ToList();
            label3.Text = $"最大的3個質數是 {string.Join(" ", list)}";
        }
    }
}
