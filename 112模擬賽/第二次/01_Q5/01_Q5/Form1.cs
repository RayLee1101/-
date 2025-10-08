using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01_Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public Color[] color = new Color[] { Color.Red, Color.Red, Color.Red, Color.Red, Color.Red, Color.Red, Color.Red, Color.Red, };
        private async void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    g.FillRectangle(new SolidBrush(Color.DarkBlue), j * 100, i * 100, 100, 100);
                }
            }
            Pen pen = new Pen(Color.Black);
            for(int i = 1; i < 5; i++)
            {
                g.DrawLine(pen, i * 100, 0, i * 100, 400);
                g.DrawLine(pen, 0, i * 100, 400, i * 100);
            }
        }

        public void drawline()
        {
            Graphics g = pictureBox1.CreateGraphics();
            Pen pen = new Pen(Color.Black);
            for (int i = 1; i < 5; i++)
            {
                g.DrawLine(pen, i * 100, 0, i * 100, 400);
                g.DrawLine(pen, 0, i * 100, 400, i * 100);
            }
        }
        Timer timer;
        public int num = 5;
        public bool click = false;
        private void button1_Click(object sender, EventArgs e)
        {
            num = 5;
            agree = 0;
            start();
            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += countdown;
            timer.Start();
        }
        public void countdown(object sender, EventArgs e)
        {
            if(num >= 0)
            {
                button1.Text = $"遊戲開始\n倒數({num--}秒)";
            }
            else
            {
                timer.Stop();
                count(sender,e);
                click = true;
            }
        }
        public void count(object sender, EventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    g.FillRectangle(new SolidBrush(Color.DarkBlue), j * 100, i * 100, 100, 100);
                }
            }
            Pen pen = new Pen(Color.Black);
            for (int i = 1; i < 5; i++)
            {
                g.DrawLine(pen, i * 100, 0, i * 100, 400);
                g.DrawLine(pen, 0, i * 100, 400, i * 100);
            }
            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += (s, ev) => {
                button1.Text = $"遊戲計時\n({++num}秒)";
            };
            timer.Start();
        }


        public List<List<Color>> colors = new List<List<Color>>();
        Random rand = new Random();
        public void start()
        {
            colors.Clear();
            for(int i = 0; i < 4; i++)
            {
                List<Color> list = new List<Color>();
                for(int j = 0; j < 4; j++)
                {
                    list.Add(Color.White);
                }
                colors.Add(list);
            }
            Color[] c = new Color[]{ Color.Orange, Color.Red, Color.WhiteSmoke, Color.Blue, Color.Green, Color.Purple,Color.Yellow, Color.Black };
            foreach(Color color in c)
            {
                for(int i = 0; i < 2; i++)
                {
                    int x = 0, y = 0;
                    do
                    {
                        x = rand.Next(0, 4);
                        y = rand.Next(0, 4);
                    } while (colors[x][y] != Color.White);
                    colors[x][y] = color;
                }
            }
            Graphics g = pictureBox1.CreateGraphics();
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    g.FillRectangle(new SolidBrush(colors[j][i]), j * 100, i * 100, 100, 100);
                }
            }
            drawline();
        }
        Queue<Color> q = new Queue<Color> ();
        int last_x = 0; int last_y = 0;
        Timer timer2;
        public int agree = 0;
        private async void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics ();
            int j = e.X / 100;
            int i = e.Y / 100;
            g.FillRectangle(new SolidBrush(colors[j][i]), j * 100, i * 100, 100, 100);
            await Task.Delay (500);
            q.Enqueue(colors[j][i]);
            if(q.Count == 2)
            {
                Color c1 = q.Dequeue();
                Color c2 = q.Dequeue();
                if(c1 != c2)
                {
                    g.FillRectangle(new SolidBrush(Color.DarkBlue), last_x * 100, last_y * 100, 100, 100);
                    g.FillRectangle(new SolidBrush(Color.DarkBlue), j * 100, i * 100, 100, 100);
                }
                else
                {
                    agree += 2;
                    if(agree == 16)
                    {
                        timer.Stop();
                        MessageBox.Show($"恭喜通關，使用秒數為{num}秒");
                        button1.Text = "開始遊戲";
                        for (i = 0; i < 4; i++)
                        {
                            for (j = 0; j < 4; j++)
                            {
                                g.FillRectangle(new SolidBrush(Color.DarkBlue), j * 100, i * 100, 100, 100);
                            }
                        }
                    }
                }

            }
            drawline();
            last_x = j; last_y = i;
        }
    }
}
