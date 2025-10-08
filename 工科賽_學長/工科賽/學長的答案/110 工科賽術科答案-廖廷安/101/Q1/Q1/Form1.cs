using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n = Convert.ToInt32(textBox1.Text);
            int m = Convert.ToInt32(textBox2.Text);
            Graphics graphics = pictureBox1.CreateGraphics();
            graphics.TranslateTransform(pictureBox1.Size.Width / 2, pictureBox1.Size.Height / 2);
            graphics.RotateTransform(45);
            graphics.ScaleTransform(0.75f, 0.75f);
            graphics.TranslateTransform(pictureBox1.Size.Width / 2 * -1, pictureBox1.Size.Height / 2 * -1);
            graphics.Clear(Color.White);
            Pen nP = new Pen(Color.Red, 4);
            Pen mP = new Pen(Color.Blue, 4);
            for (int i = 0; i < n / 10; i++)
            {
                graphics.DrawLine(nP, new Point((i + 1) * 10, 0), new Point((i + 1) * 10, pictureBox1.Size.Height));
            }
            for (int i = 0; i < n % 10; i++)
            {
                graphics.DrawLine(nP, new Point((i + 1) * 10 + pictureBox1.Size.Width / 2, 0), new Point((i + 1) * 10 + pictureBox1.Size.Width / 2, pictureBox1.Size.Height));
            }
            for (int i = 0; i < m / 10; i++)
            {
                graphics.DrawLine(mP, new Point(0, (i + 1) * 10 + pictureBox1.Size.Height / 2), new Point(pictureBox1.Size.Width, (i + 1) * 10 + pictureBox1.Size.Height / 2));
            }
            for (int i = 0; i < m % 10; i++)
            {
                graphics.DrawLine(mP, new Point(0, (i + 1) * 10), new Point(pictureBox1.Size.Width, (i + 1) * 10));
            }
        }
    }
}
