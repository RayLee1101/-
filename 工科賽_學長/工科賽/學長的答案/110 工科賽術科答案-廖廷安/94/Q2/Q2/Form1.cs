using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q2
{
    public partial class Form1 : Form
    {
        Bitmap bitmap1, bitmap2, bitmap1G, bitmap2G;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                bitmap1 = (Bitmap)Image.FromFile(dialog.FileName);
                pictureBox1.Image = bitmap1;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (bitmap1 == null)
            {
                return;
            }
            bitmap1G = new Bitmap(bitmap1.Width, bitmap1.Height);
            for (int x = 0; x < bitmap1.Width; x++)
            {
                for (int y = 0; y < bitmap1.Height; y++)
                {
                    Color color = bitmap1.GetPixel(x, y);
                    int avg = Convert.ToInt32(new int[] { color.R, color.G, color.B }.Average());
                    bitmap1G.SetPixel(x, y, Color.FromArgb(255, avg, avg, avg));
                }
            }
            pictureBox2.Image = bitmap1G;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                bitmap2 = (Bitmap)Image.FromFile(dialog.FileName);
                pictureBox3.Image = bitmap2;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (bitmap2 == null)
            {
                return;
            }
            bitmap2G = new Bitmap(bitmap2.Width, bitmap2.Height);
            for (int x = 0; x < bitmap2.Width; x++)
            {
                for (int y = 0; y < bitmap2.Height; y++)
                {
                    Color color = bitmap2.GetPixel(x, y);
                    int avg = Convert.ToInt32(new int[] { color.R, color.G, color.B }.Average());
                    bitmap2G.SetPixel(x, y, Color.FromArgb(255, avg, avg, avg));
                }
            }
            pictureBox4.Image = bitmap2G;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (bitmap1G == null || bitmap2G == null)
            {
                return;
            }

            Bitmap diff = new Bitmap(bitmap1G.Width, bitmap1G.Height);
            for (int x = 0; x < bitmap1G.Width; x++)
            {
                for (int y = 0; y < bitmap1G.Height; y++)
                {
                    Color color1 = bitmap1G.GetPixel(x, y);
                    Color color2 = bitmap2G.GetPixel(x, y);
                    int d = Convert.ToInt32(Math.Abs(color1.R - color2.R));
                    diff.SetPixel(x, y, Color.FromArgb(255, 255 - d, 255 - d, 255 - d));
                }
            }
            pictureBox5.Image = diff;
        }
    }
}
