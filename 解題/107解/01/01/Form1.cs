using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01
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
            Background(g);
        }
        public int[,] light = new int[,] {{1, 0, 0, 0, 0, 1},
                                          {1, 0, 0, 0, 1, 0},
                                          {1, 0, 0, 1, 0, 0},
                                          {0, 0, 1, 1, 0, 0},
                                          {0, 1, 0, 1, 0, 0},
                                          {1, 0, 0, 1, 0, 0}};
        public int num = -1;
        private void button1_Click(object sender, EventArgs e)
        {
            num = 0;
            button2_Click(sender, e);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            Background(g);
            if (num >= 0)
            {
                
                SolidBrush red = new SolidBrush(Color.Red);
                SolidBrush yellow = new SolidBrush(Color.Yellow);
                SolidBrush green = new SolidBrush(Color.Green);
                if (light[num,0] == 1)
                {
                    g.FillEllipse(red, 0, 0, 100, 100);
                }
                if (light[num,1] == 1)
                {
                    g.FillEllipse(yellow, 0, 110 ,100, 100);
                }
                if (light[num, 2] == 1)
                {
                    g.FillEllipse(green, 0, 220 , 100, 100);
                }
                if (light[num, 3] == 1)
                {
                    g.FillEllipse(red, 220, 440, 100, 100);
                }
                if (light[num, 4] == 1)
                {
                    g.FillEllipse(yellow, 330, 440, 100, 100);
                }
                if (light[num, 5] == 1)
                {
                    g.FillEllipse(green, 440, 440, 100, 100);
                }
                num = ++num % 6;
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            num = -1;
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            Background(g);
        }
        public void Background(Graphics g)
        {
            g.DrawLine(new Pen(Color.Black, 3), 0, 330, 540, 330);
            g.DrawLine(new Pen(Color.Black, 3), 0, 440, 540, 440);
            g.DrawLine(new Pen(Color.Black, 3), 220, 0, 220, 540);
            g.DrawLine(new Pen(Color.Black, 3), 110, 0, 110, 540);
        }
    }
}
