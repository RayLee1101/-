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
                    label[j, i] = l;
                }
                c = c == Color.Orange ? Color.White : Color.Orange;
            }
            g = panel1.CreateGraphics();
        }
        Label[,] label = new Label[8, 8];
        Point[] data = new Point[]
        {
            new Point(-1, 2),
            new Point(1, 2),
            new Point(2, -1),
            new Point(2, 1),
            new Point(-1, -2),
            new Point(1, -2),
            new Point(-2, 1),
            new Point(-2, -1),
        };
        List<Point> ans = new List<Point>();
        int cc = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            Point horse = new Point(int.Parse(txtX.Text), int.Parse(txtY.Text));
            for (int i = 0; i < panel1.Controls.Count; i++)
            {
                panel1.Controls[i].Text = "";
            }
            Pen c = new Pen(Color.Red);
            ans.Add(horse);
            label[horse.X, horse.Y].Text = ans.Count.ToString();
            int count = 0;
            
            while (ans.Count != 64)
            {
                while (Move_Possible(ans.Last(), data[count].X, data[count].Y)) { }
                if (count == 7)
                    cc += 1;
                count = count == 7 ? 0 : count + 1;
                if (cc >= 2 && ans.Count != 1)
                {
                    label[ans.Last().X, ans.Last().Y].Text = "";
                    ans.RemoveAt(ans.Count - 1);
                    cc = 0;
                }
            }
        }

        bool Move_Possible(Point now, int x, int y)
        {
            if(now.X + x <= 7 && now.X + x >= 0 && 
                now.Y + y <= 7 && now.Y + y >= 0 && 
                label[now.X + x,now.Y + y].Text == "" && ans.Count != 64)
            {
                cc = 0;
                ans.Add(new Point(now.X + x, now.Y + y));
                label[now.X + x, now.Y + y].Text = ans.Count.ToString();
                return true;
            }else
            {
                return false;
            }
        }
    }
}
