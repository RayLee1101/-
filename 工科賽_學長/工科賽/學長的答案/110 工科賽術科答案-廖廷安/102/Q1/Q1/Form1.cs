using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q1
{
    public partial class Form1 : Form
    {
        int[,] startInput =
        {
            {55, 35, 28 },
            {52, 43, 38 },
            {26, 65, 46 }
        };
        int[,] startMask =
        {
            {1,2,4 },
            {8,0,16 },
            {32,64,128 }
        };
        TextBox[,] Inputs, Masks;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Inputs = new TextBox[6, 6];
            Masks = new TextBox[3, 3];
            int d = 2;
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    int text = Math.Abs(d - i) < 2 && Math.Abs(d - j) < 2 ? startInput[i - 1, j - 1] : 100;
                    TextBox textBox = new TextBox()
                    {
                        TextAlign = HorizontalAlignment.Center,
                        Multiline = true,
                        Height = flowLayoutPanel1.Size.Height / 6 - 4,
                        Width = flowLayoutPanel1.Size.Width / 6 - 4,
                        Text = text.ToString(),
                        Margin = new Padding(2)
                    };
                    Inputs[i, j] = textBox;
                    flowLayoutPanel1.Controls.Add(textBox);
                }
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int text = startMask[i, j];
                    TextBox textBox = new TextBox()
                    {
                        TextAlign = HorizontalAlignment.Center,
                        Multiline = true,
                        Height = flowLayoutPanel2.Size.Height / 3 - 4,
                        Width = flowLayoutPanel2.Size.Width / 3 - 4,
                        Text = text.ToString(),
                        Margin = new Padding(2)
                    };
                    Masks[i, j] = textBox;
                    flowLayoutPanel2.Controls.Add(textBox);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    int a = Convert.ToInt32(Inputs[i, j].Text);
                    if (a < 0)
                    {
                        textBox3.Text = "資料輸入錯誤";
                        return;
                    }
                }
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int a = Convert.ToInt32(Masks[i, j].Text);
                    while (a > 2)
                    {
                        a /= 2;
                    }
                    if (a % 2 != 0 && a != 1)
                    {
                        textBox3.Text = "權重遮罩輸入錯誤";
                        return;
                    }

                }
            }

            Point start = new Point(Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text));
            List<int> data = new List<int>();
            for (int i = start.Y; i < start.Y + 3; i++)
            {
                for (int j = start.X; j < start.X + 3; j++)
                {
                    if (i == start.Y + 1 && j == start.X + 1)
                    {
                        continue;
                    }
                    int a = (Convert.ToInt32(Inputs[i, j].Text) - Convert.ToInt32(Inputs[start.Y + 1, start.X + 1].Text));
                    a = a >= 0 ? 1 : 0;
                    a *= Convert.ToInt32(Masks[i - start.Y, j - start.X].Text);
                    data.Add(a);
                }
            }
            textBox3.Text = data.Sum().ToString();
        }
    }
}
