using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Q6
{
    public partial class Form1 : Form
    {
        int[] dx = { 0, 1, 1, 1, 0, -1, -1, -1 };
        int[] dy = { -1, -1, 0, 1, 1, 1, 0, -1 };

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<List<int>> maze = new List<List<int>>();
            FileStream fileStream = new FileStream(Application.StartupPath + "\\" + textBox1.Text, FileMode.Open);
            StreamReader reader = new StreamReader(fileStream, Encoding.Default);
            string line = reader.ReadLine();
            while(line != null)
            {
                maze.Add(line.Split(' ').Select(x => Convert.ToInt32(x)).ToList());
                line = reader.ReadLine();
            }
            //var list = GetRoad(new Point(0, 0), new Point(7, 7), maze.Select(x => x.ToList()).ToList());
            var list = DFS(new Point(0, 0), new Point(7, 7), maze.Select(x => x.ToList()).ToList());
            Console.WriteLine(list.Count);
            textBox2.Text = string.Join("", list.Select(x => $"({x.Y},{x.X})"));
            reader.Dispose();
            fileStream.Close();
        }

        private List<Point> DFS(Point from, Point to, List<List<int>> map)
        {
            var curr = new List<Point>();
            curr.Add(from);
            if (from == to)
            {
                return curr;
            }
            for (int i = 0; i < 8; i++)
            {
                int x = dx[i] + from.X;
                int y = dy[i] + from.Y;
                Point newPoint = new Point(x, y);
                if (!isPass(newPoint) || map[y][x] != 0)
                {
                    continue;
                }
                map[y][x] = 2;

                var result = DFS(newPoint, to, map);
                curr.AddRange(result);
                if (result.Contains(to))
                {
                    return curr;
                }
            }
            return curr;
        }

        private List<Point> GetRoad(Point start, Point end, List<List<int>> map)
        {
            Queue<List<Point>> queue = new Queue<List<Point>>();
            queue.Enqueue(new List<Point>() { start });
            List<List<Point>> roads = new List<List<Point>>();
            while(queue.Count > 0)
            {
                var list = queue.Dequeue();
                var last = list.Last();
                map[last.Y][last.X] = 2;
                if (last == end)
                {
                    roads.Add(list);
                    continue;
                }
                for (int i = 0; i < 8; i++)
                {
                    int x = dx[i] + last.X;
                    int y = dy[i] + last.Y;
                    Point newPoint = new Point(x, y);
                    if (!isPass(newPoint) || map[newPoint.Y][newPoint.X] == 1)
                    {
                        continue;
                    }
                    var newList = list.ToList();
                    newList.Add(newPoint);
                    queue.Enqueue(newList);
                }
            }
            return roads.LastOrDefault() ?? new List<Point>();
        }

        private bool isPass(Point point)
        {
            return point.X >= 0 && point.Y >= 0 && point.X < 8 && point.Y < 8;
        }
    }
}
