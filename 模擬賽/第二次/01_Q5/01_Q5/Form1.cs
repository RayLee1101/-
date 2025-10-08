using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01_Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    g.FillRectangle(new SolidBrush(Color.DarkBlue), j * 100, i * 100, 100, 100);
                }
            }
            Pen pen = new Pen(Color.Black);
            for(int i = 1; i < 5; i++)
            {
                g.DrawLine(pen, i * 100, 0, i * 100, 400);
                g.DrawLine(pen, 0, i * 100, 400, i * 100);
            }
        }
    }
}
