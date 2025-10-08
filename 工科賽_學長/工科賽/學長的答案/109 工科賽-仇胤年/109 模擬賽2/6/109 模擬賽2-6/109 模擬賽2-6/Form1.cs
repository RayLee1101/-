using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _109_模擬賽2_6
{
    public partial class Form1 : Form
    {
        Bitmap img;
        public Form1()
        {
            InitializeComponent();
            this.pictureBox1.MouseDown += this.pictureBox1_Click;
            img = new Bitmap(600,600);
            g = Graphics.FromImage(img);
            pictureBox1.Image = img;
            images[0] = new Bitmap(100,100);//clear
            pictureBox6.Image = images[0];
            Graphics ga = Graphics.FromImage(images[0]);
            ga.FillRectangle(new SolidBrush(Color.White),0,0,100,100);

            images[1] = pictureBox2.Image;//ac
            images[2] = pictureBox4.Image;//led
            images[3] = pictureBox8.Image;//led red
            images[4] = new Bitmap(100, 100);//_
            images[5] = new Bitmap(100, 100);//|
            images[6] = new Bitmap(100, 100);//+
            Pen p = new Pen(Color.Black,5);

            ga = Graphics.FromImage(images[4]);
            pictureBox3.Image = images[4];
            ga.FillRectangle(new SolidBrush(Color.White), 0, 0, 100, 100);
            ga.DrawLine(p,0,50,100,50);

            ga = Graphics.FromImage(images[5]);
            pictureBox5.Image = images[5];
            ga.FillRectangle(new SolidBrush(Color.White), 0, 0, 100, 100);
            ga.DrawLine(p, 50, 0, 50, 100);

            ga = Graphics.FromImage(images[6]);
            pictureBox7.Image = images[6];
            ga.FillRectangle(new SolidBrush(Color.White), 0, 0, 100, 100);
            ga.DrawLine(p, 50, 0, 50, 100);
            ga.DrawLine(p, 0, 50, 100, 50);
            this.map[1, 1] = 1;
            this.map[1, 2] = 2;
            this.map[1, 3] = 3;
            this.draw();
        }
        Graphics g;
        int[,] map = new int[6, 6];
        Image[] images = new Image[7];
        int click = -1;
        private void pictureBox1_Click(object sender, MouseEventArgs e)
        {
            if (click != -1)
            {
                int x = e.X / 100;
                int y = e.Y / 100;
                this.map[x, y] = click;
                this.path();
                this.draw();
                click = -1;
            }
        }

        public void draw()
        {
            g.FillRectangle(new SolidBrush(Color.White), 0, 0, 600, 600);
            Pen p = new Pen(Color.Black,1);

            for (int i=0;i<=6;i++)
            {
                g.DrawLine(p,0,i*100,600,i*100);
                g.DrawLine(p,i*100,0,i*100, 600);
            }

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 0; y <= 5; y++)
                {
                    g.DrawImage(images[this.map[x, y]], x * 100 + 1, y * 100 + 1, 99, 99);
                }
            }

            Pen redp = new Pen(Color.Red,5);
            foreach (List<Point> ps in redline)
            {
                int lx = ps[0].X * 100;
                int ly = ps[0].Y * 100+50;
                for (int i = 0; i < ps.Count(); i++)
                {
                    int nx = ps[i].X * 100 + 50;
                    int ny = ps[i].Y * 100 + 50;
                    g.DrawLine(redp,lx,ly,nx,ny);
                    lx = nx;
                    ly = ny;
                }
            }
            pictureBox1.Image = img;
        }

        public void path()
        {
            redline.Clear();
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 0; y <= 5; y++)
                {
                    if (map[x,y] == 1)
                    {
                        this.run(x,y);
                    }
                }
            }
        }
        List<List<Point>> redline = new List<List<Point>>();
        public void run(int x,int y)
        {
            List<List<Point>> path = new List<List<Point>>();
            int[,] map = (int[,])this.map.Clone();
            for (int i = -1; i <= 1; i += 2) {
                int nx = x + i;
                int ny = y;
                if (nx >= 0 && ny >= 0 && nx <= 5 && ny <= 5) {
                    path.Add(new List<Point> { new Point(nx, ny) });
                }

                nx = x;
                ny = y + i;
                if (nx >= 0 && ny >= 0 && nx <= 5 && ny <= 5)
                {
                    path.Add(new List<Point> { new Point(nx, ny) });
                }
            }
            map[x, y] = 0;
            while (true)
            {
                List<List<Point>> path2 = new List<List<Point>>();
                foreach(List<Point> p in path)
                {
                    Point lp = p[p.Count() - 1];
                    int type = map[lp.X, lp.Y];
                    List<Point> d = new List<Point>();
                    if (type == 2 || type == 3)
                    {
                        map[lp.X, lp.Y] = 3;
                    }else if(type == 4)
                    {
                        d.Add(new Point(1,0));
                        d.Add(new Point(-1,0));
                        map[lp.X, lp.Y] = 0;
                        redline.Add(p);
                    }else if(type == 5)
                    {
                        d.Add(new Point(0, 1));
                        d.Add(new Point(0, -1));
                        map[lp.X, lp.Y] = 0;
                    }else if(type == 6)
                    {
                        d.Add(new Point(0, 1));
                        d.Add(new Point(0, -1));
                        d.Add(new Point(1, 0));
                        d.Add(new Point(-1, 0));
                        map[lp.X, lp.Y] = 0;
                    }
                    foreach(Point dp in d)
                    {
                        int nx = lp.X+ dp.X;
                        int ny = lp.Y+ dp.Y;
                        if (nx >= 0 && ny >= 0 && nx <= 5 && ny <= 5 && map[nx,ny] != 0)
                        {
                            List<Point> np = new List<Point>(p);
                            np.Add(new Point(nx,ny));
                            path2.Add(np);
                        }
                    }
                }
                if (path2.Count() == 0)
                {
                    break;
                }
                else
                {
                    List<List<Point>> tmp = path;
                    path = path2;
                    tmp.Clear();
                    path2 = tmp;
                }

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //reset
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 0; y <= 5; y++)
                {
                    map[x, y] = 0;
                }
            }
            this.draw();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            //ac
            click = 1;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            //-
            click = 4;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            //led
            click = 2;
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            //|
            click = 5;
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            //clear
            click = 0;
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            //+
            click = 6;
        }

        
    }
}
