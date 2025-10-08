using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random rand = new Random();
        public int num1 = 0;
        public int num2 = 0;
        List<int> num1_arr = new List<int>();
        List<int> num2_arr = new List<int>();
        private void button1_Click(object sender, EventArgs e)
        {
            num1 = rand.Next(0,10000);
            num2 = rand.Next(0, 1000000);
            textBox1.Text = num1 + "." + num2;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            while(num1 > 0)
            {
                num1_arr.Add(num1 % 2);
                num1 /= 2;
            }
            num1_arr.Reverse();
            double n2 = Convert.ToDouble("0." + num2);
            for( int i = 1; i < 11; i++)
            {
                if (n2 == 0) break;
                if(n2 > Math.Pow(2, i * -1))
                {
                    n2 -= Math.Pow(2, i * -1);
                    num2_arr.Add(1);
                }
                else
                {
                    num2_arr.Add(0);
                }
            }
            textBox2.Text = string.Join("",num1_arr) + "." + string.Join("", num2_arr);
            for(int i = 0; i < num1_arr.Count; i++)
            {
                if (num1_arr[i] != 1) num1_arr.RemoveAt(i);
                else break;
            }
            for (int i = num2_arr.Count - 1; i >= 0; i--)
            {
                if (num2_arr[i] != 1) num2_arr.RemoveAt(i);
                else break;
            }
            textBox3.Text = string.Join("",num1_arr) + "." + string.Join("", num2_arr);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
