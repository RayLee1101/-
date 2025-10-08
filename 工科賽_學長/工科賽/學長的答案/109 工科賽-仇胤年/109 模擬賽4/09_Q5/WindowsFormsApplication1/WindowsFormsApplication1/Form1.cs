using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        static Bitmap img;

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.ShowDialog();
            string file = open.FileName;
            img = (Bitmap)Bitmap.FromFile(file);
            pictureBox1.Image = img;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;
            string data = "";
            for (int i = 0; i <= text.Length - 1; i++)
            {
                int c = (int)text[i];
                string a = "00000000"+Convert.ToString(c,2);
                a = a.Substring(a.Length-8);
                data += a;
            }
            int w = img.Width;
            int h = img.Height;
            int index = 0;
            Bitmap img2 = (Bitmap)img.Clone();
            for (int y = 0; y <= h - 1; y++)
            {
                for (int x = 0; x <= w - 1; x++)
                {
                    if (index < data.Length)
                    {
                        Color c = img2.GetPixel(x, y);
                        string r = "00000000" + Convert.ToString(c.R, 2);
                        r = r.Substring(r.Length - 8);
                        string g = "00000000" + Convert.ToString(c.G, 2);
                        g = g.Substring(g.Length - 8);
                        r = r.Substring(0, 7) + "1";
                        char d = data[index];
                        g = g.Substring(0, 7) + d;
                        int ri = Convert.ToInt32(r, 2);
                        int gi = Convert.ToInt32(g, 2);
                        c = Color.FromArgb(ri, gi, c.B);
                        img2.SetPixel(x, y, c);
                    }
                    else
                    {
                        Color c = img2.GetPixel(x, y);
                        string r = "00000000" + Convert.ToString(c.R, 2);
                        r = r.Substring(r.Length - 8);
                        r = r.Substring(0, 7) + "0";
                        int ri = Convert.ToInt32(r,2);
                        c = Color.FromArgb(ri,c.G,c.B);
                        img2.SetPixel(x, y, c);
                        SaveFileDialog s = new SaveFileDialog();
                        s.ShowDialog();
                        img2.Save(s.FileName);
                        return;
                    }
                    index++;
                }
            }
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string data = "";
            int w = img.Width;
            int h = img.Height;
            string o = "";
            for (int y = 0; y <= h - 1; y++)
            {
                for (int x = 0; x <= w - 1; x++)
                {
                    Color c = img.GetPixel(x, y);
                    string r = Convert.ToString(c.R, 2);
                    string g = Convert.ToString(c.G, 2);
                    if (r.EndsWith("1"))
                    {
                        data += g.Last();
                    }
                    else
                    {
                        string l = "";
                        for (int i = 0; i <= data.Length - 1; i++)
                        {
                            if(i % 8 == 0 && l != ""){
                                o += (char)Convert.ToInt32(l, 2);
                                l = "";
                            }
                            l += data[i];

                        }
                        o += (char)Convert.ToInt32(l, 2);
                        textBox2.Text = o;
                        return;
                    }
                }
            }
            
        }
    }
}
