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
            Clear();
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
            Queue<int> num = new Queue<int>();
            Queue<string> ope = new Queue<string>();
            for (int i = 0; i < tbs.Count; i++)
            {
                string text = tbs[i].Text;
                if (text[0] == 'x')
                {
                    text = text.Substring(2);
                    Eval.JScriptEvaluate("50x",VsaEngine.CreateEngine());
                }
                else
                {
                    text = text.Substring(2);
                }
            }
        }
    }
}
