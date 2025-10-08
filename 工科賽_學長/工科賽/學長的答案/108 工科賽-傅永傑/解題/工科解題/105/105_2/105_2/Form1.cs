using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _105_2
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
                p1.Image = bmp;
            }
        }
        double percent = 0;
        private void button2_Click(object sender, EventArgs e)
        {
            int cheirHeight = 0;
            int cheirHeightLow = bmp.Height;
            int ansHeight = 0;
            int ansHeightLow = bmp.Height;
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    double value = c.R * 0.3 + c.G * 0.59 + c.B * 0.11;
                    if(i <= (bmp.Width / 5 * 2))
                    {
                        if(value <= 200)
                        {
                            int height = bmp.Height - j;
                            if (height < cheirHeightLow)
                                cheirHeightLow = height;
                            if (height > cheirHeight)
                                cheirHeight = height;
                        }
                    }
                    else
                    {
                        if (value <= 200)
                        {
                            int height = bmp.Height - j;
                            if (height < ansHeightLow)
                                ansHeightLow = height;
                            if (height > ansHeight)
                                ansHeight = height;
                        }
                    }
                }
            }
            percent = (830 / (double)(cheirHeight - cheirHeightLow));
            txtheight.Text = ((double)(ansHeight - ansHeightLow) * percent).ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int ansWeight = 0;
            int ansWeightLow = bmp.Width;
            for (int i = 0; i < bmp.Height; i++)
            {
                for (int j = 0; j < bmp.Width; j++)
                {
                    Color c = bmp.GetPixel(j, i);
                    double value = c.R * 0.3 + c.G * 0.59 + c.B * 0.11;
                    int weight = bmp.Width - j;
                    if(j > bmp.Width / 7 * 3)
                    {
                        if (value <= 200)
                        {
                            if (weight > ansWeight)
                                ansWeight = weight;
                            if (weight < ansWeightLow)
                                ansWeightLow = weight;
                        }
                    }
                }
            }
            txtweight.Text = ((double)(ansWeight - ansWeightLow) * percent).ToString();
        }
    }
}
