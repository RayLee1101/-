using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            textBox1.Text = random.Next(16, 53).ToString();
            textBox2.Text = random.Next(1, 9).ToString() + "B";
            textBox3.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            string type = "";
            int r = random.Next(0, 3);
            switch (r)
            {
                case 0:
                    type = "KB";
                    break;
                case 1:
                    type = "MB";
                    break;
                case 2:
                    type = "GB";
                    break;
                case 3:
                    type = "TB";
                    break;
            }
            int min = 0, max = 9;
            if (r == 0)
            {
                min = 9;
            }
            if (r == 3)
            {
                max = 15;
            }
            int ran = random.Next(min, max);
            textBox4.Text = Math.Pow(2, ran).ToString() + type;

            textBox5.Text = random.Next(1, 9).ToString() + "B";
            textBox6.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int addressBus = Convert.ToInt32(textBox1.Text);
            int bytes = Convert.ToInt32(textBox2.Text.Replace("B", ""));
            int times = addressBus;
            while(bytes % 2 == 0)
            {
                times += 1;
                bytes /= 2;
            }

            string type = "";
            int r = times / 10 - 1;
            switch (r)
            {
                case 0:
                    type = "KB";
                    break;
                case 1:
                    type = "MB";
                    break;
                case 2:
                    type = "GB";
                    break;
                default:
                    type = "TB";
                    break;
            }
            if (r < 3)
            {
            times %= 10;
            } else
            {
                times -= 40;
            }
            textBox3.Text = (bytes * Math.Pow(2, times)).ToString() + type;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string input = textBox4.Text;
            string type = "";
            string[] types = { "KB", "MB", "GB", "TB" };
            for (int i = 0; i < types.Length; i++)
            {
                string t = types[i];
                if (input.IndexOf(t) != -1)
                {
                    type = t;
                    input = input.Replace(t, "");
                    break;
                }
            }

            int value = Convert.ToInt32(input);
            int times = (types.ToList().IndexOf(type) + 1) * 10;
            if (value < 8)
            {
                value *= Convert.ToInt32(Math.Pow(2, 3));
                times -= 3;
            }

            int bytes = Convert.ToInt32(textBox5.Text.Replace("B", ""));
            value /= bytes;
            while(value % 2 == 0)
            {
                value /= 2;
                times += 1;
            }
            int addressBus = times;
            int index = Convert.ToString(value, 2).PadLeft(4, '0').IndexOf("1");
            index = 3 - index;
            addressBus += index;
            textBox6.Text = addressBus.ToString();
        }
    }
}
