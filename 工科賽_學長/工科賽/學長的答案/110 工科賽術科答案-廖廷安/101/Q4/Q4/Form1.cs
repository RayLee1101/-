using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q4
{
    public partial class Form1 : Form
    {
        Bitmap bitmap;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DrawMap();
        }

        private void DrawMap()
        {
            bitmap = new Bitmap(pictureBox1.Size.Width, pictureBox1.Size.Height);
            Graphics graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);
            Point center = new Point(pictureBox1.Size.Width / 2, pictureBox1.Size.Height / 2);
            Pen pen = new Pen(Color.Black, 1);
            graphics.DrawLine(pen, new Point(10, center.Y), new Point(pictureBox1.Size.Width - 20, center.Y));
            graphics.DrawLine(pen, new Point(center.X, 10), new Point(center.X, pictureBox1.Size.Height - 20));
            int dx = (bitmap.Width - 20) / 16;
            int dy = (bitmap.Height - 20) / 12;
            for (int i = -8; i <= 8; i++)
            {
                if (i % 2 == 0)
                {
                    graphics.FillEllipse(Brushes.Black, new Rectangle(new Point(center.X - i * dx - 4, center.Y - 4), new Size(8, 8)));
                }
                else
                {
                    graphics.DrawLine(pen, new Point(center.X - i * dx, center.Y - 2), new Point(center.X - i * dx, center.Y + 2));
                }
                if (i == -8 || i == 8 || i == 0)
                {
                    float ii = i == 8 ? 7.5f : i;
                    graphics.DrawString($"({i * 5},0)", this.Font, Brushes.Black, new PointF(center.X + ii * dx, center.Y + 4));
                }
            }
            for (int i = -6; i <= 6; i++)
            {
                if (i % 2 == 0)
                {
                    graphics.FillEllipse(Brushes.Black, new Rectangle(new Point(center.X - 4, center.Y - i * dy - 4), new Size(8, 8)));
                }
                else
                {
                    graphics.DrawLine(pen, new Point(center.X - 2, center.Y - i * dy), new Point(center.X + 2, center.Y - i * dy));
                }
                if (i == -6)
                {
                    float ii = i;
                    graphics.DrawString($"(0, {i * -5})", this.Font, Brushes.Black, new PointF(center.X + ii + 4, center.Y + ii * dy));
                }
            }

            pictureBox1.Image = bitmap;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DrawMap();
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DrawMap();
            int width = bitmap.Width / 2;
            int height = bitmap.Height / 2;
            var split = textBox1.Text.Split(',').Select(x => Convert.ToInt32(x)).ToList();
            Point l1p1 = new Point(split[0], split[1]);
            split = textBox2.Text.Split(',').Select(x => Convert.ToInt32(x)).ToList();
            Point l1p2 = new Point(split[0], split[1]);
            split = textBox3.Text.Split(',').Select(x => Convert.ToInt32(x)).ToList();
            Point l2p1 = new Point(split[0], split[1]);
            split = textBox4.Text.Split(',').Select(x => Convert.ToInt32(x)).ToList();
            Point l2p2 = new Point(split[0], split[1]);

            Graphics graphics = Graphics.FromImage(bitmap);
            Pen pen = new Pen(Color.Black, 1);
            graphics.DrawLine(pen, l1p1.X * (bitmap.Width / 80) + width, l1p1.Y * (bitmap.Width / 80) + height, l1p2.X * (bitmap.Width / 80) + width, l1p2.Y * (bitmap.Width / 80) + height);
            graphics.DrawLine(pen, l2p1.X * (bitmap.Width / 80) + width, l2p1.Y * (bitmap.Width / 80) + height, l2p2.X * (bitmap.Width / 80) + width, l2p2.Y * (bitmap.Width / 80) + height);
            pictureBox1.Image = bitmap;

            double line1 = (double)(l1p2.Y - l1p1.Y) / (double)(l1p2.X - l1p1.X);
            double line2 = (double)(l2p2.Y - l2p1.Y) / (double)(l2p2.X - l2p1.X);
            if (line1 == line2)
            {
                textBox5.Text = "未相交";
                textBox6.Text = "";
            }
            else
            {
                double x = (line1 * l1p1.X - line2 * l2p1.X - l1p1.Y + l2p1.Y) / (line1 - line2);
                double y = line1 * x - line1 * l1p1.X + l1p1.Y;
                if (x >= new double[] { l1p1.X, l1p2.X, l2p1.X, l2p2.X }.Min() && x <= new double[] { l1p1.X, l1p2.X, l2p1.X, l2p2.X }.Max() && y >= new double[] { l1p1.Y, l1p2.Y, l2p1.Y, l2p2.Y }.Min() && y <= new double[] { l1p1.Y, l1p2.Y, l2p1.Y, l2p2.Y }.Max())
                {
                    textBox5.Text = "有相交";
                    textBox6.Text = $"{x.ToString("0.00")},{y.ToString("")}";
                }
                else
                {
                    textBox5.Text = "未相交";
                    textBox6.Text = "";
                }
            }
        }
    }
}
