using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Q3
{
    public partial class Form1 : Form
    {
        Bitmap Bitmap;
        double length;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Bitmap bitmap = new Bitmap(pictureBox1.Size.Width, pictureBox1.Size.Height);
            Graphics graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.FromArgb(255, 47, 47, 47));
            pictureBox1.Image = bitmap;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FileStream fileStream = new FileStream(textBox1.Text, FileMode.Open);
            byte[] sampleRate = GetData(fileStream, 18, 4);
            byte[] numberOfSample = GetData(fileStream, 28, 4);
            int sample_rate = BitConverter.ToInt32(sampleRate, 0);
            int number_of_sample = BitConverter.ToInt32(numberOfSample, 0);
            Bitmap = new Bitmap(number_of_sample, pictureBox1.Height);
            Graphics graphics = Graphics.FromImage(Bitmap);
            graphics.Clear(Color.FromArgb(255, 47, 47, 47));
            byte[] data = GetData(fileStream, 0x2c, number_of_sample);
            int center = pictureBox1.Size.Height / 2;
            for (int i = 0; i < data.Length; i++)
            {
                int len = Convert.ToInt32(Math.Abs(data[i] - 0x80));
                graphics.DrawLine(Pens.DarkGreen, new Point(i, center - len), new Point(i, center + len));
            }
            pictureBox1.Image = Bitmap;
            hScrollBar1.Value = 0;
            length = (double)number_of_sample / (double)sample_rate;
            textBox2.Text = 0.ToString("0.00000");
            textBox3.Text = length.ToString("0.00000");
            fileStream.Close();
        }

        private byte[] GetData(FileStream fileStream, int start, int count)
        {
            byte[] data = new byte[count];
            fileStream.Seek(start, SeekOrigin.Begin);
            fileStream.Read(data, 0, count);
            return data;
        }

        private void hScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            pictureBox1.CreateGraphics().DrawImage(Bitmap, -hScrollBar1.Value, 0);
            double second = (length / hScrollBar1.Maximum) * hScrollBar1.Value;
            textBox2.Text = second.ToString("0.00000");
        }
    }
}
