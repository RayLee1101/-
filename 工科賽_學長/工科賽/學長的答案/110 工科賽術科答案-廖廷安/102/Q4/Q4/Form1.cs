using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q4
{
    public partial class Form1 : Form
    {
        Bitmap bitmap;
        int[,] color;
        int[] dx = { -1, -1, -1, 0, 0, 0, 1, 1, 1 };
        int[] dy = { -1, 0, 1, -1, 0, 1, -1, 0, 1 };

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                bitmap = (Bitmap)Image.FromFile(dialog.FileName);
                color = new int[bitmap.Width, bitmap.Height];
                if (bitmap.Size.Width <= pictureBox1.Size.Width && bitmap.Size.Height <= pictureBox1.Size.Height)
                {
                    pictureBox1.Size = bitmap.Size;
                }
                for (int i = 0; i < bitmap.Width; i++)
                {
                    for (int j = 0; j < bitmap.Height; j++)
                    {
                        Color c = bitmap.GetPixel(i, j);
                        if (c.R == 0 && c.G == 0 && c.B == 0)
                        {
                            color[i, j] = 1;
                        }
                    }
                }
                pictureBox1.Image = bitmap;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Bitmap newBitmap = new Bitmap(bitmap);

            for (int i = 0; i < bitmap.Width; i++)
            {
                for (int j = 0; j < bitmap.Height; j++)
                {
                    Color c = bitmap.GetPixel(i, j);
                    if (c.R == 0 && c.G == 0 && c.B == 0)
                    {
                        for (int k = 0; k < 9; k++)
                        {
                            int x = dx[k] + i;
                            int y = dy[k] + j;
                            if (!isOver(x, y))
                            {
                                color[x, y] = 1;
                                newBitmap.SetPixel(x, y, Color.FromArgb(255, 0, 0, 0));
                            }
                        }
                    }
                }
            }

            pictureBox1.Image = newBitmap;
            bitmap = newBitmap;
        }

        private bool isOver(int x, int y)
        {
            return x < 0 || y < 0 || x >= bitmap.Width || y >= bitmap.Height;
        }
    }
}
