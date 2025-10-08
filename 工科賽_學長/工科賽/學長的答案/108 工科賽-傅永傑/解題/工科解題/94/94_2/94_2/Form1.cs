using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _94_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = Environment.CurrentDirectory;
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                p1.Image = new Bitmap(ofd.FileName);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = Environment.CurrentDirectory;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                p2.Image = new Bitmap(ofd.FileName);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Bitmap bmp = new Bitmap(p1.Image);
            Bitmap new_bmp = new Bitmap(bmp);
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int gray = (c.R + c.B + c.G) / 3;
                    new_bmp.SetPixel(i, j, Color.FromArgb(gray, gray, gray));
                }
            }
            p3.Image = new_bmp;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Bitmap bmp = new Bitmap(p2.Image);
            Bitmap new_bmp = new Bitmap(bmp);
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int gray = (c.R + c.B + c.G) / 3;
                    new_bmp.SetPixel(i, j, Color.FromArgb(gray, gray, gray));
                }
            }
            p4.Image = new_bmp;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Bitmap bmp1 = new Bitmap(p3.Image);
            Bitmap bmp2 = new Bitmap(p4.Image);
            Bitmap new_bmp = new Bitmap(p3.Image);
            for (int i = 0; i < new_bmp.Width; i++)
            {
                for (int j = 0; j < new_bmp.Height; j++)
                {
                    Color c1 = bmp1.GetPixel(i, j);
                    Color c2 = bmp2.GetPixel(i, j);
                    int val = Math.Abs(c1.R - c2.R);
                    if(val < 10)
                        new_bmp.SetPixel(i, j, Color.FromArgb(255, 255, 255));
                }
            }
            p5.Image = new_bmp;
        }
    }
}
