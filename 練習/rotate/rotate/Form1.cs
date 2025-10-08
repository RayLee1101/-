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

namespace rotate
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int n = 0;
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            //Graphics g = e.Graphics;
            //g.TranslateTransform(pictureBox1.Width / 2, pictureBox1.Height / 2);
            //g.RotateTransform(n);
            //g.FillRectangle(new SolidBrush(Color.Blue),-200,-200,400,400);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            n = rand.Next(0,360);
            Graphics g = pictureBox1.CreateGraphics ();
            g.Clear(Color.White);
            g.TranslateTransform(pictureBox1.Width / 2, pictureBox1.Height / 2);
            g.RotateTransform(n);
            Color[] colors = new Color[] { Color.Blue, Color.Red, Color.Green, Color.Yellow};
            for(int i =0; i < 4; i++)
            {
                g.FillPie(new SolidBrush(colors[i]), new Rectangle(-200, -200, 400, 400),i * 90,90);
            }
        }
    }
}
