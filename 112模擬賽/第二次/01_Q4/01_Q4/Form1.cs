using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01_Q4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        List<List<int>> blocks = new List<List<int>>();

        private void button1_Click(object sender, EventArgs e)
        {
            blocks = new List<List<int>>();
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            Random rand = new Random();
            if(textBox1.Text != "")
            {
                int num = Convert.ToInt32(textBox1.Text);
                for(int i = 0; i < num; i++)
                {
                    List<int> n = new List<int>();
                    n.Add(rand.Next(0,610));
                    n.Add(rand.Next(0,450));
                    n.Add(rand.Next(10,30));
                    n.Add(rand.Next(10,30));
                    blocks.Add(n);
                    g.DrawRectangle(new Pen(Color.Black),n[0], n[1], n[2], n[3]);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int num = 0;
            Graphics g = pictureBox1.CreateGraphics();
            for (int i = 0; i < blocks.Count; i++)
            {
                bool add = false;
                for(int j = 0; j < blocks.Count;j++) 
                {
                    if( j != i)
                    {
                        List<int> b1 = blocks[i].ToList();
                        List<int> b2 = blocks[j].ToList();
                        bool state = false;
                        if (b1[0] >= b2[0] && b1[0] <= b2[0] + b2[2] && b1[1] >= b2[1] && b1[1] <= b2[1] + b2[3])
                            state = true;
                        if (b1[0] >= b2[0] && b1[0] <= b2[0] + b2[2] && b1[1] + b1[3] >= b2[1] && b1[1] + b1[3] <= b2[1] + b2[3])
                            state = true;
                        if (b1[0] + b1[2] >= b2[0] && b1[0] + b1[2] <= b2[0] + b2[2] && b1[1] >= b2[1] && b1[1] <= b2[1] + b2[3])
                            state = true;
                        if (b1[0] + b1[2] >= b2[0] && b1[0] + b1[2] <= b2[0] + b2[2] && b1[1] + b1[3] >= b2[1] && b1[1] + b1[3] <= b2[1] + b2[3])
                            state = true;
                        if (b2[0] >= b1[0] && b2[0] <= b1[0] + b1[2] && b2[1] >= b1[1] && b2[1] <= b1[1] + b1[3])
                            state = true;
                        if (b2[0] >= b1[0] && b2[0] <= b1[0] + b1[2] && b2[1] + b2[3] >= b1[1] && b2[1] + b2[3] <= b1[1] + b1[3])
                            state = true;
                        if (b2[0] + b2[2] >= b1[0] && b2[0] + b2[2] <= b1[0] + b1[2] && b2[1] >= b1[1] && b2[1] <= b1[1] + b1[3])
                            state = true;
                        if (b2[0] + b2[2] >= b1[0] && b2[0] + b2[2] <= b1[0] + b1[2] && b2[1] + b2[3] >= b1[1] && b2[1] + b2[3] <= b1[1] + b1[3])
                            state = true;
                        if (b1[0] == b2[0] + b2[2] || b2[0] == b1[0] + b1[2] || b1[1] == b2[1] + b2[3] || b2[1] == b1[1] + b1[3])
                            state = false;
                        if (state)
                        {
                            add = true;
                            List<int> x = new int[] { b1[0], b1[0] + b1[2], b2[0], b2[0] + b2[2] }.ToList();
                            List<int> y = new int[] { b1[1], b1[1] + b1[3], b2[1], b2[1] + b2[3] }.ToList();
                            x.Sort();
                            y.Sort();
                            g.FillRectangle(new SolidBrush(Color.Black), x[1], y[1], x[2] - x[1], y[2] - y[1]);
                        }
                    }
                }
                if (add) num++;
            }
            textBox2.Text = num.ToString();
        }
    }
}
