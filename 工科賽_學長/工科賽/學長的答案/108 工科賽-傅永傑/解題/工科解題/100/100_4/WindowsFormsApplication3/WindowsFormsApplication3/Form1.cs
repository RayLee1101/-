using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        long[] log = new long[256];
        private void 開啟彩色影像檔OpenColorImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ofd1.ShowDialog();
        }

        private void ofd1_FileOk(object sender, CancelEventArgs e)
        {
            for (int i = 0; i < 256; i++)
            {
                log[i] = 0;
            }
            pictureBox1.ImageLocation = ofd1.FileName;
            pictureBox2.ImageLocation = "";
            chart1.DataSource = null;
        }

        private void 彩色影像轉灰階影像ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Bitmap bmp = (Bitmap)pictureBox1.Image;
            Bitmap newbmp = new Bitmap(bmp.Width,bmp.Height);

            for (int i = 0; i < bmp.Width - 1; i++)
            {
                for (int j = 0; j < bmp.Height - 1; j++)
                {
                    Color c = C2G(bmp.GetPixel(i,j));
                    log[c.R] += 1;
                    newbmp.SetPixel(i,j,c);
                }
            }
            pictureBox2.Image = newbmp;
        }
        private Color C2G(Color c)
        {
            int gray = (int)Math.Floor( (0.3 * c.R) + (0.59 * c.G) + (0.11 * c.B));
            return Color.FromArgb(gray,gray,gray);
        }

        private void 劃出灰階影像直方圖ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            chart1.Series.Clear();
            chart1.Series.Add("data");
            chart1.Series["data"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;

            chart1.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chart1.ChartAreas[0].AxisY.MajorGrid.Enabled = false;
            chart1.ChartAreas[0].AxisX.MinorGrid.Enabled = false;
            chart1.ChartAreas[0].AxisY.MinorGrid.Enabled = false;

            for (int i = 0; i < 256; i++)
            {
                chart1.Series["data"].Points.Add(log[i]);
            }
        }

        private void 求最小灰階和最大灰階ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 256; i++)
            {
                if (log[i] != 0) 
                {
                    txtmin.Text = i.ToString();
                    break;
                }
            }
            for (int i = 255; i >= 0; i--)
            {
                if (log[i] != 0)
                {
                    txtmax.Text = i.ToString();
                    break;
                }
            }

        }

        private void 球出現最多隻灰接和此機率ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtview.Text = Array.IndexOf(log,log.Max()).ToString();
            txtc.Text = ((double)log.Max() / log.Sum()).ToString();
        }

        private void 結束離開ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
