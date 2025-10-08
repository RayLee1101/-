using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 星形繪製
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var pen = new Pen(Color.Black);
            var graphics = picBox.CreateGraphics();
            graphics.TranslateTransform(picBox.Width / 2, picBox.Height / 2);

            var n = (int)txtNumber.Value;
            var r1 = int.Parse(txtR1.Text) * 2;
            var r2 = int.Parse(txtR2.Text) * 2;
            var angle = 360 / n / 2;
            var point = new Point[n * 2];
            graphics.Clear(Color.White);
            for (int i = 0; i < point.Count(); i++)
            {
                var x = Math.Cos((i * angle + 90) * Math.PI / 180);
                var y = Math.Sin((i * angle + 90) * Math.PI / 180);

                if(i % 2 == 1)
                {
                    x *= r1;
                    y *= r1;
                } else
                {
                    x *= r2;
                    y *= r2;
                }

                var p = new Point()
                {
                    X = (int)x,
                    Y = (int)y
                };
                point[i] = p;
            }

            for (int i = 0; i < point.Count() - 1; i++)
            {
                graphics.DrawLine(pen, point[i], point[i + 1]);
            }

            graphics.DrawLine(pen, point[0], point[point.Count() - 1]);
        }
    }
}
