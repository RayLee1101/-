using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Blake_Neubert的數位畫框
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var bitmap = new Bitmap(pictureBox1.Image);
            var resultBitmap = new Bitmap(bitmap.Width, bitmap.Height);
            for (int i = 0; i < bitmap.Width; i++)
            {
                for (int j = 0; j < bitmap.Height; j++)
                {
                    var pixel = bitmap.GetPixel(i, j);
                    var strB = Convert.ToString(pixel.B, 2);
                    var b = strB.Substring(strB.Length - 1) == "0" ? 235 : 16;
                    var strG = Convert.ToString(pixel.G, 2);
                    var g = strG.Substring(strG.Length - 1) == "0" ? 235 : 16;
                    var strR = Convert.ToString(pixel.R, 2);
                    var r = strR.Substring(strR.Length - 1) == "0" ? 235 : 16;
                    resultBitmap.SetPixel(i, j, Color.FromArgb(r,g,b));
                }
            }

            pictureBox1.Image = resultBitmap;
        }


        private void label1_DoubleClick(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "image file(*.bmp)|*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
                haveImg();
            }
        }

        private void haveImg()
        {
            button1.Text = "Reveal The Image Behind";
            button1.Enabled = true;
            label1.Visible = false;
        }

        private void pictureBox1_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.All;
        }

        private void pictureBox1_DragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            pictureBox1.Image = Image.FromFile(files.First());
            haveImg();
        }
    }
}
