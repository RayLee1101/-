using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Engineer101_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<List<Point>> wa = new List<List<Point>>();
        bool AnsTrue = false;
        private void btnSend_Click(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader(Directory.GetCurrentDirectory() + @"\" + txtfile.Text);
            string[][] map = new string[8][];
            for (int i = 0; i < 8; i++) 
            {
                map[i] = sr.ReadLine().Split(' ');
            }
            Point p = new Point(0,0);
            Walk(map, new List<Point>() { p }, p);
        }
        void Check(string[][] map,ref List<Point> walking,Point p) {
            if (walking.IndexOf(p) != -1)
            {
                return;
            }
            walking.Add(new Point(p.X, p.Y));
            if (p.X == 7 && p.Y == 7)
            {
                AnsTrue = true;
                walking.ForEach(x =>
                {
                    txtout.Text += "(" + x.Y + "," + x.X + ")";
                });
                txtout.Text += "\r\n";
            }
            else
                Walk(map, walking, new Point(p.X, p.Y));
        }
        void Walk(string[][] map, List<Point> walking, Point p)
        {
            if (!AnsTrue)
            {
                if (p.Y - 1 >= 0 && map[p.Y - 1][p.X] != "1")
                {
                    Check(map,ref walking,new Point(p.X,p.Y - 1));
                }
                if (p.Y - 1 >= 0 && p.X + 1 <= 7 && map[p.Y - 1][p.X + 1] != "1")
                {
                    Check(map, ref walking, new Point(p.X + 1, p.Y - 1));
                }
                if (p.X + 1 <= 7 && map[p.Y][p.X + 1] != "1")
                {
                    Check(map, ref walking, new Point(p.X + 1, p.Y));
                }
                if (p.X + 1 <= 7 && p.Y + 1 <= 7 && map[p.Y + 1][p.X + 1] != "1")
                {
                    Check(map, ref walking, new Point(p.X + 1, p.Y + 1));
                }
                if (p.Y + 1 <= 7 && map[p.Y + 1][p.X] != "1")
                {
                    Check(map, ref walking, new Point(p.X, p.Y + 1));
                }
                if (p.X - 1 >= 0 && p.Y + 1 <= 7 && map[p.Y + 1][p.X - 1] != "1")
                {
                    Check(map, ref walking, new Point(p.X - 1, p.Y + 1));
                }
                if (p.X - 1 >= 0 && map[p.Y][p.X - 1] != "1")
                {
                    Check(map, ref walking, new Point(p.X - 1, p.Y));
                }
                if (p.X - 1 >= 0 && p.Y - 1 >= 0 && map[p.Y - 1][p.X - 1] != "1")
                {
                    Check(map, ref walking, new Point(p.X - 1, p.Y - 1));
                }
            }
        }
    }
}
