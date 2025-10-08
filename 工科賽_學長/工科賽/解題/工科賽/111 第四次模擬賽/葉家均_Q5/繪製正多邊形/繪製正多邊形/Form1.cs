using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 繪製正多邊形
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            spColor.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var graphic = pictureBox.CreateGraphics();
            graphic.Clear(Color.White);
            var n = (int)txtNum.Value;
            var point = new List<Point>();
            var pen = new Pen(Color.Black, (int)txtBold.Value);
            var colorList = new List<Color> { Color.Black, Color.Red, Color.Green, Color.Blue };
            pen.Color = colorList[spColor.SelectedIndex];
            double angle = 360 / n;
            graphic.TranslateTransform(pictureBox.Width / 2,pictureBox.Height / 2);
            for (int i = 0; i < n; i++)
            {
                int x = (int)(Math.Cos((i * angle + 270) * Math.PI / 180) * 100);
                int y = (int)(Math.Sin((i * angle + 270) * Math.PI / 180) * 100);
                point.Add(new Point
                {
                    X = x,
                    Y = y
                });
            }

            if(!cbFill.Checked)
            {
                for (int i = 0; i < n - 1; i++)
                {
                    graphic.DrawLine(pen, point[i], point[i + 1]);
                }
                graphic.DrawLine(pen, point[0], point[point.Count - 1]);
            } else
            {
                var colorList2 = new List<Brush> { Brushes.Black, Brushes.Red, Brushes.Green, Brushes.Blue };
                graphic.FillPolygon(colorList2[spColor.SelectedIndex], point.ToArray());
            }
        }
    }
}
