using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace H_Trunk_Tree_Connection_System
{
    public partial class Form1 : Form
    {
        private List<Point> circlePointList;

        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            new Thread(() =>
            {
                Thread.Sleep(200);
                var graphic = pictureBox1.CreateGraphics();
                var size = pictureBox1.Width / 10;
                var pen = new Pen(Color.Black, 2);

                for (int j = 1; j < 10; j++)
                {
                    graphic.DrawLine(pen, new Point(j * size, 0), new Point(j * size, pictureBox1.Height));
                }

                for (int j = 1; j < 10; j++)
                {
                    graphic.DrawLine(pen, new Point(0, j * size), new Point(pictureBox1.Height, j * size));
                }
            }).Start();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtTotalLength.Text = "";
            var graphic = pictureBox1.CreateGraphics();
            graphic.Clear(Color.White);
            var size = pictureBox1.Width / 10;
            var pen = new Pen(Color.Black, 2);

            for (int j = 1; j < 10; j++)
            {
                graphic.DrawLine(pen, new Point(j * size, 0), new Point(j * size, pictureBox1.Height));
            }

            for (int j = 1; j < 10; j++)
            {
                graphic.DrawLine(pen, new Point(0, j * size), new Point(pictureBox1.Height, j * size));
            }

            var random = new Random(Guid.NewGuid().GetHashCode());

            var savePoint = new List<Point>();
            for (int i = 0; i < 7; i++)
            {
                var point = new Point(random.Next(2, 10) * size, random.Next(2, 10) * size);
                if(savePoint.Count(x=>x.X == point.X) != 0 || savePoint.Count(x => x.Y == point.Y) != 0)
                {
                    i -= 1;
                    continue;
                }

                savePoint.Add(point);
            }

            savePoint.ForEach(x =>
            {
                var circleSize = 18;
                graphic.FillEllipse(Brushes.Black, new RectangleF(x.X - circleSize / 2, x.Y - circleSize /2, circleSize, circleSize));
            });

            circlePointList = savePoint;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(circlePointList == null)
            {
                MessageBox.Show("請先點選Random Nodes產生隨機節點");
                return;
            }
            var graphic = pictureBox1.CreateGraphics();
            var size = pictureBox1.Width / 10;
            var pen = new Pen(Color.Red, 6);

            var minX = circlePointList.Min(x => x.X);
            var maxX = circlePointList.Max(x => x.X);
            var minY = circlePointList.Min(x => x.Y);
            var maxY = circlePointList.Max(x => x.Y);

            var y = circlePointList.Select(x => x.Y / size).Sum() / circlePointList.Count() * size;

            graphic.DrawLine(pen, minX, y, maxX, y);

            int totalHeight = 0;
            circlePointList.ForEach(x =>
            {
                totalHeight += Math.Abs(x.Y - y) / 40;
                graphic.DrawLine(pen, x.X, x.Y, x.X, y);
            });

            circlePointList.ForEach(x =>
            {
                var circleSize = 18;
                graphic.FillEllipse(Brushes.Black, new RectangleF(x.X - circleSize / 2, x.Y - circleSize / 2, circleSize, circleSize));
            });

            totalHeight += (maxX - minX) / 40;

            txtTotalLength.Text = totalHeight.ToString();
        }
    }
}
