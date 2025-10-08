using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int[,] nums = new int[,] { { 1,1,1,1,1,1,0 },
                                          { 0,1,1,0,0,0,0 },
                                          { 1,1,0,1,1,0,1 },
                                          { 1,1,1,1,0,0,1 },
                                          { 0,1,1,0,0,1,1 },
                                          { 1,0,1,1,0,1,1 },
                                          { 0,0,1,1,1,1,1 },
                                          { 1,1,1,0,0,0,0 },
                                          { 1,1,1,1,1,1,1 },
                                          { 1,1,1,0,0,1,1 },};
        public int[] ints = new int[7];
        private void button1_Click(object sender, EventArgs eaa)
        {
            Random rand = new Random();
            for (int i = 0; i < 7; i++)
            {
                ints[i] = rand.Next(2);
            }
            draw();
            check();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            check();
        }

        public void check()
        {
            string text = "非數字";
            for (int i = 0; i < 10; i++)
            {
                bool state = true;
                for (int j = 0; j < 7; j++)
                {
                    if (ints[j] != nums[i, j])
                        state = false;
                }
                if (state)
                    text = i.ToString("00");
            }
            textBox1.Text = text;
        }
        public void draw()
        {
            PictureBox[] pictureBox = new PictureBox[] { a, b, c, d, e, f, g };
            for (int i = 0; i < 7; i++)
            {
                Graphics g = pictureBox[i].CreateGraphics();
                g.Clear(Color.White);
                if (ints[i] == 1)
                {
                    g.Clear(Color.Black);
                }
            }
        }

        private void a_Click(object sender, EventArgs e)
        {
            ints[0] = (ints[0] == 1) ? 0: 1;
            draw();
        }

        private void b_Click(object sender, EventArgs e)
        {
            ints[1] = (ints[1] == 1) ? 0 : 1;
            draw();
        }

        private void c_Click(object sender, EventArgs e)
        {
            ints[2] = (ints[2] == 1) ? 0 : 1;
            draw();
        }

        private void d_Click(object sender, EventArgs e)
        {
            ints[3] = (ints[3] == 1) ? 0 : 1;
            draw();
        }

        private void e_Click(object sender, EventArgs e)
        {
            ints[4] = (ints[4] == 1) ? 0 : 1;
            draw();
        }

        private void f_Click(object sender, EventArgs e)
        {
            ints[5] = (ints[5] == 1) ? 0 : 1;
            draw();
        }

        private void g_Click(object sender, EventArgs e)
        {
            ints[6] = (ints[6] == 1) ? 0 : 1;
            draw();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
