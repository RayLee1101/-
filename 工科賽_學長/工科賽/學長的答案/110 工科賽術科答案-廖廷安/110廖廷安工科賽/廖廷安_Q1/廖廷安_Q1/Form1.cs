using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 廖廷安_Q1
{
    public partial class Form1 : Form
    {
        int dx = 0, dy = 0;
        Bitmap bitmap;
        List<Point> nodes;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dx = (pictureBox1.Size.Width - 2) / 9;
            dy = (pictureBox1.Size.Height - 2) / 9;
            DrawMap();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            nodes = new List<Point>();
            var ys = Enumerable.Range(1, 8).ToList();
            var xs = Enumerable.Range(1, 8).ToList();
            Random random = new Random(Guid.NewGuid().GetHashCode());
            for (int i = 0; i < 7; i++)
            {
                int indexX = random.Next(0, xs.Count);
                int indexY = random.Next(0, ys.Count);
                nodes.Add(new Point(xs[indexX], ys[indexY]));
                ys.RemoveAt(indexY);
                xs.RemoveAt(indexX);
            }
            DrawMap();
            DrawNodes();
        }

        private void DrawMap()
        {
            bitmap = new Bitmap(pictureBox1.Size.Height, pictureBox1.Size.Height);
            Graphics graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);
            for (int i = 0; i < 10; i++)
            {
                graphics.DrawLine(Pens.Black, new Point(dx * i, 0), new Point(dx * i, pictureBox1.Size.Height));
                graphics.DrawLine(Pens.Black, new Point(0, dy * i), new Point(pictureBox1.Size.Width, dy * i));
            }
            pictureBox1.Image = bitmap;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int x1 = nodes.Min(x => x.X);
            int x2 = nodes.Max(x => x.X);
            int y = Convert.ToInt32(Math.Floor(nodes.Average(x => x.Y)));
            DrawMap();
            Graphics graphics = Graphics.FromImage(bitmap);
            Pen pen = new Pen(Color.Red, 4);
            graphics.DrawLine(pen, new Point(x1 * dx, pictureBox1.Size.Height -  y * dy), new Point(x2 * dx, pictureBox1.Size.Height - y * dy));
            int len = x2 - x1;
            nodes.ForEach(x =>
            {
                graphics.DrawLine(pen, new Point(x.X * dx, pictureBox1.Size.Height - x.Y * dy), new Point(x.X * dx, pictureBox1.Size.Height - y * dx));
                len += Convert.ToInt32(Math.Abs(x.Y - y));
            });
            textBox2.Text = len.ToString();
            DrawNodes();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DrawNodes()
        {
            Graphics graphics = Graphics.FromImage(bitmap);
            nodes.ForEach(x =>
            {
                int y = pictureBox1.Size.Height - x.Y * dy;
                int xx = x.X * dx;
                graphics.FillEllipse(Brushes.Black, new RectangleF(new Point(xx - 4, y - 8), new Size(8, 8)));
            });
            pictureBox1.Image = bitmap;
        }
    }
}
