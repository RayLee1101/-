using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 灰階影像直方圖
{
    public partial class Form1 : Form
    {
        private int[] grayCount = new int[256];

        public Form1()
        {
            InitializeComponent();
        }

        private void 開啓彩色影像檔OpenColorImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "png file(*.png)|*.png|jpg file(*.jpeg)|*.jpeg";
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                var image = Image.FromFile(openFileDialog.FileName);
                picBox1.Image = image;
            }
        }

        private void 結束離開ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void 彩色影像轉灰階影像ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            var image = picBox1.Image;
            if(image == null)
            {
                MessageBox.Show("Please select a image first.", this.Text);
                return;
            }

            for (int i = 0; i < grayCount.Length; i++)
            {
                grayCount[i] = 0;
            }
            
            var bitmap = new Bitmap(image);
            var grayBitmap = new Bitmap(bitmap.Width, bitmap.Height);
            for (int i = 0; i < bitmap.Width; i++)
            {
                for (int j = 0; j < bitmap.Height; j++)
                {
                    var pixel = bitmap.GetPixel(i, j);
                    var gray = Convert.ToInt32(0.3 * pixel.R + 0.59 * pixel.G + 0.11 * pixel.B);
                    var grayColor = Color.FromArgb(gray, gray, gray);
                    grayCount[gray]++;
                    grayBitmap.SetPixel(i, j, grayColor);
                }
            }

            picBox2.Image = grayBitmap;
        }

        private void 求最小灰階和最大灰階ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var dataList = grayCount.ToList().Where(x => x != 0);

            var min = dataList.First();
            var minIndex = grayCount.ToList().IndexOf(min);
            textBox1.Text = minIndex.ToString();

            var max = dataList.Last();
            var maxIndex = grayCount.ToList().IndexOf(max);
            textBox2.Text = maxIndex.ToString();
        }

        private void 求出現最多之灰階和此機率ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var max = grayCount.ToList().Max();
            var maxIndex = grayCount.ToList().LastIndexOf(max);
            textBox3.Text = maxIndex.ToString();

            double chance = (double)max / (double)grayCount.ToList().Sum();
            textBox4.Text = chance.ToString();
        }

        private void 劃出灰階影像直方圖ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            chart.ChartAreas[0].AxisX.Minimum = 0;
            chart.Series[0].Points.Clear();
            for (int i = 0; i < grayCount.Count(); i++)
            {
                chart.Series[0].Points.AddXY(i, grayCount[i]);
            }
        }
    }
}
