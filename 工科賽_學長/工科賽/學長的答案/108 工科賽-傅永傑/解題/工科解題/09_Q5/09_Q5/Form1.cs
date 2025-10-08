using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _09_Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            txtback.Text = post(txtmiddle.Text, true);
            txtorder.Text = post(txtmiddle.Text, false);
        }
        private void button3_Click(object sender, EventArgs e)
        {
            txtmiddle.Text = posttom(txtback.Text);
            txtorder.Text = post(txtmiddle.Text, false);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtmiddle.Text = prefixtom(txtorder.Text);
            txtback.Text = post(txtmiddle.Text, true);
        }
        Dictionary<string, int> dictionary = new Dictionary<string, int>
        {
            { "+", 1 },
            { "*", 2 },
            { "/", 2 },
            { "-", 1 },
            { "", 0 },
            { "(", 0 },
            { ")", 0 },
        };

        // 後序
        private string post(string s, bool isPost)
        {
            string toStack = isPost ? "(" : ")";
            string toOutput = isPost ? ")" : "(";
            Stack<string> stack = new Stack<string>();
            Stack<string> output = new Stack<string>();
            s = isPost ? s : StrReverse(s);
            for (int i = 0; i < s.Length; i++)
            {
                string data = s[i].ToString();
                if (data == toStack)
                    stack.Push(data);
                else if ("+-*/".IndexOf(data) != -1)
                {
                    while (stack.Count != 0 && dictionary[stack.Peek()] >= dictionary[data])
                        output.Push(stack.Pop());
                    stack.Push(data);
                }
                else if (data == toOutput)
                {
                    while (stack.Peek() != toStack)
                        output.Push(stack.Pop());
                    stack.Pop();
                }
                else
                    output.Push(data);
            }
            while (stack.Count != 0)
                output.Push(stack.Pop());
            return isPost ? String.Join("",output.Reverse()) : String.Join("", output);

        }

        // 後序轉中序
        private string posttom(string s)
        {
            Stack<string> stack = new Stack<string>();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i].ToString() == "+" || s[i].ToString() == "-" || s[i].ToString() == "*" || s[i].ToString() == "/")
                {
                    string s2 = stack.Pop();
                    string s1 = stack.Pop();
                    stack.Push(s1 + s[i].ToString() + s2);
                }
                else
                {
                    stack.Push(s[i].ToString());
                }
            }
            return stack.Pop();
        }

        // 前序轉中序
        private string prefixtom(string s)
        {
            s = StrReverse(s);
            Stack<string> stack = new Stack<string>();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i].ToString() == "+" || s[i].ToString() == "-" || s[i].ToString() == "*" || s[i].ToString() == "/")
                {
                    string s2 = stack.Pop();
                    string s1 = stack.Pop();
                    stack.Push(s1 + s[i].ToString() + s2);
                }
                else
                {
                    stack.Push(s[i].ToString());
                }
            }
            return StrReverse(stack.Pop());
        }

        // 字串反轉
        private string StrReverse(string s)
        {
            int[] a = new int[] { 1, 2, 3, 3, 4, 5, 6, 7 };
            a = a.OrderBy(x => x).ToArray();
            char[] arr = s.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }
    }
}
