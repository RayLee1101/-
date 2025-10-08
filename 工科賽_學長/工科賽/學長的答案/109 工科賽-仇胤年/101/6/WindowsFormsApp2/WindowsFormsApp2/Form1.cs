using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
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
            ds.Add(new Point(-1, 0));
            ds.Add(new Point(-1, 1));
            ds.Add(new Point(0, 1));
            ds.Add(new Point(1, 1));
            ds.Add(new Point(1, 0));
            ds.Add(new Point(1, -1));
            ds.Add(new Point(0, -1));
            ds.Add(new Point(-1, -1));
        }

        static List<Point> path = new List<Point>();
        static List<Point> ds = new List<Point>();

        private void button1_Click(object sender, EventArgs e)
        {
            string data = System.IO.File.ReadAllText(textBox1.Text);
            
            int[,] map = new int[8,8];
            string[] a = data.Split('\n');
            for(int i = 0; i <= a.Length - 1; i++)
            {
                string[] b = a[i].Split(' ');
                for(int j = 0; j <= b.Length - 1; j++)
                {
                    map[i, j] = Convert.ToInt32(b[j]);
                }
            }
            path.Clear();
            path.Add(new Point(0,0));
            find(map,0,0);
            string o = "";
            foreach(Point p in path)
            {
                o += $"({p.X},{p.Y})";
            }
            textBox2.Text = o;
        }

        public bool find(int[,] map,int x,int y)
        {
            foreach(Point d in ds)
            {
                int nx = d.X + x;
                int ny = d.Y + y;
                if(nx >= 0 && nx <=7 && ny >= 0 && ny <= 7 && map[nx,ny] == 0 && !in_arr(path,nx,ny))
                {
                    path.Add(new Point(nx,ny));
                    if (nx == 7 && ny == 7)
                    {
                        return true;
                    }
                    if (find(map, nx, ny))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public bool in_arr(List<Point> p,int x,int y)
        {
            foreach(Point a in p)
            {
                if (a.X == x && a.Y == y)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
