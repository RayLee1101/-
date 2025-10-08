using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 影像處理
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
                Bitmap bmp = new Bitmap(ofd.FileName);
                p1.Image = bmp;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Bitmap bmp = new Bitmap(p1.Image);
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int gray = (int)(0.299 * c.R + 0.587 * c.G + 0.114 * c.B);
                    bmp.SetPixel(i, j, Color.FromArgb(gray, gray ,gray));
                }
            }
            p2.Image = bmp;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Bitmap bmp = new Bitmap(p2.Image);
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int G = 255 - c.G;
                    bmp.SetPixel(i, j, Color.FromArgb(G, G, G));
                }
            }
            p3.Image = bmp;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Bitmap bmp = new Bitmap(p1.Image);
            double max = 0;
            double min = int.MaxValue;
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    double gray = (0.299 * c.R + 0.587 * c.G + 0.114 * c.B);
                    min = Math.Min(min, gray);
                    max = Math.Max(max, gray);
                }
            }
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int gray = (int)(0.299 * c.R + 0.587 * c.G + 0.114 * c.B);
                    double G = (gray - min) / (max - min) * 255;
                    int gra = (int)G;
                    bmp.SetPixel(i, j, Color.FromArgb(gra, gra, gra));
                }
            }
            p4.Image = bmp;
            lblMax.Text = max.ToString();
            lblMin.Text = min.ToString();
        }
    }
}
