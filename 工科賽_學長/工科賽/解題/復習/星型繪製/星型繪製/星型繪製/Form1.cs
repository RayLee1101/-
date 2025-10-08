using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 星型繪製
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var n = (int)txtN.Value;
            var r1 = txtR1.Text.toInt() * 2;
            var r2 = txtR2.Text.toInt() * 2;

            var graphic = pictureBox1.CreateGraphics();
            graphic.Clear(Color.White);
            var pen = new Pen(Color.Black, 2);
            var pointList = new List<Point>();
            var angle = 360 / n / 2;
            for (int i = 0; i < n * 2; i++)
            {
                var x = Math.Cos((angle * i + 90) * Math.PI / 180);
                var y = Math.Sin((angle * i + 90) * Math.PI / 180);

                x *= i % 2 == 0 ? r2 : r1;
                y *= i % 2 == 0 ? r2 : r1;
                
                pointList.Add(new Point((int)x, (int)y));
            }

            graphic.TranslateTransform(pictureBox1.Width / 2, pictureBox1.Height / 2);
            for (int i = 0; i < pointList.Count - 1; i++)
            {
                graphic.DrawLine(pen, pointList[i], pointList[i + 1]);
            }

            graphic.DrawLine(pen, pointList[0], pointList[pointList.Count - 1]);
        }
    }

    static class Extension
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }
    }
}
