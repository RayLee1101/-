using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 廖廷安_Q4
{
    public partial class Form1 : Form
    {
        List<Block> blocks;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_random_Click(object sender, EventArgs e)
        {
            blocks = new List<Block>();
            Random random = new Random();
            int count = random.Next(3, 4);
            for (int i = 0; i < count; i++)
            {
                List<float> dash = new List<float>();
                int c = random.Next(2, 10);
                for (int j = 0; j < c; j++)
                {
                    dash.Add(random.Next(1, j + 1));
                }
                int width = random.Next(40, 200);
                int height = random.Next(40, 200);
                int x = random.Next(20, 80);
                int y = random.Next(220, 280) - height;
                blocks.Add(new Block()
                {
                    p1 = new Point(x, y),
                    width = width,
                    height = height,
                    dash = dash.ToArray()
                });
            }
            Graphics graphics = pictureBox1.CreateGraphics();
            graphics.Clear(Color.White);
            Pen pen = new Pen(Color.Black);
            blocks.ForEach(x =>
            {
                Console.WriteLine($"x: {x.p1.X}, y: {pictureBox1.Height - x.p1.Y - Height}");
                pen.DashPattern = x.dash;
                graphics.DrawRectangle(pen, new Rectangle(x.p1.X, x.p1.Y, x.width, x.height));
            });
        }

        private void btn_convex_Click(object sender, EventArgs e)
        {
            if (blocks.Count == 0)
            {
                return;
            }
            Graphics graphics = pictureBox2.CreateGraphics();
            graphics.Clear(Color.White);
            Pen pen = new Pen(Color.Black);
            blocks.ForEach(x =>
            {
                pen.DashPattern = x.dash;
                graphics.DrawRectangle(pen, new Rectangle(x.p1, new Size(x.width, x.height)));
            });
            pen = new Pen(Color.Red);
            List<Point> points = new List<Point>();
            blocks.ForEach(b =>
            {
                var mX = b.p1.X + b.width;
                var mY = b.p1.Y + b.height;
                var up = Enumerable.Range(b.p1.X, b.width).ToList().Select(g => new Point(g, b.p1.Y)).ToList();
                var right = Enumerable.Range(b.p1.Y, b.height).ToList().Select(g => new Point(mX, g)).ToList();
                var bottom = Enumerable.Range(b.p1.X, b.width).ToList().Select(g => new Point(g, mY)).ToList();
                var left = Enumerable.Range(b.p1.Y, b.height).ToList().Select(g => new Point(b.p1.X, g)).ToList();
                points.AddRange(up);
                points.AddRange(right);
                points.AddRange(bottom);
                points.AddRange(left);
            });
            var maxXs = points.GroupBy(x => x.Y).ToList().Select(x => new Point(x.ToList().Max(y => y.X), x.Key)).ToList();
            var maxYs = points.GroupBy(x => x.X).ToList().Select(x => new Point(x.Key, x.ToList().Max(y => y.Y))).ToList();
            var minXs = points.GroupBy(x => x.Y).ToList().Select(x => new Point(x.ToList().Min(y => y.X), x.Key)).ToList();
            var minYs = points.GroupBy(x => x.X).ToList().Select(x => new Point(x.Key, x.ToList().Min(y => y.Y))).ToList();
            List<Point> xs = new List<Point>();
            xs.AddRange(maxXs);
            xs.AddRange(minXs);
            xs.GroupBy(x => new { x.X, x.Y }).ToList().Select(x => new
            {
                Y = x.Key.Y,
                X = x.ToList().First().X,
                len = x.ToList().Count
            }).ToList().ForEach(x =>
            {
                graphics.DrawLine(pen, x.X, x.Y, x.X + x.len, x.Y);
            });
            List<Point> ys = new List<Point>();
            ys.AddRange(maxYs);
            ys.AddRange(minYs);
            ys.GroupBy(x => new { x.X, x.Y }).ToList().Select(x => new
            {
                Y = x.Key.Y,
                X = x.ToList().First().X,
                len = x.ToList().Count
            }).ToList().ForEach(x =>
            {
                graphics.DrawLine(pen, x.X, x.Y, x.X + x.len, x.Y);
            });
        }
    }

    class Block
    {
        public Point p1;
        public int width, height;
        public float[] dash;
    }
}
