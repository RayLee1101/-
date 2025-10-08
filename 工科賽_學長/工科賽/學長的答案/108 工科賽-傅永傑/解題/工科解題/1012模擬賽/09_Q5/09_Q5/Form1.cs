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
            txtback.Text = post(txtmiddle.Text);
            txtorder.Text = prefix(txtmiddle.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtmiddle.Text = posttom(txtback.Text);
            txtorder.Text = prefix(txtmiddle.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtmiddle.Text = prefixtom(txtorder.Text);
            txtback.Text = post(txtmiddle.Text);
        }
        Dictionary<string, int> dictionary = new Dictionary<string, int>
        {
            { "+", 1 },
            { "*", 2 },
            { "/", 2 },
            { "-", 1 },
            { "", 0 }
        };

        // 後序
        private string post(string s)
        {
            string ans = "";
            Stack<string> stack = new Stack<string>();
            stack.Push("");
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i].ToString() == "+" || s[i].ToString() == "-" || s[i].ToString() == "*" || s[i].ToString() == "/")
                {
                    while (true)
                    {
                        if (dictionary[stack.Peek()] > dictionary[s[i].ToString()])
                        {
                            ans = ans + stack.Pop();
                            continue;
                        }
                        stack.Push(s[i].ToString());
                        break;
                    }
                }
                else
                {
                    ans += s[i].ToString();
                }
            }
            foreach(var item in stack)
            {
                ans += item;
            }
            return ans;
        }

        // 前序
        private string prefix(string s)
        {
            s = StrReverse(s);
            string ans = "";
            Stack<string> stack = new Stack<string>();
            stack.Push("");
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i].ToString() == "+" || s[i].ToString() == "-" || s[i].ToString() == "*" || s[i].ToString() == "/")
                {
                    while (true)
                    {
                        if (dictionary[stack.Peek()] > dictionary[s[i].ToString()])
                        {
                            ans = ans + stack.Pop();
                            continue;
                        }
                        stack.Push(s[i].ToString());
                        break;
                    }
                }
                else
                {
                    ans += s[i].ToString();
                }
            }
            foreach (var item in stack)
            {
                ans += item;
            }
            return StrReverse(ans);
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
            char[] arr = s.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }
    }
}
