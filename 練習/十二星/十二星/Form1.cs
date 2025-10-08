using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 十二星
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.FillEllipse(new SolidBrush(Color.Blue), new Rectangle(0, 0, 450, 450));
            for (int i = 0; i < 4; i++)
            {
                Point[] points = new Point[3];
                for (int j= 0; j < 3; j++)
                {
                    double x = 225 * Math.Cos((j * 120 + i * 90) * Math.PI / 180) + 225;
                    double y = 225 * Math.Sin((j * 120 + i * 90) * Math.PI / 180) + 225;
                    points[j] = new Point((int)x, (int)y);
                }
                g.FillPolygon(new SolidBrush(Color.White), points);
            }
            g.FillEllipse(new SolidBrush(Color.Blue), new Rectangle(75, 75, 300, 300));
            g.FillEllipse(new SolidBrush(Color.White), new Rectangle(90, 90, 270, 270));
        }
    }
}
