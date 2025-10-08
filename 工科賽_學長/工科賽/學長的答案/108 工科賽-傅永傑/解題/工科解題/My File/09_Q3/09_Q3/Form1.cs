using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _09_Q3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Stack<string> num = new Stack<string>();
            Stack<string> ope = new Stack<string>();
            string last = "";
            Dictionary<string, int> dictionary = new Dictionary<string,int>
            {
                { "+", 1 },
                { "-", 1 },
                { "*", 2 },
                { "/", 2 },
                { "(", 0 },
                { "", 0 },
            };
            for (int i = 0; i < txtData.Text.Length; i++)
            {
                string text = txtData.Text[i].ToString();
                if (text == "+" || text == "-" || text == "*" || text == "/")
                {
                    if (last != "")
                    {
                        num.Push(last);
                        last = "";
                    }
                    if (ope.Count != 0 && (ope.Peek() == "*" || ope.Peek() == "/"))
                    {
                        int num2 = string20toInt(num.Pop());
                        int num1 = string20toInt(num.Pop());
                        num.Push(Inttostring20(Calculate(num1, num2, ope.Pop())));
                    }
                    while (ope.Count != 0 && dictionary[ope.Peek()] > dictionary[text])
                    {
                        int num2 = string20toInt(num.Pop());
                        int num1 = string20toInt(num.Pop());
                        num.Push(Inttostring20(Calculate(num1, num2, ope.Pop())));
                    }
                    ope.Push(text);
                }
                else if (text == "(")
                {
                    ope.Push(text);
                }
                else if (text == ")")
                {
                    if (last != "")
                    {
                        num.Push(last);
                        last = "";
                    }
                    if (ope.Peek() == "*" || ope.Peek() == "/")
                    {
                        int num2 = string20toInt(num.Pop());
                        int num1 = string20toInt(num.Pop());
                        num.Push(Inttostring20(Calculate(num1, num2, ope.Pop())));
                    }
                    while (ope.Peek() != "(")
                    {
                        int num2 = string20toInt(num.Pop());
                        int num1 = string20toInt(num.Pop());
                        num.Push(Inttostring20(Calculate(num1, num2, ope.Pop())));
                    }
                    ope.Pop();
                }
                else
                {
                    if (text != " ")
                        last += text;
                }
            }
            if (last != "")
                num.Push(last);
            Queue<string> nums = new Queue<string>();
            Queue<string> opes = new Queue<string>();
            while (num.Count != 0)
                nums.Enqueue(num.Pop());
            while (ope.Count != 0)
                opes.Enqueue(ope.Pop());
            int max_count = opes.Count;
            int count = 0;
            while (count < max_count)
            {
                string op = opes.Dequeue();
                int num2 = string20toInt(nums.Dequeue());
                int num1 = string20toInt(nums.Peek());
                if (dictionary[op] == 2)
                {
                    num1 = string20toInt(nums.Dequeue());
                    nums.Enqueue(Inttostring20(Calculate(num1, num2, op)));
                }
                else
                {
                    opes.Enqueue(op);
                    nums.Enqueue(Inttostring20(num2));
                }
                count++;
            }
            nums.Enqueue(nums.Dequeue());
            while (opes.Count != 0)
            {
                int num2 = string20toInt(nums.Dequeue());
                int num1 = string20toInt(nums.Dequeue());
                nums.Enqueue(Inttostring20(Calculate(num1, num2, opes.Dequeue())));
            }
            txtAns.Text = nums.First();
        }
        int Calculate(int a, int b, string operand)
        {
            int ans = 0;
            switch (operand)
            {
                case "+":
                    ans = a + b;
                    break;
                case "-":
                    ans = a - b;
                    break;
                case "*":
                    ans = a * b;
                    break;
                case "/":
                    ans = a / b;
                    break;
            }
            return ans;
        }
        string Inttostring20(int num)
        {
            List<string> word = new List<string>()
            {
                "0",
                "1",
                "2",
                "3",
                "4",
                "5",
                "6",
                "7",
                "8",
                "9",
                "A",
                "B",
                "C",
                "D",
                "E",
                "F",
                "G",
                "H",
                "I",
                "J",
            };
            string ans = "";
            while (num != 0)
            {
                ans = word[num % 20] + ans;
                num = num / 20;
            }
            return ans == "" ? "0" : ans;
        }
        int string20toInt(string num)
        {
            List<string> word = new List<string>()
            {
                "0",
                "1",
                "2",
                "3",
                "4",
                "5",
                "6",
                "7",
                "8",
                "9",
                "A",
                "B",
                "C",
                "D",
                "E",
                "F",
                "G",
                "H",
                "I",
                "J",
            };
            int sum = 0;
            for (int i = num.Length - 1; i >= 0; i--)
            {
                sum += (int)(word.IndexOf(num[i].ToString()) * Math.Pow(20, num.Length - 1 - i));
            }
            return sum;
        }
    }
}
