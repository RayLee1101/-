using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 貓抓老鼠
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[][] map;
        Point[] move = new Point[]
        {
            new Point(1, 0),
            new Point(-1, 0),
            new Point(0, 1),
            new Point(0, -1),
        };
        class Animal
        {
            public string kinds;
            public Point position;
            public Animal(string kinds, Point position)
            {
                this.kinds = kinds;
                this.position = position;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            map = txtData.Text.Split(new string[] { "\r\n" }, StringSplitOptions.None).Select(x => x.ToCharArray().Select(y => y.ToString()).ToArray()).ToArray();
            List<Animal> mouse = new List<Animal>();
            string text = "";
            for (int i = 0; i < map.Length; i++)
            {
                for (int j = 0; j < map[i].Length; j++)
                {
                    if (map[i][j] == "C" || map[i][j] == "X" || map[i][j] == "Y" || map[i][j] == "Z")
                    {
                        mouse.Add(new Animal(map[i][j], new Point(i, j)));
                        if (map[i][j] != "C")
                            text += map[i][j];
                    }
                }
            }
            Dictionary<Road, int> dictionary = new Dictionary<Road, int>();
            for (int i = 0; i < mouse.Count; i++)
            {
                for (int j = 0; j < mouse.Count; j++)
                {
                    if (i != j)
                    {
                        dictionary.Add(new Road(mouse[i], mouse[j]), Walk(mouse[i].position, mouse[j].position));
                    }
                }
            }
            if(dictionary.Values.Contains(0))
            {
                txtAns.Text = "無解";
                return;
            }
            CombineString("C", text);
            string ans = "";
            int count = 2147483647;
            for (int i = 0; i < lines.Count; i++)
            {
                int sum = 0;
                string sum_text = "C";
                for(int j = 1; j < lines[i].Length; j ++)
                {
                    int num = dictionary.Where(x => x.Key.start.kinds == lines[i][j - 1].ToString() && x.Key.end.kinds == lines[i][j].ToString()).First().Value;
                    sum += num;
                    sum_text += num.ToString() + lines[i][j].ToString();
                }
                if(sum < count)
                {
                    count = sum;
                    ans = sum_text;
                }
            }
            txtAns.Text = ans.Substring(1);
        }
        List<string> lines = new List<string>();
        void CombineString(string target, string start)
        {
            if (start == "")
                lines.Add(target);
            else
            {
                for (int i = 0; i < start.Length; i++)
                {
                    CombineString(target + start[i].ToString(), start.Substring(0, i) + start.Substring(i + 1));
                }
            }
        }
        class Road
        {
            public Animal start;
            public Animal end;
            public Road(Animal start, Animal end)
            {
                this.start = start;
                this.end = end;
            }
        }
        int Walk(Point start, Point end)
        {
            Queue<List<Point>> queue = new Queue<List<Point>>();
            queue.Enqueue(new List<Point>() { start });
            while(queue.Count != 0)
            {
                int n = queue.Count;
                for (int i = 0; i < n; i++)
                {
                    List<Point> list = queue.Dequeue();
                    Point now = list.Last();
                    if (now.X == end.X && now.Y == end.Y)
                    {
                        return list.Count - 2;
                    }
                    foreach (var item in move)
                    {
                        Point new_now = new Point(now.X + item.X, now.Y + item.Y);
                        if (new_now.X >= 0 && new_now.X < map.Length && new_now.Y >= 0 && new_now.Y < map[0].Length && map[new_now.X][new_now.Y] != "1" && !list.Contains(new_now))
                        {
                            List<Point> new_list = new List<Point>(list);
                            new_list.Add(new_now);
                            queue.Enqueue(new_list);
                        }
                    }
                }
            }
            return 0;
        }
    }
}
