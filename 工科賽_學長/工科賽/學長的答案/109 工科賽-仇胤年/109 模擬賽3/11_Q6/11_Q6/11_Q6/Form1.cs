using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _11_Q6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            g = Graphics.FromImage(img);
            g.FillRectangle(Brushes.White,0,0,640,480)  ;
            pictureBox1.Image = img;
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        Graphics g;
        Bitmap img = new Bitmap(640,480);
        private void button1_Click(object sender, EventArgs e)
        {
            g.FillRectangle(Brushes.White, 0, 0, 640, 480);
            int a = Convert.ToInt32(textBox1.Text);
            Random r = new Random();
            for (int i = 1; i <= a;i++ )
            {
                int rx = r.Next(0, 340);
                int ry = r.Next(0, 180);
                int rw = r.Next(100, 300);
                int rh = r.Next(100, 300);
                g.DrawRectangle(new Pen(Color.Black,1),rx,ry,rw,rh);
            }

            path(new Point(0,0),Color.Gray,Color.White);
            for(int x=0;x<640;x++){
                for (int y = 0; y < 480; y++)
                {
                    if(cq(img.GetPixel(x,y),Color.White)){
                        path(new Point(x, y), Color.FromArgb(r.Next(80, 200), r.Next(80, 200), r.Next(80, 200)), Color.White);
                    }
                }
            }
            path(new Point(0, 0), Color.White, Color.Gray);
            pictureBox1.Image = img;
        }

        public void path(Point start,Color c,Color c2)
        {
            List<List<Point>> path = new List<List<Point>>();
            List<List<Point>> path2 = new List<List<Point>>();
            path.Add(new List<Point>() { 
                start
            });
            img.SetPixel(start.X,start.Y,c);
            while (true)
            {
                foreach (List<Point> p in path)
                {
                    Point last = p[p.Count() - 1];
                    for (int i = -1; i <= 1;i+=2 )
                    {
                        int nx = last.X + i;
                        int ny = last.Y;
                        if (nx >= 0 && nx < 640 && ny >= 0 && ny < 480 && cq(img.GetPixel(nx, ny), c2) && !inarray(p, nx, ny))
                        {
                            img.SetPixel(nx,ny,c);
                            List<Point> np = new List<Point>(p);
                            np.Add(new Point(nx,ny));
                            path2.Add(np);
                        }

                        nx = last.X;
                        ny = last.Y+i;
                        if (nx >= 0 && nx < 640 && ny >= 0 && ny < 480 && cq(img.GetPixel(nx, ny), c2) && !inarray(p, nx, ny))
                        {
                            img.SetPixel(nx, ny, c);
                            List<Point> np = new List<Point>(p);
                            np.Add(new Point(nx, ny));
                            path2.Add(np);
                        }
                    }
                }
                if(path2.Count() == 0){
                    return;
                }

                List<List<Point>> tmp = path;
                path = path2;
                tmp.Clear();
                path2 = tmp;
            }
        }

        public bool inarray(List<Point> path, int x, int y)
        {
            foreach (Point p in path)
            {
                if(p.X == x && p.Y == y){
                    return true;
                }
            }
            return false;
        }

        public bool cq(Color c, Color b)
        {
            return c.R == b.R && c.G == b.G && c.B == b.B;
        }

    }
}
