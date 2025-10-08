using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tan波形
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
            g.DrawLine(new Pen(Color.Black), 325, 25, 325, 625);
            g.DrawLine(new Pen(Color.Black), 25, 325, 625, 325);
            g.DrawString("Tan", label1.Font, new SolidBrush(Color.Black), 325, 10);
            g.DrawString("角度", label1.Font, new SolidBrush(Color.Black), 625, 325);
            for (float i = 0; i <= 20; i++)
            {
                if (i % 2 == 0 && i != 10)
                    g.DrawString((i * 0.1 - 1).ToString(), label1.Font, new SolidBrush(Color.Black), 280, (float)(300 * (1 - i * 0.1) + 325));
                g.DrawLine(new Pen(Color.Black), 325, (float)(300 * (1 - i * 0.1) + 325), 310, (float)(300 * (1 - i * 0.1) + 325));
            }
            List<PointF> ans = new List<PointF>();
            for (float i = -180; i <= 180; i += 30)
            {
                double y = Math.Tan(Convert.ToInt32(i.ToString()) * Math.PI / 180);
                if (y >= -2 && y <= 2)
                {
                    ans.Add(new PointF((float)i / 180 * 300 + 325, (float)(300 * y + 325)));
                    g.DrawLine(new Pen(Color.Black), (float)i / 180 * 300 + 325, 325, (float)i / 180 * 300 + 325, 310);
                    if (i != 0 && (float)i % 90.0 == 0)
                        g.DrawString((i).ToString(), label1.Font, new SolidBrush(Color.Black), i / 180 * 300 + 300, 335);
                }
            }
            g.DrawCurve(new Pen(Color.Red), ans.ToArray()); ;
        }
    }
}
