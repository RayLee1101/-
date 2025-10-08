using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 星型繪製_填滿
{
    public partial class Form1 : Form
    {
        private List<Color> colorList = new List<Color>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var cv = new ColorConverter();
            colorList.Add((Color)cv.ConvertFromString("#000000"));
            colorList.Add((Color)cv.ConvertFromString("#FF0000"));
            colorList.Add((Color)cv.ConvertFromString("#00FF00"));
            colorList.Add((Color)cv.ConvertFromString("#0000FF"));

            cbColor.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var graphic = pictureBox1.CreateGraphics();
            graphic.Clear(Color.White);
            graphic.TranslateTransform(pictureBox1.Width / 2, pictureBox1.Height / 2);
            var n = (int)txtN.Value;
            var bold = (int)txtBold.Value;
            var isFill = cbFill.Checked;
            var color = colorList[cbColor.SelectedIndex];
            var pen = new Pen(color, bold);
            var pointList = new List<Point>();
            var angle = 360 / n;
            for (int i = 0; i < n; i++)
            {
                var x = Math.Cos((i * angle - 90) * Math.PI / 180) * 100;
                var y = Math.Sin((i * angle - 90) * Math.PI / 180) * 100;

                pointList.Add(new Point { 
                    X = (int)x,
                    Y = (int)y
                });
            }

            if(isFill)
            {
                graphic.FillPolygon(new SolidBrush(color) , pointList.ToArray());
            } else
            {
                for (int i = 1; i < pointList.Count; i++)
                {
                    graphic.DrawLine(pen, pointList[i], pointList[i - 1]);
                }
                graphic.DrawLine(pen, pointList[0], pointList[pointList.Count - 1]);
            }
        }
    }
}
