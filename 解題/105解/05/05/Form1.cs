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

        List<char> chars = new List<char>();
        List<int> nums = new List<int>();

        private void button1_Click(object sender, EventArgs e)
        {
            chars = new List<char>();
            nums = new List<int>();
            Random rand = new Random();
            while (chars.Count < 4)
            {
                char c = (char)rand.Next(97, 123);
                if (!chars.Contains(c)) chars.Add(c);
            }
            while (nums.Count < 4)
            {
                int n = rand.Next(1, 1000);
                if (!nums.Contains(n)) nums.Add(n);
            }
            textBox1.Text = chars[0].ToString();
            textBox2.Text = chars[1].ToString();
            textBox3.Text = chars[2].ToString();
            textBox4.Text = chars[3].ToString();
            textBox5.Text = nums[0].ToString();
            textBox6.Text = nums[1].ToString();
            textBox7.Text = nums[2].ToString();
            textBox8.Text = nums[3].ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double n = 0;
            for (int i = 0; i < 4; i++)
                n += nums[i] * 2;
            nums.Sort();
            double hfm = nums[0] * 3 + nums[1] * 3 + nums[2] * 2 + +nums[3];
            textBox10.Text = n.ToString();
            textBox12.Text = hfm.ToString();
            textBox13.Text = (n / hfm).ToString("0.0000"); 
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
