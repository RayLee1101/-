using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace 紅綠燈交通號志控制
{
    public partial class Form1 : Form
    {
        private int index = 0;
        private int[,] table1 = new int[,]
        {
            {
                1,0,0
            },
            {
                1,0,0
            },
            {
                1,0,0
            },
            {
                0,0,1
            },
            {
                0,1,0
            },
            {
                1,0,0
            },
        };
        private int[,] table2 = new int[,]
        {
            {
                0,0,1
            },
            {
                0,1,0
            },
            {
                1,0,0
            },
            {
                1,0,0
            },
            {
                1,0,0
            },
            {
                1,0,0
            },
        };
        private PictureBox[] control1;
        private PictureBox[] control2;


        public Form1()
        {
            InitializeComponent();
        }

        private void hideControl()
        {
            foreach (Control control in Controls)
            {
                if (control is PictureBox)
                {
                    control.Visible = false;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            hideControl();
            control1 = new PictureBox[] { r1, a1, g1 };
            control2 = new PictureBox[] { r2, a2, g2 };

            new Thread(() =>
            {
                Thread.Sleep(200);
                draw();
            }).Start();
        }

        private void drawCircle(PictureBox pic, Brush color)
        {
            var bitmap = new Bitmap(pic.Width, pic.Height);
            var graphic = Graphics.FromImage(bitmap);
            graphic.FillEllipse(color, Rectangle.FromLTRB(2, 2, pic.Width - 2, pic.Height - 2));
            graphic.DrawEllipse(new Pen(Color.Black, 2), Rectangle.FromLTRB(0, 0, pic.Width, pic.Height));
            graphic.Save();
            pic.Image = bitmap;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            hideControl();
            index = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            index = 0;
            for (int i = 0; i < 3; i++)
            {
                control1[i].Visible = table1[index, i] == 1;
                control2[i].Visible = table2[index, i] == 1;
            }
            draw();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            index++;
            if(index > 5)
            {
                index = 0;
            }

            for (int i = 0; i < 3; i++)
            {
                control1[i].Visible = table1[index, i] == 1;
                control2[i].Visible = table2[index, i] == 1;
            }
        }

        private void draw()
        {
            drawCircle(r1, Brushes.Red);
            drawCircle(r2, Brushes.Red);

            drawCircle(a1, Brushes.Yellow);
            drawCircle(a2, Brushes.Yellow);

            drawCircle(g1, Brushes.LightGreen);
            drawCircle(g2, Brushes.LightGreen);
        }
    }
}
