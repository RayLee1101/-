using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Imaging;

namespace _09_Q4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Bitmap bmp;
        private void 圖檔ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                bmp = new Bitmap(ofd.FileName);
                pictureBox1.Image = bmp;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.Enabled = checkBox1.Checked;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtPassword.Enabled = checkBox1.Checked;
        }

        private void 文字檔ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                StreamReader sr = new StreamReader(ofd.FileName, Encoding.Default);
                textBox1.Text = sr.ReadToEnd();
            }
        }

        private void 文字檔ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.FileName = "input.txt";
            sfd.Filter = "txt|*.txt";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StreamWriter sw = new StreamWriter(sfd.FileName);
                sw.WriteLine("OK");
                sw.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string data = textBox1.Text;
            int y = 0;
            for (int i = 0; i < data.Length; i++)
            {
                string num = Convert.ToString(data[i], 2).PadLeft(18, '0');
                for (int j = 0; j < 6; j++)
                {
                    Color color = bmp.GetPixel(j, i);
                    bmp.SetPixel(j, i, Color.FromArgb(convert(color.R, num[j * 3].ToString()), convert(color.G, num[j * 3 + 1].ToString()), convert(color.B, num[j * 3 + 2].ToString())));
                }
                y += 1;
            }
            data = "000000000000000000";
            for (int j = 0; j < 6; j++)
            {
                Color color = bmp.GetPixel(j, textBox1.Text.Length);
                bmp.SetPixel(j, textBox1.Text.Length, Color.FromArgb(convert(color.R, data[j * 3].ToString()), convert(color.G, data[j * 3 + 1].ToString()), convert(color.B, data[j * 3 + 2].ToString())));
            }
            pictureBox1.Image = bmp;
        }

        int convert(int rgb, string word)
        {
            string bin = Convert.ToString(rgb, 2).PadLeft(8, '0');
            bin = bin.Substring(0, bin.Length - 1) + word;
            return Convert.ToInt32(bin, 2);
        }

        string convert2(int rgb)
        {
            string bin = Convert.ToString(rgb, 2).PadLeft(8, '0');
            return bin.Substring(bin.Length - 1, 1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string word = "";
            textBox1.Text = "";
            for(int i = 0;i<bmp.Height;i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    Color color = bmp.GetPixel(j, i);
                    word += convert2(color.R);
                    word += convert2(color.G);
                    word += convert2(color.B);
                }
                if (word.Length == 18)
                {
                    if (word == "000000000000000000")
                        break;
                    word = word.Substring(2, 16);
                    int val = Convert.ToInt32(word, 2);
                    textBox1.Text += Convert.ToChar(val).ToString();
                    word = "";
                }
            }
        }

        private void 圖檔ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.FileName = "image.png";
            sfd.Filter = "png|*.png|bmp|*.bmp";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                
                string s = Path.GetExtension(sfd.FileName);
                switch (s.ToLower())
                {
                    case ".png":
                        pictureBox1.Image.Save(sfd.FileName, ImageFormat.Png);
                        break;
                    case ".bmp":
                        pictureBox1.Image.Save(sfd.FileName, ImageFormat.Bmp);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
