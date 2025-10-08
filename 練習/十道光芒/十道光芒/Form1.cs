using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 十道光芒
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
            Point[] points = new Point[10];
            for(int i = 0; i < 10; i++)
            {
                double x = 200 * Math.Cos(36 * i * Math.PI / 180) + 225;
                double y = 200 * Math.Sin(36 * i * Math.PI / 180) + 225;
                points[i] = new Point((int)x, (int)y);
            }
            g.FillPolygon(new SolidBrush(Color.White), new Point[] { points[0], points[2], points[4], points[6], points[8], });
            g.FillPolygon(new SolidBrush(Color.White), new Point[] { points[1], points[3], points[5], points[7], points[9], });
        }
    }
}
