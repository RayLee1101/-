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
        public List<string> list = new List<string>();
        private void button1_Click(object sender, EventArgs e)
        {
            int[] nums = new int[10] { 0, 7, 4, 1, 8, 5, 2, 9, 6, 3};
            int num1 = Convert.ToInt32(textBox1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);
            for(int i = num1; i <= num2; i++)
            {
                int sum = 0;
                for(int j = 1; j <= 8; j++)
                {
                    int k = i / (int)Math.Pow(10, (8 - j));
                    sum += j * k;
                }
                list.Add(i + "" + nums[sum % 10] + "@auth.edu.tw");
            }
            if (textBox3.Text != "")
            {
                int[] num3 = textBox3.Text.Split(new char[2] {',', ' '}).Select(x => int.Parse(x)).ToArray();
                foreach(int i in num3)
                {
                    int sum = 0;
                    for (int j = 1; j <= 8; j++)
                    {
                        int k = i / (int)Math.Pow(10, 8 - j);
                        sum += j * k;
                    }
                    list.Add(i + "" + nums[sum % 10] + "@auth.edu.tw");
                }
            }
            textBox4.Text = string.Join(", ", list.ToArray());
        }
    }
}
