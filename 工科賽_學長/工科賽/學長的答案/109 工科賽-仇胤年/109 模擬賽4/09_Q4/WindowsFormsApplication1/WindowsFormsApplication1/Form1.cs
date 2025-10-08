using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string a = textBox1.Text;
            string[] b = a.Split('\n');
            string[,] map;
            List<string> d = new List<string>(textBox1.Lines);
            int y = d.Count;
            int x = d[0].Length;
            map = new string[x, y];
            int i=0;
            List<Point> ms = new List<Point>();
            List<string> mn = new List<string>();
            Point start = new Point(0,0);

            foreach (string c in b)
            {
                int j = 0;
                string fc = c.Replace("\r", "");
                foreach (char k in fc)
                {
                    if (k == 'X' || k == 'Y' || k == 'Z')
                    {
                        ms.Add(new Point(j,i));
                        mn.Add(k+"");
                    }
                    else if (k == 'C')
                    {
                        start = new Point(j,i);
                    }
                    map[j,i] = k+"";
                    j++;
                }
                i++;
            }

            int[,] de = new int[ms.Count + 1, ms.Count + 1];
            for (i = 0; i <= ms.Count - 1; i++)
            {
                int l = find(map,start,mn[i],x,y);
                de[0, i + 1] = l;
                de[i + 1, 0] = l;
            }
            for (i = 0; i <= ms.Count - 1; i++)
            {
                for (int j = 0; j <= ms.Count - 1; j++)
                {
                    if (i == j)
                    {
                        de[i, j] = int.MaxValue;
                    }
                    else
                    {
                        int l = find(map, ms[i], mn[j], x, y);
                        if (l == -1)
                        {
                            textBox2.Text = "無解";
                            return;
                        }
                        de[i + 1, j + 1] = l;
                    }
                }
            }
            int n = ms.Count;
            ca.Clear();
            p(new List<int>(),n);
            string min_v = "";
            int min_l = 1000000000;
            foreach (List<int> f in ca)
            {
                int sum = 0;
                string v = "";
                for(i = 0; i < f.Count; i++)
                {
                    int last;
                    int na = f[i];
                    if (i == 0)
                    {
                        last = 0;
                    }
                    else
                    {
                        last = f[i - 1];
                    }
                    v += de[last, na] + mn[na - 1];
                    sum += de[last, na];
                }
                if (sum < min_l)
                {
                    min_v = v;
                    min_l = sum;
                }
            }
            textBox2.Text = min_v;
        }
        static List<List<int>> ca = new List<List<int>>();

        public void p(List<int> d ,int n)
        {
            if(d.Count == n)
            {
                ca.Add(d);
            }
            for(int i = 1; i <= n; i++)
            {
                if (d.IndexOf(i) == -1)
                {
                    List<int> b = new List<int>(d);
                    b.Add(i);
                    p(b, n);
                }
            }
        }

        public int find(string[,] map, Point start, string d,int w,int h)
        {
            List<List<Point>> path = new List<List<Point>>();
            path.Add(new List<Point> { 
                start
            });
            string[,] map2 = (string[,])map.Clone();
            map2[start.X, start.Y] = "1";
            while(true){
                List<List<Point>> path2 = new List<List<Point>>();
                foreach (List<Point> p in path)
                {
                    Point last = p.Last();
                    for (int i = -1; i <= 1; i += 2)
                    {
                        int nx = last.X + i;
                        int ny = last.Y ;
                        if(nx >=0 && ny >=0 && nx < w && ny < h && !inarr(p,nx,ny)){
                            if (map2[nx, ny] == "0")
                            {
                                List<Point> npath = new List<Point>(p);
                                npath.Add(new Point(nx, ny));
                                map2[nx, ny] = "1";
                                path2.Add(npath);
                            }
                            else if (map2[nx, ny] == d)
                            {
                                return p.Count - 1;
                            }
                        }

                        nx = last.X;
                        ny = last.Y+i;
                        if (nx >= 0 && ny >= 0 && nx < w && ny < h && !inarr(p, nx, ny))
                        {
                            if (map2[nx, ny] == "0")
                            {
                                List<Point> npath = new List<Point>(p);
                                npath.Add(new Point(nx, ny));
                                map2[nx, ny] = "1";
                                path2.Add(npath);
                            }
                            else if (map2[nx, ny] == d)
                            {
                                return p.Count - 1;
                            }
                        }
                        
                    }
                }
                if(path2.Count == 0){
                    break;
                }
                path = path2;
                path2 = new List<List<Point>>();
            }
            return -1;
        }

        public bool inarr(List<Point> p, int nx, int ny)
        {
            foreach (Point a in p)
            {
                if (a.X == nx && a.Y == ny)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
