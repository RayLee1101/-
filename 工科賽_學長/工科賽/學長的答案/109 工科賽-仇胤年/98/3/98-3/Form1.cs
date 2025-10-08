using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _98_3
{
    public partial class Form1 : Form
    {
        byte[] data;
        float t = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            String filepath = textBox1.Text;
            if (!File.Exists(filepath))
            {
                MessageBox.Show("找不到檔案");
                return;
            }
            data = File.ReadAllBytes(filepath);
            string h = System.Text.UTF8Encoding.UTF8.GetString(splic(data,0,3));
            string h2 = System.Text.UTF8Encoding.UTF8.GetString(splic(data, 0x08, 0x0E));
            byte[] af = splic(data, 0x14, 0x15);
            byte[] nc = splic(data, 0x16, 0x17);
            int sr = BitConverter.ToInt32(splic(data, 0x18, 0x1B), 0);
            byte[] bps = splic(data, 0x22, 0x23);
            string h3 = System.Text.UTF8Encoding.UTF8.GetString(splic(data, 0x24, 0x27));
            int nos = BitConverter.ToInt32(splic(data, 0x28, 0x2B), 0);

            textBox3.Text = (nos/(float)sr)+"";
            t = (nos / (float)sr);
            byte[] sound = splic(data,0x2C,data.Length-1);
            int l = sound.Length;
            Bitmap p = new Bitmap(l, 256);
            pictureBox1.Size = new Size(l,256);
            Pen pen = new Pen(Color.Green);
            Graphics g = Graphics.FromImage(p);
            g.DrawLine(pen,0,128,l,128);
            for (int i=0;i<=sound.Length-1;i++)
            {
                int v = Math.Abs(sound[i] - 0x80);
                g.DrawLine(pen, i, v+128, i, -v+128);
            }
            pictureBox1.Image = p;
            hScrollBar1.Maximum = l;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        public byte[] splic(byte[] data,int start,int end)
        {
            return data.Skip(start).Take(end-start+1).ToArray();
        }

        private void hScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            pictureBox1.Location = new Point(-e.NewValue,pictureBox1.Location.Y);
            textBox2.Text = (t * e.NewValue / hScrollBar1.Maximum)+"";
        }
    }
}
