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

namespace _98_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Bitmap bmp;
        private void button1_Click(object sender, EventArgs e)
        {
            FileStream fs = new FileStream(txtFileName.Text, FileMode.Open);
            byte[] Sample_Rate = GetData(fs, 0x18, 4);
            byte[] Bits_Per_Sample = GetData(fs, 0x22, 2);
            byte[] Number_of_Samples = GetData(fs, 0x28, 4);
            int SamepleRate = BitConverter.ToInt32(Sample_Rate, 0);
            int NumberofSamples = BitConverter.ToInt32(Number_of_Samples, 0);
            bmp = new Bitmap(NumberofSamples, p1.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.Black);
            byte[] data = GetData(fs, 0x2c, NumberofSamples);
            for (int i = 0; i < NumberofSamples; i++)
            {
                int distance = Math.Abs(data[i] - 0x80);
                g.DrawLine(Pens.DarkGreen, i, (float)Math.Abs(distance - 127.5), i, (float)Math.Abs(distance + 127.5));
            }
            p1.Image = bmp;
            scroll.Value = 0;
            scroll.Maximum = NumberofSamples;
            second = 0;
            txtSecond.Text = second.ToString("0.00000");
            howlong = NumberofSamples / SamepleRate;
            txtVoice.Text = howlong.ToString("0.00000");
            fs.Close();
        }
        double second = 0;
        double howlong = 0;
        byte[] GetData(FileStream fs, int start, int count)
        {
            byte[] arr = new byte[count];
            fs.Seek(start, SeekOrigin.Begin);
            fs.Read(arr, 0, count);
            return arr;
        }

        private void scroll_Scroll(object sender, ScrollEventArgs e)
        {
            p1.CreateGraphics().DrawImage(bmp, -scroll.Value, 0);
            second = (howlong / scroll.Maximum) * scroll.Value;
            txtSecond.Text = second.ToString("0.00000");
        }
    }
}
