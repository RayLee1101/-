using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.JScript;
using Microsoft.JScript.Vsa;
using Microsoft.VisualBasic;

namespace _09_Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Graphics g;
        private void Form1_Load(object sender, EventArgs e)
        {
            g = p1.CreateGraphics();
            
        }
        List<TextBox> tbs = new List<TextBox>();
        private void button1_Click(object sender, EventArgs e)
        {
            if (tbs.Count == 20)
                return;
            TextBox tb = new TextBox();
            tb.Size = new Size(500, 22);
            tb.Location = new Point(0, 25 * tbs.Count);
            tbs.Add(tb);
            panel1.Controls.Add(tb);
        }
        void Clear()
        {
            g.Clear(Color.White);
            g.DrawLine(Pens.LightGray, 150, 0, 150, 600);
            g.DrawLine(Pens.LightGray, 0, 150, 600, 150);
            g.DrawLine(Pens.LightGray, 450, 0, 450, 600);
            g.DrawLine(Pens.LightGray, 0, 450, 600, 450);
            g.DrawLine(Pens.Black, 300, 0, 300, 600);
            g.DrawLine(Pens.Black, 0, 300, 600, 300);
            g.DrawString("10", label1.Font, Brushes.Black, new PointF(285, 0));
            g.DrawString("5", label1.Font, Brushes.Black, new PointF(290, 145));
            g.DrawString("0", label1.Font, Brushes.Black, new PointF(290, 300));
            g.DrawString("-5", label1.Font, Brushes.Black, new PointF(285, 445));
            g.DrawString("-10", label1.Font, Brushes.Black, new PointF(280, 590));

            g.DrawString("-10", label1.Font, Brushes.Black, new PointF(0, 300));
            g.DrawString("-5", label1.Font, Brushes.Black, new PointF(140, 300));
            g.DrawString("5", label1.Font, Brushes.Black, new PointF(440, 300));
            g.DrawString("10", label1.Font, Brushes.Black, new PointF(585, 300));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Clear();
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            Pen p;
            for (int i = 0; i < tbs.Count; i++)
            {
                p = new Pen(Color.FromArgb(ra.Next(0, 256), ra.Next(0, 256), ra.Next(0, 256)));
                string text = tbs[i].Text;
                List<PointF> data = new List<PointF>();
                if (text[0] == 'x')
                {
                    text = text.Substring(2);
                    for (float j = -10; j <= 10; j+= 0.1f)
                    {
                        string expression = Change(text, "y", j);
                        data.Add(new PointF(float.Parse(Eval.JScriptEvaluate(expression, VsaEngine.CreateEngine()).ToString()), j));
                    }
                }
                else
                {
                    text = text.Substring(2);
                    for (float j = -10; j <= 10; j += 0.1f)
                    {
                        string expression = Change(text, "x", j);
                        data.Add(new PointF(j, float.Parse(Eval.JScriptEvaluate(expression, VsaEngine.CreateEngine()).ToString())));
                    }
                }
                PointF[] draw = data.Select(x => new PointF(300 + (x.X * 30), 300 - (x.Y * 30))).Where(x => x.X >= 0 && x.X <= 600 && x.Y >= 0 && x.Y <= 600).ToArray();
                g.DrawCurve(p, draw);
            }
            
        }
        string Change(string text, string replace, double num)
        {
            Stack<string> queue = new Stack<string>();
            string last = "";
            bool mode = false;
            for (int i = 0; i < text.Length; i++)
            {
                string str = text[i].ToString();
                if (str == "^")
                {
                    mode = true;
                    continue;
                }
                if (Information.IsNumeric(str))
                    last += str;
                else if (str.ToLower() == "s" || str.ToLower() == "i" || str.ToLower() == "n" || str.ToLower() == "c" || str.ToLower() == "o")
                    last += str;
                else
                {
                    if (str == replace && Information.IsNumeric(last))
                    {
                        queue.Push((num * int.Parse(last)).ToString());
                        last = "";
                        continue;
                    }
                    else if (str == replace && last != "" && !Information.IsNumeric(last))
                    {
                        if (last == "cos")
                            queue.Push(Math.Cos(num).ToString());
                        else if(last == "sin")
                            queue.Push(Math.Sin(num).ToString());
                        last = "";
                        continue;
                    }
                    else if(str == replace)
                    {
                        queue.Push(num.ToString());
                        continue;
                    }
                    if (last != "")
                    {
                        if(mode)
                        {
                            float str_num = float.Parse(queue.Pop());
                            queue.Push(Math.Pow(str_num, float.Parse(last)).ToString());
                            mode = false;
                        }
                        else
                        {
                            queue.Push(last);
                        }
                        last = "";
                    }
                    queue.Push(str);
                }
            }
            if (last != "")
            {
                if (mode)
                {
                    float str_num = float.Parse(queue.Pop());
                    queue.Push(Math.Pow(str_num, float.Parse(last)).ToString());
                    mode = false;
                }
                else
                {
                    queue.Push(last);
                }
            }
            string ans = "";
            while (queue.Count != 0)
                ans = queue.Pop() + ans;
            return ans;
        }
    }
}
