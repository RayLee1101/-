using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int[] ints = new int[40];
        private void button1_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            for(int i = 0; i < 4; i++)
            {
                int n = rand.Next(ints.Length);
                while (ints[n] != 0)
                    n = rand.Next(ints.Length);
                ints[n] = 1;
            }
            textBox1.Text = string.Join("", ints);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<int> num = new List<int>();
            int number = 0;
            foreach(int n in ints)
            {
                if(n == 1)
                {
                    num.Add(number);
                    number = 0;
                }
                else
                {
                    number++;
                }
            }
            num.Add((int)number);
            textBox2.Text = string.Join(" ", num.Select(x => Convert.ToString(x,2)).ToArray());
            double length = (double)string.Join("", num.Select(x => Convert.ToString(x, 2)).ToArray()).Length;
            double p = Convert.ToDouble(length / 40.0);
            textBox3.Text = p.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
