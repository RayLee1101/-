using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q6
{
    public partial class Form1 : Form
    {
        Bitmap bitmap;

        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_DoubleClick(object sender, EventArgs e)
        {
            SelectImage();
        }

        private void SelectImage()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                bitmap = (Bitmap)Image.FromFile(dialog.FileName);
                button1.Text = "Reveal The Image Behind";
                Draw();
            }
        }

        private void Draw()
        {
            Bitmap b = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            Graphics graphics = Graphics.FromImage(b);
            graphics.Clear(System.Drawing.SystemColors.ActiveCaptionText);
            Pen pen = new Pen(Color.Gray, 4);
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
            graphics.DrawRectangle(pen, 10, 10, pictureBox1.Width - 20, pictureBox1.Height - 20);
            if (bitmap == null)
            {
                graphics.DrawString("Drag or Double Click to Select an Image", new Font("微軟正黑體", 18), Brushes.Gray, b.Width / 5, b.Height / 2);
            }
            else
            {
                graphics.DrawImage(bitmap, b.Width / 2 - bitmap.Width / 2, b.Height / 2 - bitmap.Height / 2);
            }
            pictureBox1.Image = b;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Draw();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Bitmap b = new Bitmap(bitmap.Width, bitmap.Height);
            for (int i = 0; i < bitmap.Width; i++)
            {
                for (int j = 0; j < bitmap.Height; j++)
                {
                    Color color = bitmap.GetPixel(i, j);
                    string strB = Convert.ToString(color.B, 2);
                    int bb = strB.Substring(strB.Length - 1) == "0" ? 235 : 16;
                    string strG = Convert.ToString(color.G, 2);
                    int gg = strG.Substring(strG.Length - 1) == "0" ? 235 : 16; 
                    string strR = Convert.ToString(color.R, 2);
                    int rr = strR.Substring(strR.Length - 1) == "0" ? 235 : 16;
                    b.SetPixel(i, j, Color.FromArgb(255, rr, gg, bb));
                }
            }
            bitmap = b;
            Draw();
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.All;
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            string[] filePaths = (string[])e.Data.GetData(DataFormats.FileDrop);
            bitmap = (Bitmap)Image.FromFile(filePaths[0]);
            Draw();
        }
    }
}
