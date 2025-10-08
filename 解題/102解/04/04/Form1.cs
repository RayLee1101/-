using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<List<int>> px = new List<List<int>>();
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string Path = openFileDialog.FileName;
                Bitmap img = new Bitmap(Path);
                for (int i = 0; i < img.Height; i++)
                {
                    List<int> ints = new List<int>();
                    for (int j = 0; j < img.Width; j++)
                    {
                        Color c = img.GetPixel(j, i);
                        ints.Add((c.R == 0&& c.G == 0&& c.B == 0) ? 1 : 0);
                    }
                    px.Add(ints);
                }
                draw();
            }
        }
        public void draw()
        {
            Graphics g = pictureBox1.CreateGraphics();
            int n = 0;
            
            for (int i = 0; i < px.Count; i++)
            {
                for(int j = 0; j < px[i].Count; j++)
                {
                    if (px[i][j] == 1)
                    {
                        g.FillRectangle(new SolidBrush(Color.Black), j * 5, i * 5, 5, 5);
                    }

                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<List<int>> ints = new List<List<int>>();
            for(int i = 0; i < px.Count;i++)
            {
                List<int> ints1 = new List<int>();
                for(int j = 0; j < px[i].Count; j++)
                {
                    ints1.Add(px[i][j]);
                }
                ints.Add(ints1);
            }
            for(int i = 0; i < px.Count; i++)
            {
                for( int j = 0; j< px[i].Count; j++)
                {
                    if (px[i][j] == 1)
                    {
                        for(int k = i - 1; k <= i + 1; k++)
                        {
                            if(k < px.Count && k >= 0)
                            {
                                for(int l = j - 1; l <= j + 1; l++)
                                {
                                    if (l < px[k].Count && l >= 0)
                                    {
                                        ints[k][l] = 1;
                                    }
                                }
                            }
                        }           
                    }
                }
            }
            px = ints;
            draw();
        }
    }
}
