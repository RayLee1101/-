using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q5
{
    public partial class Form1 : Form
    {
        TextBox[] textBoxes;
        List<double> diss;
        PointF start;
        List<PointF> pointList;
        PointF[] pointFs =
        {
            new PointF(1.5f, 1.5f),
            new PointF(2f, 1f),
             new PointF(2.5f, 1.75f),
             new PointF(1.5f, 2),
             new PointF(3, 2),
             new PointF(1, 3.5f),
             new PointF(2, 3),
             new PointF(3.5f, 3)
        };

        public Form1()
        {
            InitializeComponent();
            start = new PointF(6f, 4f);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            groupBox1.Visible = false;
            groupBox2.Visible = false;
            flowLayoutPanel1.Controls.Clear();
            diss = null;
            if (textBox1.Text == "")
            {
                return;
            }
            int count = Convert.ToInt32(textBox1.Text);
            groupBox1.Visible = true;
            groupBox2.Visible = true;
            groupBox1.Text = $"請輸入{count}個點座標：x和y值";

            textBoxes = new TextBox[count * 2];
            pointList = null;
            for (int i = 0; i < count; i++)
            {
                Panel panel = new Panel()
                {
                    Width = flowLayoutPanel1.Size.Width,
                    Height = 32,
                    Padding = new Padding(0),
                    Margin = new Padding(0)
                };
                flowLayoutPanel1.Controls.Add(panel);
                Label label = new Label()
                {
                    AutoSize = false,
                    Width = panel.Size.Width / 2,
                    Height = panel.Size.Height,
                    Text = $"第x{i + 1}點座標",
                    Dock = DockStyle.Left,
                    Padding = new Padding(0),
                    Margin = new Padding(0)
                };
                panel.Controls.Add(label);
                TextBox textBox1 = new TextBox()
                {
                    Dock = DockStyle.Right,
                    Width = panel.Size.Width / 4,
                    Padding = new Padding(0),
                    Margin = new Padding(0)
                };
                TextBox textBox2 = new TextBox()
                {
                    Dock = DockStyle.Right,
                    Width = panel.Size.Width / 4,
                    Padding = new Padding(0),
                    Margin = new Padding(0)
                };
                panel.Controls.Add(textBox2);
                panel.Controls.Add(textBox1);
                textBoxes[i * 2] = textBox1;
                textBoxes[(i * 2) + 1] = textBox2;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (diss == null)
            {
                MakeList();
            }
            double max = diss.Max();
            int index = diss.IndexOf(max);
            textBox2.Text = max.ToString();
            label3.Text = $"測試點與第x{index + 1}點距離最遠";
            label3.Visible = true;
        }

        private void MakeList()
        {
            start = new PointF((float)Convert.ToDouble(tb_x.Text), (float)Convert.ToDouble(tb_y.Text));
            pointList = new List<PointF>();
            for (int i = 0; i < textBoxes.Length / 2; i++)
            {
                pointList.Add(new PointF((float)Convert.ToDouble(textBoxes[i * 2 + 1].Text), (float)Convert.ToDouble(textBoxes[i * 2].Text)));
            }
            diss = new List<double>();
            pointList.ForEach(x =>
            {
                diss.Add(Math.Sqrt(Math.Pow(start.X - x.X, 2) + Math.Pow(start.Y - x.Y, 2)));
            });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (diss == null)
            {
                MakeList();
            }
            double min = diss.Min();
            int index = diss.IndexOf(min);
            textBox3.Text = min.ToString();
            label4.Text = $"測試點與第x{index + 1}點距離最近";
            label4.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (diss == null)
            {
                MakeList();
            }
            double svg = diss.Average();
            textBox4.Text = svg.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (pointList == null)
            {
                MessageBox.Show("集合C中輸入點數錯誤，先用預設的8個點，來畫出點的分佈。請再輸入一次");
                pointList = pointFs.ToList();
            }

            Graphics graphics = pictureBox1.CreateGraphics();
            graphics.Clear(Color.White);
            graphics.DrawLine(Pens.Black, new Point(50, 50), new Point(300, 50));
            graphics.DrawLine(Pens.Black, new Point(50, 50), new Point(50, 300));
            graphics.DrawLine(Pens.Black, new Point(300, 50), new Point(300, 300));
            graphics.DrawLine(Pens.Black, new Point(50, 300), new Point(300, 300));
            double maxX = pointList.Max(x => x.X);
            double maxY = pointList.Max(x => x.Y);
            maxX = Math.Max(maxX, start.X);
            maxY = Math.Max(maxY, start.Y);
            double max = Math.Max(maxY, maxX);
            int times = Convert.ToInt32(Math.Ceiling(max) * 2);
            float d = 250f / times;
            for (int i = 0; i < times + 1 ; i++)
            {
                if (i % 2 == 0)
                {
                    graphics.DrawString((i / 2).ToString(), new Font("微軟正黑體", 10), Brushes.Blue, new PointF(30, 250 - d * i + 50 - 10));
                }
                graphics.DrawLine(Pens.Blue, new PointF(50, 250 - d * i + 50), new PointF(300, 250 - d * i + 50));
            }
            for (int i = 0; i < times + 1; i++)
            {
                if (i % 2 == 0)
                {
                    graphics.DrawString((i / 2).ToString(), new Font("微軟正黑體", 10), Brushes.Blue, new PointF(d * i + 50 - 5, 300));
                }
                graphics.DrawLine(Pens.Blue, new PointF(250 - d * i + 50, 50), new PointF(250 - d * i + 50, 300));
            }

            for (int i = 0; i < pointList.Count; i++)
            {
                var point = pointList[i];
                graphics.FillEllipse(Brushes.Red, new RectangleF(new PointF(d * point.X * 2 + 50 - 2, 250 - d * 2 * point.Y + 50 - 2), new Size(4, 4)));
                graphics.DrawString($"x{i + 1}", new Font("微軟正黑體", 10), Brushes.Black, new PointF(d *2 *  point.X + 50, 250 - d * 2 *point.Y + 50));
            }

            graphics.FillEllipse(Brushes.Red, new RectangleF(new PointF(d * start.X * 2 + 50 - 2, 250 - d * 2 * start.Y + 50 - 2), new Size(4, 4)));
            graphics.DrawString($"x", new Font("微軟正黑體", 10), Brushes.Black, new PointF(d * 2 * start.X + 50, 250 - d * 2 * start.Y + 50));
        }
    }
}
