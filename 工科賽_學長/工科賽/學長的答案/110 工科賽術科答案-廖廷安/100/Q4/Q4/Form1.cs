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
        Bitmap input;
        int[] gray;

        public Form1()
        {
            InitializeComponent();
        }

        private void 結束離開ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void 開啟彩色影像檔OpenColorImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                input = (Bitmap)Image.FromFile(dialog.FileName);
                pictureBox1.Image = input;
            }
        }

        private void 彩色影像轉灰階影像ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Bitmap bitmap = new Bitmap(input.Width, input.Height);
            gray = new int[256];
            for (int i = 0; i < bitmap.Width; i++)
            {
                for (int j = 0; j < bitmap.Height; j++)
                {
                    Color color = input.GetPixel(i, j);
                    double g = color.R * 0.3 + color.G * 0.6 + color.B * 0.1;
                    g = Convert.ToInt32(g);
                    bitmap.SetPixel(i, j, Color.FromArgb(255, (int)g, (int)g, (int)g));
                    gray[(int)g] += 1;
                }
            }
            pictureBox2.Image = bitmap;
        }

        private void 劃出灰階影像值方圖ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            chart1.Series.Clear();
            chart1.Series.Add("Gray");
            chart1.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            for (int i = 0; i < 256; i++)
            {
                chart1.Series[0].Points.AddXY(i, gray[i]);
            }
        }

        private void 求最小灰階和最大灰階ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int first = gray.ToList().Where(x => x != 0).First();
            int firstIndex = gray.ToList().IndexOf(first);
            textBox1.Text = firstIndex.ToString();
            int last = gray.ToList().Where(x => x != 0).Last();
            int lastIndex = gray.ToList().IndexOf(last);
            textBox2.Text = lastIndex.ToString();
        }

        private void 求出現最多之灰階和此機率ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int max = gray.ToList().Max();
            int index = gray.ToList().LastIndexOf(max);
            textBox3.Text = index.ToString();
            int sum = gray.Sum();
            textBox4.Text = (max * 1f / sum * 1f).ToString();
        }
    }
}
