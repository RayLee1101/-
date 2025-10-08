using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03
{
    public partial class Form1 : Form
    {
        public int[][] num = new int[2][]
        {
            new int[8],
            new int[8],
        };
        Random rand = new Random();
        public int[] res = new int[8];

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            num = new int[2][]
            {
                new int[8],
                new int[8],
            };
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
            textBox8.Text = "";
            for (int i = 0; i < 8; i++)
            {
                num[0][i] += rand.Next(0, 2);
                num[1][i] += rand.Next(0, 2);
            }
            textBox1.Text = string.Join("", num[0]);
            textBox2.Text = string.Join("", num[1]);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            res = new int[8];
            int Add = 0;
            for (int i = 7; i >= 0; i--)
            {
                res[i] = (Add + num[0][i] + num[1][i]) % 2;
                Add = (num[0][i] + num[1][i] + Add) / 2;
            }
            if (num[0][0] == 1 && num[1][0] == 1 && res[0] == 0)
                textBox4.Text = "underflow";
            textBox3.Text = string.Join("", res);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox5.Text = "" + Sum(num[0]);
            textBox6.Text = "" + Sum(num[1]);
            textBox7.Text = "" + Sum(res);
            if (textBox4.Text == "underflow") textBox8.Text = "不合理";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public int Sum(int[] str)
        {
            int num = 0;
            bool state = false;
            if (str[0] == 1)
            {
                state = true;
                for (int i = 0; i < str.Length; i++)
                    str[i] = (str[i] + 1) % 2;
                for(int i = 7; i >= 0; i--)
                {
                    str[i] = (str[i] + 1) % 2;
                    if (str[i] == 1) break;
                }
            }
            for (int i = 7; i >= 0; i--)
            {
                if (str[i] == 1)
                    num += Convert.ToInt32(Math.Pow(2, 7 - i));
            }
            if (state)
                return num * -1;
            else
                return num;
        }
    }
}
