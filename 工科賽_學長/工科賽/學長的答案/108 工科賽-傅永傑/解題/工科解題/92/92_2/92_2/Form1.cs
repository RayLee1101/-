using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _92_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Bitmap bmp;
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                bmp = new Bitmap(ofd.FileName);
                tabPage1.BackgroundImage = bmp;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Bitmap bmp2 = new Bitmap(bmp);
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int alpha = (int)Math.Floor(c.R * 0.299 + c.G * 0.587 + c.B * 0.114);
                    bmp2.SetPixel(i, j, Color.FromArgb(alpha, alpha, alpha));
                }
            }
            tabPage2.BackgroundImage = bmp2;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Bitmap bmp3 = new Bitmap(bmp);
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int alpha = 255 - (int)Math.Floor(c.R * 0.299 + c.G * 0.587 + c.B * 0.114);
                    bmp3.SetPixel(i, j, Color.FromArgb(alpha, alpha, alpha));
                }
            }
            tabPage3.BackgroundImage = bmp3;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int sill = int.Parse(txtT.Text);
            Bitmap bmp4 = new Bitmap(bmp);
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int alpha = (int)Math.Floor(c.R * 0.299 + c.G * 0.587 + c.B * 0.114) > sill ? 255 : 0;
                    bmp4.SetPixel(i, j, Color.FromArgb(alpha, alpha, alpha));
                }
            }
            tabPage4.BackgroundImage = bmp4;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Bitmap bmp5 = new Bitmap(bmp);
            List<int> gray = new List<int>();
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int alpha = (int)Math.Floor(c.R * 0.299 + c.G * 0.587 + c.B * 0.114);
                    gray.Add(alpha);
                    bmp5.SetPixel(i, j, Color.FromArgb(alpha, alpha, alpha));
                }
            }
            int min = gray.Min();
            int max = gray.Max();
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp5.GetPixel(i, j);
                    int alpha = (c.R - min) * 255 / (max - min);
                    bmp5.SetPixel(i, j, Color.FromArgb(alpha, alpha, alpha));
                }
            }
            lblMin.Text = "Min值：" + min.ToString();
            lblMax.Text = "Max值：" + max.ToString();
            tabPage5.BackgroundImage = bmp5;
        }
    }
}
