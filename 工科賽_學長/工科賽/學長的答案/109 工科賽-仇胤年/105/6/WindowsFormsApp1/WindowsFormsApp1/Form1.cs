using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Bitmap img;
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog of = new OpenFileDialog();
            of.ShowDialog();
            img = new Bitmap(of.FileName);
            button1.Hide();
            button2.Enabled = true;
            button2.Text = "Reveal The Image Behind";
            pictureBox1.Image = img;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Bitmap img2 = new Bitmap(img.Width,img.Height);
            for(int x = 0; x <= img.Width - 1; x++)
            {
                for(int y = 0; y <= img.Height - 1; y++)
                {
                    Color c = img.GetPixel(x,y);
                    c = Color.FromArgb(color(c.R), color(c.G), color(c.B));
                    img2.SetPixel(x,y,c);
                }
            }
            pictureBox1.Image = img2;
            List<int> a = new List<int>();
            a.Where(x => x == 1).ToList();
        }

        public int color(int c)
        {
            string a = Convert.ToString(c,2);
            if (a.EndsWith("1"))
            {
                return 16;
            }
            else
            {
                return 235;
            }
        }
    }
}
