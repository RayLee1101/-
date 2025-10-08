using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Bitmap img;
        double ppm = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog of = new OpenFileDialog();
            of.Filter = "Image File|*.jpg;*.png;";
            of.ShowDialog();
            img = new Bitmap(of.FileName);
            int width = img.Width;
            int height = img.Height;
            int max = 0;
            int min = height;
            for (int x=0;x<=width/5*2;x++)
            {
                for(int y = 0; y <= height - 1; y++)
                {
                    Color c = img.GetPixel(x,y);
                    double g = c.R * 0.3 + c.G * 0.59 + c.B * 0.11;
                    if (g <= 200)
                    {
                        if (max < y)
                        {
                            max = y;
                        }

                        if (min > y)
                        {
                            min = y;
                        }
                    }
                }
            }
            int l = max - min;
            ppm = 830d/l;
            pictureBox1.Image = img;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int width = img.Width;
            int height = img.Height;
            int max = 0;
            int min = height;
            for (int x = width / 5 * 2; x <= width-1; x++)
            {
                for (int y = 0; y <= height - 1; y++)
                {
                    Color c = img.GetPixel(x, y);
                    double g = c.R * 0.3 + c.G * 0.59 + c.B * 0.11;
                    if (g <= 200)
                    {
                        if (max < y)
                        {
                            max = y;
                        }

                        if (min > y)
                        {
                            min = y;
                        }
                    }
                }
            }
            int l = max - min;
            double v = ppm * l;
            textBox1.Text = v + "";
            pictureBox1.Image = img;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int width = img.Width;
            int height = img.Height;
            int max = 0;
            int min = height;
            for (int x = width / 5 * 2; x <= width-1; x++)
            {
                for (int y = 0; y <= height - 1; y++)
                {
                    Color c = img.GetPixel(x, y);
                    double g = c.R * 0.3 + c.G * 0.59 + c.B * 0.11;
                    if (g <= 200)
                    {
                        if (max < x)
                        {
                            max = x;
                        }

                        if (min > x)
                        {
                            min = x;
                        }
                    }
                }
            }
            int l = max - min;
            double v = ppm * l;
            textBox2.Text = v + "";
        }
    }
}
