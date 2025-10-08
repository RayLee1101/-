using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _109_模擬賽2_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int x = textBox1.Lines[0].Length;
            int y = textBox1.Lines.Length;
            int[,] map = new int[x,y];
            for (int yy = 0; yy < y; yy++)
            {
                string a = textBox1.Lines[yy];
                for (int xx = 0; xx < x; xx++)
                {
                    map[xx, yy] = Convert.ToInt32(a[xx]+"");
                }
            }
            List<int> ans = new List<int>();
            List<Point> d = new List<Point>();
            d.Add(new Point(0,1));
            d.Add(new Point(0,-1));
            d.Add(new Point(1, 1));
            d.Add(new Point(1, -1));
            d.Add(new Point(-1, 1));
            d.Add(new Point(-1, -1));
            d.Add(new Point(1, 0));
            d.Add(new Point(-1, 0));
            while (true)
            {
                Point p = next(x,y,map);
                if (p.X == -1)
                {
                    break;
                }
                List<Point> path = new List<Point>();
                int sum = map[p.X, p.Y];
                path.Add(p);
                map[p.X, p.Y] = 0;
                while (true)
                {
                    int l = path.Count();
                    List<Point> path2 = new List<Point>();

                    for (int i = 0; i <= l - 1; i++)
                    {
                        foreach (Point dd in d)
                        {
                            int nx = dd.X + path[i].X;
                            int ny = dd.Y + path[i].Y;
                            if (nx >=0 && ny >=0 && nx < x && ny < y && map[nx,ny] !=0)
                            {
                                path2.Add(new Point(nx,ny));
                                sum += map[nx, ny];
                                map[nx, ny] = 0;
                            }
                        }
                    }
                    if (path2.Count == 0)
                    {
                        ans.Add(sum);
                        break;
                    }
                    else
                    {
                        path = path2;
                    }
                }
            }
            string o = ans.Count()+ "\r\n";
            foreach(int aa in ans)
            {
                o += aa + "\r\n";
            }
            textBox2.Text = o;
            
            
        }
        public static Point next(int x, int y, int[,] map)
        {
            for (int yy = 0; yy < y; yy++)
            {
                for (int xx = 0; xx < x; xx++)
                {
                    if (map[xx,yy] !=0)
                    {
                        return new Point(xx, yy);
                    }
                }
            }
            return new Point(-1,-1);
        }
    }
}
