using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_output_Click(object sender, EventArgs e)
        {
            List<string> data = new List<string>();
            data = textBox1.Text.Split(' ').ToList();
            Stack<string> stack = new Stack<string>();
            string[] operand = new string[] { "*", "/", "+", "-" };
            int[] quantity = new int[] { 3, 3, 2, 2 };
            for (int i = 0; i < data.Count; i++)
            {
                string str = data[i];
                if (str == "(")
                {
                    stack.Push(str);
                }
                else if (str == ")")
                {
                    while (true)
                    {
                        string a = stack.Pop();
                        if (a == "(")
                        {
                            break;
                        }
                        else
                        {
                            textBox2.Text += a + " ";
                        }
                    }
                }
                else if (Array.IndexOf(operand, str) == -1)
                {
                    textBox2.Text += str + " ";
                }
                else if (stack.Count == 0 || (stack.First() != "(" && quantity[Array.IndexOf(operand, stack.First())] < quantity[Array.IndexOf(operand, str)]))
                {
                    stack.Push(str);
                }
                else if (stack.First() != "(" && quantity[Array.IndexOf(operand, stack.First())] >= quantity[Array.IndexOf(operand, str)])
                {
                    while (stack.Count > 0)
                    {
                        if (quantity[Array.IndexOf(operand, stack.First())] >= quantity[Array.IndexOf(operand, str)])
                        {
                            textBox2.Text += stack.First() + " ";
                            stack.Pop();
                        }
                    }
                    stack.Push(str);
                }
                else
                {
                    stack.Push(str);
                }
            }
            while (stack.Count > 0)
            {
                textBox2.Text += stack.Pop() + " ";
            }
        }
    }
}
