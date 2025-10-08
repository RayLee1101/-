using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace _102_4
{
    public partial class Form1 : Form
    {
        OpenFileDialog ofd = new OpenFileDialog();
        public Form1()
        {
            InitializeComponent();
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            ofd.InitialDirectory = Directory.GetCurrentDirectory();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(pictureBox1.Image != null)
            {
                Bitmap source = new Bitmap(pictureBox1.Image);
                Bitmap result = new Bitmap(pictureBox1.Image);

                for(int i = 0;i < source.Height;i ++)
                {
                    for(int j = 0;j < source.Width;j++)
                    {
                        Color currentColor = source.GetPixel(j, i);
                        if ((currentColor.R + currentColor.G + currentColor.B) / 3 > 0)
                        {
                            result.SetPixel(j, i, put(source, j, i));
                        }
                    }
                }
                pictureBox1.Image = result;
            }
        }
        Point[] dir = new Point[]
        {
            new Point(1, 0),
            new Point(1, -1),
            new Point(-1, 0),
            new Point(-1, 1),
            new Point(0, 1),
            new Point(-1, 1),
            new Point(0, -1),
            new Point(1, -1),
        };
        Color put(Bitmap bmp, int x,int y)
        {
            foreach (var p in dir)
            {
                int tx = x + p.X, ty = y + p.Y;

                if (tx < 0 || tx >= bmp.Width || ty < 0 || ty >= bmp.Height) continue;

                Color nc = bmp.GetPixel(tx, ty);
                if ((nc.R + nc.G + nc.B) / 3 < 255)
                    return Color.Black;
            }
            return Color.White;
        }
    }
}
