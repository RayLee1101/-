using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            pictureBox1.MouseDown += this.pclick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            g = Graphics.FromImage(img);
            pictureBox1.Image = img;
            Bitmap b = new Bitmap(20, 20);
            Graphics bg = Graphics.FromImage(b);
            bg.FillEllipse(Brushes.Black, 0, 0, 19, 19);
            pictureBox2.Image = b;

            b = new Bitmap(20, 20);
            bg = Graphics.FromImage(b);
            bg.DrawArc(new Pen(Color.Blue, 2), 0, 0, 19, 19, 0, 360);
            pictureBox3.Image = b;

            b = new Bitmap(20, 20);
            bg = Graphics.FromImage(b);
            bg.DrawRectangle(new Pen(Color.Red, 2), 0, 0, 20, 20);
            pictureBox4.Image = b;
            draw();
        }
        Bitmap img = new Bitmap(600, 600);
        Graphics g;
        int[,] map = new int[11, 11];
        Point start, end;
        List<Point> redline;
        int lclick = -1;

        public void draw()
        {
            Pen p = new Pen(Color.Black, 2);
            g.FillRectangle(Brushes.White, 0, 0, 600, 600);
            for (int i = 1; i <= 11; i++)
            {
                g.DrawLine(p, 50, i * 50, 550, i * 50);
                g.DrawLine(p, i * 50, 50, i * 50, 550);
            }
            for (int x = 0; x < 11; x++)
            {
                for (int y = 0; y < 11; y++)
                {
                    if (map[x, y] == 1)
                    {
                        g.FillEllipse(Brushes.Black, x * 50 - 10 + 50, y * 50 - 10 + 50, 20, 20);
                    } else if (map[x, y] == 2)
                    {
                        g.DrawArc(new Pen(Color.Blue, 2), x * 50 - 10 + 50, y * 50 - 10 + 50, 20, 20, 0, 360);
                    } else if (map[x, y] == 3)
                    {
                        g.DrawRectangle(new Pen(Color.Red, 2), x * 50 - 10 + 50, y * 50 - 10 + 50, 20, 20);
                    }
                }
            }
            if (redline == null)
            {
                label4.Text = "規劃路線失敗";
            }
            else
            {
                label4.Text = "規劃路線成功";
                List<Point> line = new List<Point>();
                for (int i = 0; i <= redline.Count() - 1; i++)
                {
                    Point np = new Point(redline[i].X * 50 + 50, redline[i].Y * 50 + 50);
                    line.Add(np);
                }
                g.DrawLines(new Pen(Color.Red, 3), line.ToArray());

            }
            pictureBox1.Image = img;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            System.Environment.Exit(0);
        }

        private void pclick(object sender, MouseEventArgs e) {
            int x = (int)Math.Round((e.X - 50) / 50d);
            int y = (int)Math.Round((e.Y - 50) / 50d);
            if (map[x,y] == 0)
            {
                if (lclick != -1)
                {
                    map[x, y] = lclick;
                    if (lclick == 2)
                    {
                        start = new Point(x,y);
                    }else if(lclick == 3)
                    {
                        end = new Point(x, y);
                    }
                    lclick = -1;
                }
            }
            else
            {
                lclick = map[x, y];
                if (lclick == 2)
                {
                    start = new Point(-1, -1);
                }
                else if (lclick == 3)
                {
                    end = new Point(-1,-1);
                }
                map[x, y] = 0;
            }
            path();
            draw();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            map = new int[11, 11];
            Random r = new Random();
            for(int i = 1; i <= 32; i++)
            {
                int rx = r.Next(0,11);
                int ry = r.Next(0,11);
                if (map[rx,ry] == 0)
                {
                    map[rx, ry] = 1;
                }
                else
                {
                    i--;
                }
            }
            while (true)
            {
                int rx = r.Next(0, 11);
                int ry = r.Next(0, 11);
                if (map[rx, ry] == 0)
                {
                    map[rx, ry] = 2;
                    start = new Point(rx,ry);
                    break;
                }
            }

            while (true)
            {
                int rx = r.Next(0, 11);
                int ry = r.Next(0, 11);
                if (map[rx, ry] == 0)
                {
                    map[rx, ry] = 3;
                    end = new Point(rx,ry);
                    break;
                }
            }
            path();
            draw();
        }

        public void path()
        {
            if (start == null || end == null || start.X == -1 || end.X == -1)
            {
                redline = null;
            }
            List<Point> dp = new List<Point>();
            dp.Add(new Point(0,1));
            dp.Add(new Point(0,-1));
            dp.Add(new Point(1,0));
            dp.Add(new Point(-1, 0));
            List<List<Point>> path = new List<List<Point>>();
            path.Add(new List<Point>() { 
                start
            });
            int[,] map2 = (int[,])map.Clone();
            while (true)
            {
                List<List<Point>> path2 = new List<List<Point>>();
                foreach (List<Point> pa in path)
                {
                    Point last = pa[pa.Count() - 1];
                    foreach(Point d in dp)
                    {
                        int nx = last.X + d.X;
                        int ny = last.Y + d.Y;
                        if (nx >= 0 && nx < 11 && ny >=0 && ny < 11 && map2[nx,ny] != 1 && !inpath(pa,nx,ny))
                        {
                            List<Point> np = new List<Point>(pa);
                            np.Add(new Point(nx,ny));
                            if (nx == end.X && ny == end.Y)
                            {
                                redline = np;
                                return;
                            }
                            map2[nx, ny] = 1;
                            path2.Add(np);
                        }
                    }
                }

                if (path2.Count() == 0)
                {
                    redline = null;
                    break;
                }
                else
                {
                    path = path2;
                }
            }
        }

        public bool inpath(List<Point> path,int x,int y)
        {
            foreach(Point p in path)
            {
                if (p.X == x && p.Y == y)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
