using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _09_Q4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Dictionary<string, int> dictionary = new Dictionary<string, int>()
        {
            { "+",1 },
            { "-",1 },
            { "*",2 },
            { "/",2 },
            { "^",3 },
            { "",0 },
            { "(",0 },
        };
        private void button1_Click(object sender, EventArgs e)
        {
            Stack<double> num = new Stack<double>();
            Stack<string> ope = new Stack<string>();
            string lastnum = "";
            for (int i = 0; i < txtData.Text.Length; i++)
            {
                if (txtData.Text[i].ToString() == "(")
                {
                    if (lastnum != "")
                    {
                        num.Push(double.Parse(lastnum));
                        lastnum = "";
                    }
                    ope.Push(txtData.Text[i].ToString());
                }
                else if (txtData.Text[i].ToString() == "+" || txtData.Text[i].ToString() == "-" || txtData.Text[i].ToString() == "*" || txtData.Text[i].ToString() == "/" || txtData.Text[i].ToString() == "^")
                {
                    if (lastnum != "")
                    {
                        num.Push(double.Parse(lastnum));
                        lastnum = "";
                    }
                    while (ope.Count != 0 && dictionary[ope.Peek()] > dictionary[txtData.Text[i].ToString()])
                    {
                        double i2 = num.Pop();
                        double i1 = num.Pop();
                        if (ope.Peek() == "*")
                            num.Push(i1 * i2);
                        else if (ope.Peek() == "/")
                            num.Push(i1 / i2);
                        else if (ope.Peek() == "^")
                            num.Push(Math.Pow(i1, i2));
                        ope.Pop();
                    }
                    ope.Push(txtData.Text[i].ToString());
                }
                else if(txtData.Text[i].ToString() == ")")
                {
                    if (lastnum != "")
                    {
                        num.Push(double.Parse(lastnum));
                        lastnum = "";
                    }
                    while (ope.Peek() != "(")
                    {
                        double i2 = num.Pop();
                        double i1 = num.Pop();
                        if (ope.Peek() == "+")
                            num.Push(i1 + i2);
                        else if (ope.Peek() == "-")
                            num.Push(i1 - i2);
                        ope.Pop();
                    }
                    ope.Pop();
                }
                else
                {
                    lastnum += txtData.Text[i].ToString();
                }
            }
            if (lastnum != "")
            {
                num.Push(double.Parse(lastnum));
                lastnum = "";
            }
            while (ope.Count != 0)
            {
                string opea = ope.Pop();
                double i2 = num.Pop();
                double i1 = num.Pop();
                if (opea == "+")
                    num.Push(i1 + i2);
                if (opea == "-")
                    num.Push(i1 - i2);
                if (opea == "*")
                    num.Push(i1 * i2);
                if (opea == "/")
                    num.Push(i1 / i2);
                if (opea == "^")
                    num.Push(Math.Pow(i1, i2));
            }
            txtAns.Text = num.Pop().ToString();
        }
    }
}
