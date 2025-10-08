using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 箭頭
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            //Graphics g = e.Graphics;
            //g.SmoothingMode = SmoothingMode.AntiAlias;
            //g.FillRectangle(Brushes.White, this.ClientRectangle);
            //Pen p = new Pen(Color.Black, 10);
            //p.StartCap = LineCap.Round;
            //p.EndCap = LineCap.ArrowAnchor;
            //g.DrawLine(p, 30, 30, 80, 30);
            //p.Dispose();
            Graphics g = e.Graphics;

            Pen pen = new Pen(Color.Black, 2); 

            Point[] arrowPoints = new Point[]
            {
            new Point(50, 100),
            new Point(100, 50),
            new Point(100, 75),
            new Point(150, 75),
            new Point(150, 125),
            new Point(100, 125),
            new Point(100, 150),
            new Point(50, 100)
            };

            g.DrawPolygon(pen, arrowPoints);
        }
    }
}
