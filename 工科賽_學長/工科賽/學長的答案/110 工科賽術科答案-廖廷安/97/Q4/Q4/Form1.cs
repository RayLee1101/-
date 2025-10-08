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
        List<TextBox> textBoxes;
        List<PointF> pointFs;

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                return;
            }
            textBoxes = new List<TextBox>();
            pointFs = new List<PointF>();

            int count = Convert.ToInt32(textBox1.Text);
            for (int i = 0; i < count; i++)
            {
                Panel panel = new Panel()
                {
                    Width = flowLayoutPanel1.Size.Width,
                    Padding = new Padding(0),
                    Margin = new Padding(0),
                    Height = 20
                };

                Label label = new Label()
                {
                    Dock = DockStyle.Left,
                    Text = "請輸入每一點資料的x, y座標[x y]: ",
                    Margin = new Padding(0),
                    AutoSize = false,
                    Height = panel.Size.Height,
                    Width = Convert.ToInt32(panel.Size.Width * 0.7)
                };

                TextBox textBox = new TextBox()
                {
                    Dock = DockStyle.Right,
                    Margin = new Padding(0),
                    Height = panel.Size.Height,
                    Width = Convert.ToInt32(panel.Size.Width * 0.3)
                };

                panel.Controls.Add(label);
                panel.Controls.Add(textBox);
                flowLayoutPanel1.Controls.Add(panel);
                textBoxes.Add(textBox);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pointFs = textBoxes.Select(x =>
            {
                string text = x.Text;
                text = text.Replace("[", "").Replace("]", "");
                var split = text.Split(' ').Select(y => (float)Convert.ToDouble(y)).ToList();
                return new PointF(split[0], split[1]);
            })
                .ToList();

            double xSum = pointFs.Sum(x => x.X);
            double xPow = pointFs.Sum(x => Math.Pow(x.X, 2));
            double xySum = pointFs.Sum(x => x.X * x.Y);
            double xAvg = pointFs.Average(x => x.X);
            double yAvg = pointFs.Average(x => x.Y);

            double m = (xySum - xSum * yAvg) / (xPow - xSum * xAvg);
            double b = yAvg - m * xAvg;
            lb_result.Text = $"斜率(m) = {m.ToString("0.000")}\r\n截距(b) = {b.ToString("0.000")}\r\n總資料點數 = {pointFs.Count}";

            Draw(m);
        }

        private void Draw(double m)
        {
            
        }
    }
}
