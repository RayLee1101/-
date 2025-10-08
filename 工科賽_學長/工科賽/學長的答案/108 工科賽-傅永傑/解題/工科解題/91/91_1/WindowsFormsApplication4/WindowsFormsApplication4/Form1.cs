using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int[][] map = new int[10][];
        int[][] oldmap = new int[10][];
        Random r = new Random(Guid.NewGuid().GetHashCode());
        Point s = new Point();
        Point t = new Point();
        private void InitMap()
        {
            s = new Point(0,0);
            t = new Point(0,0);
            for (int i = 1; i < 10; i++) 
            {
                map[i] = new int[10];
                for (int j = 1; j < 10; j++) 
                {
                    map[i][j] = 0;
                }
            }
            oldmap = (int[][])map.Clone();
        }
        private void ShowMap()
        {
            for (int i = 1; i <= 9; i++) 
            {
                for (int j = 1; j <= 9; j++)
                {
                    int k = (i - 1) * 9 + j;
                    panel1.Controls["Textbox" + k].Text = "";
                    if (map[i][j] == 0 || map[i][j] == -2)
                    {
                        panel1.Controls["Textbox" + k].BackColor = Color.White;
                    }
                    else if (map[i][j] == -1)
                    {
                        panel1.Controls["Textbox" + k].BackColor = Color.Black;
                    }
                    else if (map[i][j] == -3)
                    {
                        panel1.Controls["Textbox" + k].BackColor = Color.Gray;
                    }
                    else
                    {
                        panel1.Controls["Textbox" + k].Text = map[i][j].ToString();
                    }
                }
            }

            int k2 = (s.X - 1) * 9 + s.Y;
            if (k2 >= 1 && k2 <= 81)
            {
                panel1.Controls["Textbox" + k2].Text = "S";
            }
            k2 = (t.X - 1) * 9 + t.Y;
            if (k2 >= 1 && k2 <= 81)
            {
                panel1.Controls["Textbox" + k2].Text = "T";
            }
        }
        private void RandMap()
        {
            int max = r.Next(20,51);
            lblRand.Text = max.ToString();
            int i = 0;
            while(i < max){
                Point p = GetRandPoint();
                map[p.X][p.Y] = -1;
                i += 1;
            }
            oldmap = (int[][])map.Clone();
        }
        private Point GetRandPoint()
        {
            while (true)
            {
                int x = r.Next(1, 10);
                int y = r.Next(1, 10);
                if (map[x][y] == 0)
                {
                    return new Point(x,y);
                }
            }
        }
        private void SetST()
        {
            map = (int[][])(oldmap.Clone());
            s = GetRandPoint();
            t = GetRandPoint();
            while (t == s)
            {
                t = GetRandPoint();
            }
        }
        private void FindPath()
        {
            int w = 1;
            int x = 0, y = 0;
            Stack<Point> q = new Stack<Point>();

            map[s.X][s.Y] = w;
            map[t.X][t.Y] = 0;

            q.Push(new Point(s.X,s.Y));

            while(map[t.X][t.Y] <= 0 && w <= 9*9)
            {
                Stack<Point> q2 = new Stack<Point>();
                while (q.Count > 0) 
                {
                    Point p = q.Pop();
                    ShowMap();
                    Application.DoEvents();
                    Thread.Sleep(100);
                    if(p.X > 1)
                    {
                        if (map[p.X - 1][p.Y] == 0) 
                        {
                            map[p.X - 1][p.Y] = w + 1;
                            q2.Push(new Point(p.X - 1, p.Y));
                        }
                    }
                    if (p.X < 9)
                    {
                        if (map[p.X + 1][p.Y] == 0)
                        {
                            map[p.X + 1][p.Y] = w + 1;
                            q2.Push(new Point(p.X + 1, p.Y));
                        }
                    }
                    if (p.Y > 1)
                    {
                        if (map[p.X][p.Y - 1] == 0)
                        {
                            map[p.X][p.Y - 1] = w + 1;
                            q2.Push(new Point(p.X, p.Y - 1));
                        }
                    }
                    if (p.Y < 9)
                    {
                        if (map[p.X][p.Y + 1] == 0)
                        {
                            map[p.X][p.Y + 1] = w + 1;
                            q2.Push(new Point(p.X, p.Y + 1));
                        }
                    }
                }
                q = q2;
                w += 1;
            }
            x = t.X;
            y = t.Y;
            if (map[t.X][t.Y] == 0)
            {
                txtStatus.Text = "No";
                return;
            }
            while (w >= 1) 
            {
                if (x == s.X && y == s.Y) 
                {
                    map[x][y] = -3;
                    txtStatus.Text = "Yes";
                    break;
                }
                if (x > 1)
                {
                    if (map[x - 1][y] == w - 1)
                    {
                        map[x][y] = -3;
                        x -= 1;
                        w -= 1;
                    }
                }
                if (x < 9)
                {
                    if (map[x + 1][y] == w - 1)
                    {
                        map[x][y] = -3;
                        x += 1;
                        w -= 1;
                        
                    }
                }
                if (y > 1)
                {
                    if (map[x][y - 1] == w - 1)
                    {
                        map[x][y] = -3;
                        y -= 1;
                        w -= 1;
                        
                    }
                }
                if (y < 9)
                {
                    if (map[x][y + 1] == w - 1)
                    {
                        map[x][y] = -3;
                        y += 1;
                        w -= 1;
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            InitMap();
            ShowMap();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            InitMap();
            RandMap();
            ShowMap();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SetST();
            ShowMap();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            int sum = 0;
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    sum += 1;
                    TextBox tb = new TextBox();
                    tb.Location = new Point(49 * i, 49 * j);
                    tb.Font = new System.Drawing.Font("Calibri",24,FontStyle.Bold);
                    tb.TextAlign = HorizontalAlignment.Center;
                    tb.Multiline = true;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    tb.Size = new Size(50,50);
                    tb.Name = "Textbox" + sum;
                    panel1.Controls.Add(tb);
                    
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FindPath();
            ShowMap();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
