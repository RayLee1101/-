using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Application;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01_Q3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                string path = ofd.FileName;
                Bitmap b = new Bitmap(path, true);
                //Bitmap bitmap = new Bitmap(b, pictureBox1.Width,pictureBox1.Height);
                pictureBox1.Image= b;
                b.Dispose();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Bitmap b = new Bitmap(pictureBox1.Image);
            string str = "";
            foreach (char c in textBox1.Text)
            {
                string s = Convert.ToString(Convert.ToInt32(c), 2).PadLeft(8, '0');
                List<char> chr = new List<char>();
                for (int i = s.Length - 1; i >= 0; i--)
                    chr.Add(s[i]);
                str += string.Join("", chr);
            }
            str += "00000000";
            for (int i = 0; i < str.Length; i++)
            {
                int j = i / 3;
                Color c = b.GetPixel(j % b.Width, j / b.Width);
                switch (i % 3)
                {
                    case 0:
                        if (str[i] == '1' && c.R % 2 == 0)
                            b.SetPixel(j % b.Width, j / b.Width, Color.FromArgb(c.R + 1, c.G, c.B));
                        else if (str[i] == '0' && c.R % 2 == 1)
                            b.SetPixel(j % b.Width, j / b.Width, Color.FromArgb(c.R - 1, c.G, c.B));
                        break;
                    case 1:
                        if (str[i] == '1' && c.G % 2 == 0)
                            b.SetPixel(j % b.Width, j / b.Width, Color.FromArgb(c.R, c.G + 1, c.B));
                        else if (str[i] == '0' && c.G % 2 == 1)
                            b.SetPixel(j % b.Width, j / b.Width, Color.FromArgb(c.R, c.G - 1, c.B));
                        break;
                    case 2:
                        if (str[i] == '1' && c.B % 2 == 0)
                            b.SetPixel(j % b.Width, j / b.Width, Color.FromArgb(c.R, c.G, c.B + 1));
                        else if (str[i] == '0' && c.B % 2 == 1)
                            b.SetPixel(j % b.Width, j / b.Width, Color.FromArgb(c.R, c.G, c.B - 1));
                        break;
                }
            }
            string res = "";
            for (int j = 0; j < b.Width; j++)
            {
                res += (b.GetPixel(j, 0).R + "," + b.GetPixel(j, 0).G + "," + b.GetPixel(j, 0).B + "; ");
            }
            textBox1.Text = "";
            b.Save("save.jpg");
            b.Dispose();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Bitmap b = new Bitmap(pictureBox1.Image);
            textBox1.Text = "";
            List<int> color = new List<int>();
            for (int i = 0; i < b.Height * b.Width * 3; i += 8)
            {
                int n = 0;
                for (int j = 0; j < 8; j++)
                {
                    Color c = b.GetPixel(((i + j) / 3) % b.Width, ((i + j) / 3) / b.Width);
                    switch ((i + j) % 3)
                    {
                        case 0:
                            n += (int)(Math.Pow(2, j) * (c.R % 2));
                            break;
                        case 1:
                            n += (int)(Math.Pow(2, j) * (c.G % 2));
                            break;
                        case 2:
                            n += (int)(Math.Pow(2, j) * (c.B % 2));
                            break;
                    }
                }
                if (n == 0)
                    break;
                textBox1.Text += Convert.ToChar(n).ToString();
            }
            b.Dispose();
        }
    }
}
