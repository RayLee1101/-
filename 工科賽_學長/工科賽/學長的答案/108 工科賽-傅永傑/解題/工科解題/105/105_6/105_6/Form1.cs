using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _105_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Bitmap bmp;
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Pen pen = new Pen(Color.Black, 4);
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            e.Graphics.DrawRectangle(pen, pictureBox1.DisplayRectangle);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button1.Text = "What song is he singing?";
            button1.Enabled = false;
            
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.All;
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            string[] filePaths = (string[])e.Data.GetData(DataFormats.FileDrop);
            bmp = new Bitmap(filePaths[0]);
            pictureBox1.Image = bmp;
            button1.Text = "Reveal The Image Behind";
            button1.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Bitmap newbmp = new Bitmap(bmp);
            for(int i = 0;i<bmp.Width;i++)
            {
                for(int j = 0;j<bmp.Height;j++)
                {
                    Color color = bmp.GetPixel(i, j);
                    newbmp.SetPixel(i, j, Color.FromArgb(ccc(color.R), ccc(color.G), ccc(color.B)));
                }
            }
            pictureBox1.Image = newbmp;
        }
        int ccc(int x)
        {
            return x % 2 == 1 ? 16 : 235;
        }
    }
}
