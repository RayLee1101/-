using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _09_Q2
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
            Color c = Color.Orange;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Label l = new Label();
                    l.AutoSize = false;
                    l.Size = new Size(100,100);
                    c = c == Color.Orange ? Color.White : Color.Orange;
                    l.BackColor = c;
                    l.Location = new Point(j * 100, i * 100);
                    l.Name = "map" + i.ToString() + j.ToString();
                    panel1.Controls.Add(l);
                }
                c = c == Color.Orange ? Color.White : Color.Orange;
            }
            g = panel1.CreateGraphics();
        }
        Point[] data = new Point[]
        {
            new Point(-1, -2),
            new Point(2, 1),
            new Point(1, 2),
            new Point(-2, -1),
            new Point(-2, 1),
            new Point(-1, 2),
            new Point(1, -2),
            new Point(2, -1),
        };
        List<Point> ans = new List<Point>();
        private void button1_Click(object sender, EventArgs e)
        {
            Point horse = new Point(int.Parse(txtX.Text), int.Parse(txtY.Text));
            for (int i = 0; i < panel1.Controls.Count; i++)
            {
                panel1.Controls[i].Text = "";
            }
            List<Point> walk = new List<Point>();
            walk.Add(horse);
            Pen c = new Pen(Color.Red);
            Queue<List<Point>> queue = new Queue<List<Point>>();
            queue.Enqueue(walk);

        }
    }
}
