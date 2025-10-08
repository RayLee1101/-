using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _11_Q4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dlist.Add(new Point[]{
                new Point(0,0),
                new Point(0,1),
                new Point(0,2)
            });

            dlist.Add(new Point[]{
                new Point(1,0),
                new Point(1,1),
                new Point(1,2)
            });

            dlist.Add(new Point[]{
                new Point(2,0),
                new Point(2,1),
                new Point(2,2)
            });

            dlist.Add(new Point[]{
                new Point(0,0),
                new Point(1,0),
                new Point(2,0)
            });

            dlist.Add(new Point[]{
                new Point(0,1),
                new Point(1,1),
                new Point(2,1)
            });

            dlist.Add(new Point[]{
                new Point(0,2),
                new Point(1,2),
                new Point(2,2)
            });

            dlist.Add(new Point[]{
                new Point(0,0),
                new Point(1,1),
                new Point(2,2)
            });

            dlist.Add(new Point[]{
                new Point(0,2),
                new Point(1,1),
                new Point(2,0)
            });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            click(0,0,button1);
        }
        string name_a = "", name_b = "";
        string[,] map = new string[3,3];
        bool end = false;

        public void click(int x,int y,Button btn)
        {
            if(name_a == "" || name_b == ""){
                bool can = false;
                if (textBox1.Text.Length >= 1 && textBox2.Text.Length >= 1)
                {
                    if ((textBox1.Text[0] >= 'A' && textBox1.Text[0] <= 'Z') || (textBox1.Text[0] >= 'a' && textBox1.Text[0] <= 'z'))
                    {
                        if ((textBox2.Text[0] >= 'A' && textBox2.Text[0] <= 'Z') || (textBox2.Text[0] >= 'a' && textBox2.Text[0] <= 'z'))
                        {
                            name_a = textBox1.Text;
                            name_b = textBox2.Text;
                            can = true;
                        }
                    }
                }
                if (!can)
                {
                    MessageBox.Show("輸入符號無效!");
                    return;
                }
            }
            btn.Text = name_a;
            btn.Enabled = false;
            map[x, y] = name_a;
            text();
            check();
            if(!end){
                Random r = new Random();
                int rx = r.Next(0,3);
                int ry = r.Next(0,3);
                while (map[rx, ry] != null)
                {
                    rx = r.Next(0, 3);
                    ry = r.Next(0, 3);
                }
                map[rx,ry] = name_b;
                text();
                check();
            }
        }
        List<Point[]> dlist = new List<Point[]>();


        public void check()
        {
            int n = 0;
            foreach (Point[] p in dlist)
            {
                string a = map[p[0].X, p[0].Y];
                bool win = true;
                foreach (Point b in p)
                {
                    if(map[b.X,b.Y] != a){
                        win = false;
                    }
                    if (map[b.X, b.Y] == "" || map[b.X, b.Y] == null)
                    {
                        n++;
                    }
                }
                if(win && a != "" && a != null){
                    button1.Enabled = false;
                    button2.Enabled = false;
                    button3.Enabled = false;
                    button4.Enabled = false;
                    button5.Enabled = false;
                    button6.Enabled = false;
                    button7.Enabled = false;
                    button8.Enabled = false;
                    button9.Enabled = false;
                    if(a == name_a){
                        label3.Text = "甲方獲勝!";
                        end = true;
                        return;
                    }
                    else if (a == name_b) {
                        label3.Text = "乙方獲勝!";
                        end = true;
                        return;
                    }
                    
                }
            }
            if(n == 0)
            {
                end = true;
                label3.Text = "和局.";
                button1.Enabled = false;
                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
                button7.Enabled = false;
                button8.Enabled = false;
                button9.Enabled = false;
            }

        }

        public void text()
        {
            button1.Text = map[0, 0];
            button2.Text = map[1, 0];
            button3.Text = map[2, 0];

            button4.Text = map[0, 1];
            button5.Text = map[1, 1];
            button6.Text = map[2, 1];

            button7.Text = map[0, 2];
            button8.Text = map[1, 2];
            button9.Text = map[2, 2];
        }

        private void button2_Click(object sender, EventArgs e)
        {
            click(1, 0, button2);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            click(2, 0, button3);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            click(0, 1, button4);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            click(1, 1, button5);

        }

        private void button6_Click(object sender, EventArgs e)
        {
            click(2, 1, button6);

        }

        private void button7_Click(object sender, EventArgs e)
        {
            click(0, 2, button7);

        }

        private void button8_Click(object sender, EventArgs e)
        {
            click(1, 2, button8);

        }

        private void button9_Click(object sender, EventArgs e)
        {
            click(2, 2, button9);

        }
    }
}
