using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cos波形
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
            Pen pen = new Pen(Color.Black);
            g.DrawLine(pen, 50, 300, 550, 300);
            g.DrawLine(pen, 300, 50, 300, 550);
            for(int i = -10; i <= 10; i++)
            {
                double y = 300 - i * 25;
                if (i % 2 == 0 && i != 0)
                    g.DrawString((i * 0.1).ToString(), label1.Font, new SolidBrush(Color.Black), 275, (float)y);
                g.DrawLine(pen, 300, (float)y, 310, (float)y);
            }
            List<PointF> ans = new List<PointF>();
            for(int i = -180; i <= 180; i+= 30)
            {
                float x = (float)i / 180 * 250 + 300;
                float y = 300 - (float)Math.Cos(i * Math.PI / 180) * 250;
                if (i != 0 && i % 90 == 0)
                    g.DrawString((i).ToString(), label1.Font, new SolidBrush(Color.Black), x, 315);
                g.DrawLine(pen, x, 300, x, 290);
                ans.Add(new PointF(x, y));
            }
            g.DrawCurve(new Pen(Color.Red), ans.ToArray());
        }
    }
}
