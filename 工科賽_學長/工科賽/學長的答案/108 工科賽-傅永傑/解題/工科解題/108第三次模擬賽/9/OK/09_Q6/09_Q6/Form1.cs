using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace _09_Q6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[,] map = new string[6, 6];
        PictureBox[,] pbar = new PictureBox[6, 6];
        string mod = "AC";
        Bitmap bmp = new Bitmap(200,200);
        private void pictureBox31_Click(object sender, EventArgs e)
        {
            PictureBox pb = (PictureBox)sender;
            map[(int)Math.Floor((double)(pb.Location.X - 12) / 90), (int)Math.Floor((double)(pb.Location.Y - 12) / 90)] = mod;
            pb.BackgroundImage = bmp;
            Check();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            PictureBox pb = (PictureBox)sender;
            bmp = new Bitmap(pb.BackgroundImage);
            mod = pb.Tag.ToString();
        }

        List<List<Point>> ans = new List<List<Point>>();
        void Check()
        {
            int[,] num = new int[6, 6];
            List<Point> AC = new List<Point>();
            List<Point> LED = new List<Point>();
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    Graphics g = pbar[j, i].CreateGraphics();
                    if (map[j, i] == "AC")
                        AC.Add(new Point(j, i));
                    if (map[j, i] == "LED")
                    {
                        LED.Add(new Point(j, i));
                        pbar[j, i].BackgroundImage = pictureBox4.BackgroundImage;
                    }
                    if (map[j, i] == "L1")
                    {
                        pbar[j, i].BackgroundImage = pictureBox2.BackgroundImage;
                    }
                    else if (map[j, i] == "L2")
                    {
                        pbar[j, i].BackgroundImage = pictureBox3.BackgroundImage;
                    }
                    else if (map[j, i] == "L3")
                    {
                        pbar[j, i].BackgroundImage = pictureBox6.BackgroundImage;
                    }
                }
            }
            ans = new List<List<Point>>();
            for (int i = 0; i < AC.Count; i++)
            {
                for (int j = 0; j < LED.Count; j++)
                {
                    Run(AC[i], LED[j], new List<Point>() { AC[i] });
                }
            }
            Draw(ans);
            ans = new List<List<Point>>();
        }
        void Draw(List<List<Point>> p)
        {
            Pen pp = new Pen(Color.Red, 12);
            p.ForEach(x =>
            {
                for (int i = 1; i < x.Count - 1; i++)
                {
                    Point now = x[i];
                    Graphics g = pbar[now.X, now.Y].CreateGraphics();
                    if (map[now.X, now.Y] != "L2")
                    {
                        if (now.X - 1 >= 0 && x.Any(y => y.X == now.X - 1 && y.Y == now.Y))
                        {
                            g.DrawLine(pp, 45, 45, 0, 45);
                        }
                        if (now.X + 1 < 6 && x.Any(y => y.X == now.X + 1 && y.Y == now.Y))
                        {
                            g.DrawLine(pp, 45, 45, 90, 45);
                        }
                    }
                    if (map[now.X, now.Y] != "L1")
                    {
                        if (now.Y - 1 >= 0 && x.Any(y => y.X == now.X && y.Y == now.Y - 1))
                        {
                            g.DrawLine(pp, 45, 45, 45, 0);
                        }
                        if (now.Y + 1 < 6 && x.Any(y => y.X == now.X && y.Y == now.Y + 1))
                        {
                            g.DrawLine(pp, 45, 45, 45, 90);
                        }
                    }
                }
                Point last1 = x[x.Count - 2];
                Graphics gc = pbar[last1.X, last1.Y].CreateGraphics();
                if (map[last1.X, last1.Y] != "L2")
                {
                    if (last1.X - 1 >= 0 && x.Any(y => y.X == last1.X - 1 && y.Y == last1.Y))
                    {
                        gc.DrawLine(pp, 45, 45, 0, 45);
                    }
                    if (last1.X + 1 < 6 && x.Any(y => y.X == last1.X + 1 && y.Y == last1.Y))
                    {
                        gc.DrawLine(pp, 45, 45, 90, 45);
                    }
                }
                if (map[last1.X, last1.Y] != "L1")
                {
                    if (last1.Y - 1 >= 0 && x.Any(y => y.X == last1.X && y.Y == last1.Y - 1))
                    {
                        gc.DrawLine(pp, 45, 45, 45, 0);
                    }
                    if (last1.Y + 1 < 6 && x.Any(y => y.X == last1.X && y.Y == last1.Y + 1))
                    {
                        gc.DrawLine(pp, 45, 45, 45, 90);
                    }
                }
                pbar[x.Last().X, x.Last().Y].BackgroundImage = pbRed.BackgroundImage;
            });
        }
        void Run(Point start, Point end, List<Point> walk)
        {
            if (start.X - 1 >= 0 && (map[start.X - 1, start.Y] == "L1" || map[start.X - 1, start.Y] == "L3" || map[start.X - 1, start.Y] == "LED") && !walk.Any(x => x.X == start.X - 1 && x.Y == start.Y))
            {
                Point now = new Point(start.X - 1, start.Y);
                List<Point> new_list = new List<Point>(walk);
                new_list.Add(now);
                if (now == end)
                {
                    ans.Add(new_list);
                    return;
                }
                else
                    Run(now, end, new_list);
            }
            if (start.X + 1 < 6 && (map[start.X + 1, start.Y] == "L1" || map[start.X + 1, start.Y] == "L3" || map[start.X + 1, start.Y] == "LED") && !walk.Any(x => x.X == start.X + 1 && x.Y == start.Y))
            {
                Point now = new Point(start.X + 1, start.Y);
                List<Point> new_list = new List<Point>(walk);
                new_list.Add(now);
                if (now == end)
                {
                    ans.Add(new_list);
                    return;
                }
                else
                    Run(now, end, new_list);
            }
            if (start.Y - 1 >= 0 && (map[start.X, start.Y - 1] == "L2" || map[start.X, start.Y - 1] == "L3" || map[start.X, start.Y - 1] == "LED") && !walk.Any(x => x.X == start.X && x.Y == start.Y - 1))
            {
                Point now = new Point(start.X, start.Y - 1);
                List<Point> new_list = new List<Point>(walk);
                new_list.Add(now);
                if (now == end)
                {
                    ans.Add(new_list);
                    return;
                }
                else
                    Run(now, end, new_list);
            }
            if (start.Y + 1 < 6 && (map[start.X, start.Y + 1] == "L2" || map[start.X, start.Y + 1] == "L3" || map[start.X, start.Y + 1] == "LED") && !walk.Any(x => x.X == start.X && x.Y == start.Y + 1))
            {
                Point now = new Point(start.X, start.Y + 1);
                List<Point> new_list = new List<Point>(walk);
                new_list.Add(now);
                if (now == end)
                {
                    ans.Add(new_list);
                    return;
                }
                else
                    Run(now, end, new_list);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            bmp = new Bitmap(pictureBox5.BackgroundImage);
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    Controls["p" + j.ToString() + "_" + i.ToString()].BackgroundImage = pictureBox5.BackgroundImage;
                    pbar[j, i] = (PictureBox)Controls["p" + j.ToString() + "_" + i.ToString()];
                    map[j, i] = "SPACE";
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    Controls["p" + j.ToString() + "_" + i.ToString()].BackgroundImage = pictureBox5.BackgroundImage;
                    map[j, i] = "SPACE";
                }
            }
        }
    }
}
