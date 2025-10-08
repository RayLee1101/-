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

namespace 傳統時鐘
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            new Thread(() =>
            {
                while(true)
                {
                    drawClock();
                    Thread.Sleep(1000);
                }
            }).Start();

        }

        public void drawClock()
        {
            var graphic = pictureBox1.CreateGraphics();
            graphic.Clear(SystemColors.Control);

            graphic.TranslateTransform(pictureBox1.Width / 2, pictureBox1.Height / 2);
            var radius = pictureBox1.Width > pictureBox1.Height ? pictureBox1.Height / 2 - 20 : pictureBox1.Width / 2 - 20;
            var blackPen = new Pen(Color.Black, 3);
            var blackBoldPen = new Pen(Color.Black, 6);
            var blackThinPen = new Pen(Color.Gray, 2);
            var bluePen = new Pen(Color.Blue, 1.5f);
            var redPen = new Pen(Color.Red, 8);
            var greenPen = new Pen(Color.LimeGreen, 4);

            // background clock
            graphic.DrawEllipse(blackPen, Rectangle.FromLTRB(-radius, -radius, radius, radius));
            graphic.FillEllipse(Brushes.White, Rectangle.FromLTRB(-radius, -radius, radius, radius));

            // draw number and scale
            var rotate = 360 / 60;
            for (int i = 0; i < 60; i++)
            {
                if(i % 5 == 0)
                {
                    graphic.DrawLine(blackBoldPen, new Point(0, -radius), new Point(0, -radius + 20));
                    graphic.DrawString(i.ToString(), new Font(FontFamily.GenericMonospace, 20, FontStyle.Bold), Brushes.Black, new Point(0 - 12, -radius + 28));
                } else
                {
                    graphic.DrawLine(blackThinPen, new Point(0, -radius), new Point(0, -radius + 10));
                }
                
                graphic.RotateTransform(rotate);
            }

            graphic.FillEllipse(Brushes.LimeGreen, Rectangle.FromLTRB(-12, -12, 12, 12));

            // draw hour, minute, second indicator
            var hour = DateTime.Now.Hour;
            var minute = DateTime.Now.Minute;
            var second = DateTime.Now.Second;

            // blue -> green -> red
            graphic.TranslateTransform(-(pictureBox1.Width / 2), -(pictureBox1.Height / 2));
            graphic.DrawImage(drawLine(bluePen, second, radius, 60), new Point(0,0));
            graphic.DrawImage(drawLine(greenPen, minute, radius, 80), new Point(0, 0));
            graphic.DrawImage(drawLine(redPen, hour, radius, 120), new Point(0, 0));
        }

        public Bitmap drawLine(Pen pen, int value, int radius, int diff)
        {
            var bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            var graphicIndicator = Graphics.FromImage(bitmap);
            var rotate = 6 * value;
            graphicIndicator.TranslateTransform(pictureBox1.Width/ 2, pictureBox1.Height / 2);
            graphicIndicator.RotateTransform(rotate);
            graphicIndicator.DrawLine(pen, new Point(0, 0), new Point(0, -radius + diff));
            graphicIndicator.RotateTransform(360 - rotate);
            graphicIndicator.Save();
            return bitmap;
        }
    }
}
