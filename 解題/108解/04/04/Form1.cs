using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen pen = new Pen(Color.Black);
            for(int i = 0; i <= 10; i++)
            {
                g.DrawLine(pen, i*45 + 15, 15, i*45 + 15, 451 + 15);
            }
            for (int i = 0; i <= 10; i++)
            {
                g.DrawLine(pen, 15, i * 45 + 15, 451 + 15, i * 45 + 15);
            }
        }

        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.FillEllipse(new SolidBrush(Color.Black), 0, 0, 20, 20);
        }
        private void pictureBox3_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.DrawEllipse(new Pen(Color.Blue,2),0,0, 20, 20);
        }
        private void pictureBox4_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.DrawRectangle(new Pen(Color.Red,2), 0, 0, 25, 25);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            int[,,] data = new int[11, 11, 2];
            Random rand = new Random();
            int num = 0;
            int i = rand.Next(11);
            int j = rand.Next(11);
            g.DrawEllipse(new Pen(Color.Blue, 2), i * 45 + 5, j * 45 + 5, 20, 20);
            data[i, j, 0] = 1;
            data[i, j, 1] = -1;
            int k, l;
            do
            {
                k = rand.Next(11);
                l = rand.Next(11);
            } while (k == i && l == j);
            data[k, l, 0] = 3;

            g.DrawRectangle(new Pen(Color.Red, 2), k * 45 + 5, l * 45 + 5, 20, 20);
            while (num < 32)
            {
                int m = rand.Next(11);
                int n = rand.Next(11);
                if (data[m, n, 0] == 0)
                {
                    data[m, n, 0] = 2;
                    g.FillEllipse(new SolidBrush(Color.Black), m * 45 + 5, n * 45 + 5, 20, 20);
                    num++;
                }
            }
            label5.Text = "規劃路線失敗";
            bool state = true;
            bool result = false;
            while(state && !result)
            {
                state = false;
                for(int m = 0; m < 11; m++)
                {
                    for (int n = 0; n < 11; n++)
                    {
                        if (data[m, n, 0] == 1)
                        {
                            if (m < 10)
                            {
                                if (data[m + 1, n, 0] == 0)
                                {
                                    data[m + 1, n, 0] = 1;
                                    data[m + 1, n, 1] = 0;
                                    state = true;
                                }
                                if (data[m + 1, n, 0] == 3)
                                {
                                    data[m + 1, n, 1] = 0;
                                    result = true;
                                }
                            }
                            if (n < 10)
                            {
                                if (data[m, n + 1, 0] == 0)
                                {
                                    data[m, n + 1, 0] = 1;
                                    data[m, n + 1, 1] = 1;
                                    state = true;
                                }
                                if (data[m, n + 1, 0] == 3)
                                {
                                    data[m, n + 1, 1] = 1;
                                    result = true;
                                }
                            }
                            if (m > 0)
                            {
                                if (data[m - 1, n, 0] == 0)
                                {
                                    data[m - 1, n, 0] = 1;
                                    data[m - 1, n, 1] = 2;
                                    state = true;
                                }
                                if (data[m - 1, n, 0] == 3)
                                {
                                    data[m - 1, n, 1] = 2;
                                    result = true;
                                }
                            }
                            if (n > 0)
                            {
                                if (data[m, n - 1, 0] == 0)
                                {
                                    data[m, n - 1, 0] = 1;
                                    data[m, n - 1, 1] = 3;
                                    state = true;
                                }
                                if (data[m, n - 1, 0] == 3)
                                {
                                    data[m, n - 1, 1] = 3;
                                    result = true;
                                }
                            }
                        }   
                    }
                }
            }
            if(result)
            {
                label5.Text = "規劃路徑成功";
                while (data[k, l, 1] !=  -1)
                {
                    if (data[k, l, 1] == 0)
                    {
                        g.DrawLine(new Pen(Color.Blue, 2), k * 45 + 15, l * 45 + 15, (k - 1) * 45 + 15, l * 45 + 15);
                        k--;
                    }
                    if (data[k, l, 1] == 1)
                    {
                        g.DrawLine(new Pen(Color.Blue, 2), k * 45 + 15, l * 45 + 15, k * 45 + 15, (l - 1) * 45 + 15);
                        l--;
                    }
                    if (data[k, l, 1] == 2)
                    {
                        g.DrawLine(new Pen(Color.Blue, 2), k * 45 + 15, l * 45 + 15, (k + 1) * 45 + 15, l * 45 + 15);
                        k++;
                    }
                    if (data[k, l, 1] == 3)
                    {
                        g.DrawLine(new Pen(Color.Blue, 2), k * 45 + 15, l * 45 + 15, k * 45 + 15, (l + 1) * 45 + 15); l++;
                        l--;
                    }
                }
            }

        }
    }
}
