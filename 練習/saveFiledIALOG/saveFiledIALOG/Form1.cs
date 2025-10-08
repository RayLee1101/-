using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace saveFiledIALOG
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            pictureBox1.Image = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            using (Graphics g = Graphics.FromImage(pictureBox1.Image))
            {
                g.Clear(Color.White);
            }
        }
        public bool down = false;
        public int last_x = 0;
        public int last_y = 0;
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            down = true;
            last_x = e.X;
            last_y = e.Y;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!down)
                return;
            using (Graphics g = Graphics.FromImage(pictureBox1.Image))
            {
                g.DrawLine(new Pen(Color.Black), last_x, last_y, e.X, e.Y);
            }
            last_x = e.X;
            last_y = e.Y;
            pictureBox1.Invalidate();
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            down = false;
            last_x = 0;
            last_y = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfg = new SaveFileDialog();
            sfg.Filter = "Png Files|*.png";
            if (sfg.ShowDialog() == DialogResult.OK)
            {
                Bitmap b = new Bitmap(pictureBox1.Image);
                b.Save(sfg.FileName);
            }
        }
    }
}
