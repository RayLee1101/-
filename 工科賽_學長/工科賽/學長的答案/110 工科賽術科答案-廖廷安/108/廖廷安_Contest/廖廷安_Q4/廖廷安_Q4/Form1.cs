using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Threading;

namespace 廖廷安_Q4
{
    public partial class Form1 : Form
    {
        List<Point> all;
        int[,] map;
        int[] dx = { 0, 0, 1, -1 };
        int[] dy = { 1, -1, 0, 0 };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Bitmap bitmap1 = new Bitmap(24, 24);
            Graphics graphics1 = Graphics.FromImage(bitmap1);
            graphics1.FillEllipse(Brushes.Black, 4, 4, 16, 16);
            pictureBox1.Image = bitmap1;

            Bitmap bitmap2 = new Bitmap(24, 24);
            Graphics graphics2 = Graphics.FromImage(bitmap2);
            graphics2.DrawEllipse(new Pen(Color.Blue, 2), 4, 4, 16, 16);
            pictureBox2.Image = bitmap2;

            Bitmap bitmap3 = new Bitmap(24, 24);
            Graphics graphics3 = Graphics.FromImage(bitmap3);
            graphics3.DrawRectangle(new Pen(Color.Red), 4, 4, 16, 16);
            pictureBox3.Image = bitmap3;

            Bitmap bitmap = new Bitmap(400, 400);
            Graphics graphics = Graphics.FromImage(bitmap);
            int dis = Convert.ToInt32((400 - 16) / 10);
            for (int i = 0; i < 11; i++)
            {
                graphics.DrawLine(new Pen(Color.Black), 8, dis * i + 8, 400 - 12, dis * i + 8);
            }
            for (int i = 0; i < 11; i++)
            {
                graphics.DrawLine(new Pen(Color.Black), dis * i + 8, 8, dis * i + 8, 400 - 12);
            }
            pictureBox5.Image = bitmap;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics graphics = pictureBox5.CreateGraphics();
            graphics.Clear(Color.White);
            int dis = Convert.ToInt32((400 - 16) / 10);
            for (int i = 0; i < 11; i++)
            {
                graphics.DrawLine(new Pen(Color.Black), 8, dis * i + 8, 400 - 12, dis * i + 8);
            }
            for (int i = 0; i < 11; i++)
            {
                graphics.DrawLine(new Pen(Color.Black), dis * i + 8, 8, dis * i + 8, 400 - 12);
            }
            Random random = new Random();
            all = new List<Point>();
            while (all.Count < 34)
            {
                int x = random.Next(0, 11);
                int y = random.Next(0, 11);
                Point point = new Point(x, y);
                if (!all.Any(z => z.X == x && z.Y == y))
                {
                    all.Add(point);
                }
            }

            map = new int[11, 11];
            int index = 0;
            all.ForEach(x =>
            {
                if (index == 0)
                {
                    map[x.X, x.Y] = 1;
                }
                else if (index == 1)
                {
                    map[x.X, x.Y] = 2;
                }
                else
                {
                    map[x.X, x.Y] = 3;
                }
                index += 1;
            });

            index = 0;
            all.ForEach(x =>
            {
                if (index == 0)
                {
                    graphics.DrawEllipse(new Pen(Color.Blue, 2), x.X * dis, x.Y * dis, 16, 16);
                }
                else if (index == 1)
                {
                    graphics.DrawRectangle(new Pen(Color.Red), x.X * dis, x.Y * dis, 16, 16);
                }
                else
                {
                    graphics.FillEllipse(Brushes.Black, x.X * dis, x.Y * dis, 16, 16);
                }
                index += 1;
            });

            var goal = GetRoad(all[0], all[1], map);
            string result = "";
            if (goal.Count == 0)
            {
                result = "規劃路徑失敗";
            }
            else
            {
                result = "規劃路徑成功";
                Point curr = goal[0];
                Pen pen = new Pen(Color.Blue, 4);
                goal.ForEach(x =>
                {
                    graphics.DrawLine(pen, curr.X * dis + 8, curr.Y * dis + 8, x.X * dis + 8, x.Y * dis + 8);
                    curr = x;
                });
            }
            graphics = pictureBox4.CreateGraphics();
            graphics.Clear(Color.White);
            graphics.DrawRectangle(new Pen(Color.Black), 0, 0, pictureBox4.Size.Width - 1, pictureBox4.Size.Height - 1);
            graphics.DrawString(result, new Font("微軟正黑體", 9, FontStyle.Regular), Brushes.Black, pictureBox4.Size.Width / 2-30 , pictureBox4.Size.Height / 2 -9);
        }

        private List<Point> GetRoad(Point from, Point to, int[,] map)
        {
            Queue<List<Point>> queue = new Queue<List<Point>>();
            List<List<Point>> roads = new List<List<Point>>();
            queue.Enqueue(new List<Point>() { from });
            while (queue.Count > 0)
            {
                var list = queue.Dequeue();
                var last = list.Last();
                map[last.X, last.Y] = 4;
                if (last.X == to.X && last.Y == to.Y)
                {
                    roads.Add(list);
                    continue;
                }
                for (int i = 0; i < 4; i++)
                {
                    int x = dx[i];
                    int y = dy[i];
                    Point point = new Point(last.X + x, last.Y + y);
                    if (!Pass(point) || (map[point.X, point.Y] != 0 && map[point.X, point.Y] != 2))
                    {
                        continue;
                    }
                    var newList = list.ToList();
                    newList.Add(point);
                    queue.Enqueue(newList);
                }
            }

            var road = roads.FirstOrDefault(x => x.Count == roads.Min(y => y.Count))?.ToList() ?? new List<Point>();
            return road;
        }

        private bool Pass(Point point)
        {
            return point.X >= 0 && point.X < 11 && point.Y >= 0 && point.Y < 11;
        }
    }
}
