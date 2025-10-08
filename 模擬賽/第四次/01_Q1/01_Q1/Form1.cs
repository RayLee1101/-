using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01_Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] input = textBox1.Text.Split(' ');
            bool state = true;
            Stack<double> value = new Stack<double>();
            foreach(string va in input)
            {
                int number = 0;
                if(int.TryParse(va , out number))
                {
                    value.Push(Convert.ToDouble(number));
                }
                else
                {
                    if(value.Count < 2)
                    {
                        state = false;
                        break;
                    }
                    else
                    {
                        double v1 = value.Pop();
                        double v2 = value.Pop();
                        double ans = 0;
                        switch (va)
                        {
                            case "+":
                                ans = v2 + v1;
                                break;
                            case "-":
                                ans = v2 - v1;
                                break;
                            case "*":
                                ans = v2 * v1;
                                break;
                            case "/":
                                ans = v2 / v1;
                                break;
                        }
                        value.Push(ans);
                    }
                }
            }
            if (value.Count > 1)
                state = false;
            if (state)
            {
                double a = value.Pop();
                label3.Text = a.ToString();
            }
            else
            {
                label3.Text = "表示式錯誤";
            }
        }
    }
}
