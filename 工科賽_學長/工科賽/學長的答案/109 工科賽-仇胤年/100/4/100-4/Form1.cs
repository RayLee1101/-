using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace _100_4
{
    public partial class Form1 : Form
    {
        Bitmap image;
        Bitmap gimage;
        int max_g = 0;
        int min_g = 255;
        int max_count = 0;
        int[] map;
        double max_count_p = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void 檔案ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void 開啟彩色檔案ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Title = "開啟彩色檔案";
            open.ShowDialog();
            string file = open.FileName;
            this.image = new Bitmap(file);
            this.pictureBox1.Image = this.image;

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void 結束離開ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void 彩色影像轉灰階影像ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gimage = new Bitmap(this.image.Width,this.image.Height);
            max_g = 0;
            min_g = 255;
            map = new int[256];

            for(int i = 0; i <= this.image.Width - 1; i ++)
            {
                for (int j = 0; j <= this.image.Height - 1; j ++)
                {
                    Color c = this.image.GetPixel(i, j);
                    int g = Convert.ToInt32(c.R * 0.3 + c.G * 0.59 + c.B * 0.11);
                    gimage.SetPixel(i, j, Color.FromArgb(g, g, g));
                    if (max_g < g)
                    {
                        max_g = g;
                    }
                    if (min_g > g)
                    {
                        min_g = g;
                    }
                    map[g]++;
                }
            }

            int m = 0;
            double mv = 0;
            int mi = 0;
            foreach(int a in map)
            {
                if (mv < a)
                {
                    m = mi;
                    mv = a;
                }
                mi++;
            }
            max_count = m;
            max_count_p = mv/(this.image.Width * this.image.Height);
            this.pictureBox2.Image = gimage;
        }

        private void 求最小灰階和最大灰階ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.textBox1.Text = min_g + "";
            this.textBox2.Text = max_g + "";
        }

        private void 求出現最多灰階和此機率ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.textBox3.Text = max_count + "";
            this.textBox4.Text = max_count_p + "";
        }

        private void 畫出灰階影像質方圖ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.chart1.Series.Clear();
            Series s = this.chart1.Series.Add("Data");
            s.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            for(int i = 0; i <= 255; i++)
            {
                s.Points.AddXY(i+"",map[i]);
            }
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }
}
