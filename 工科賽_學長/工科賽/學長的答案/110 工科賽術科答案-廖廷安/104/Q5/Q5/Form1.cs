using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q5
{
    public partial class Form1 : Form
    {
        TextBox[,] Inputs, Kernel, Outputs;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Inputs = new TextBox[7, 7];
            Kernel = new TextBox[3, 3];
            Outputs = new TextBox[7, 7];
            int center = 3;
            int a = 1;
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    int text = Math.Abs(j - center) < 2 && Math.Abs(i - center) < 2 ? a++ : 0;
                    Color font = Math.Abs(j - center) < 2 && Math.Abs(i - center) < 2 ? Color.Red : Color.Black;
                    Color back = Math.Abs(j - center) < 2 && Math.Abs(i - center) < 2 ? Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255))))) : Color.White;
                    TextBox textBox = new TextBox()
                    {
                        Text = text.ToString(),
                        TextAlign = HorizontalAlignment.Center,
                        ForeColor = font,
                        BackColor = back,
                        Width = flowLayoutPanel1.Size.Width / 7 - 4,
                        Height = flowLayoutPanel1.Size.Height / 7 - 4,
                        Margin = new Padding(2),
                        Multiline = true
                    };
                    Inputs[i, j] = textBox;
                    flowLayoutPanel1.Controls.Add(textBox);
                }
            }
            center = 1;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int text = (i - 1) * (2 - Math.Abs(1 - j));
                    Color font = Math.Abs(j - center) < 1 && Math.Abs(i - center) < 1 ? Color.Red : Color.Black;
                    Color back = Math.Abs(j - center) < 1 && Math.Abs(i - center) < 1 ? Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255))))) : Color.White;
                    TextBox textBox = new TextBox()
                    {
                        Text = text.ToString(),
                        TextAlign = HorizontalAlignment.Center,
                        ForeColor = font,
                        BackColor = back,
                        Width = flowLayoutPanel2.Size.Width / 3 - 4,
                        Height = flowLayoutPanel2.Size.Height / 3 - 4,
                        Margin = new Padding(2),
                        Multiline = true
                    };
                    Kernel[i, j] = textBox;
                    flowLayoutPanel2.Controls.Add(textBox);
                }
            }
            center = 3;
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    int text = 0;
                    Color font = Math.Abs(j - center) < 2 && Math.Abs(i - center) < 2 ? Color.Red : Color.Black;
                    Color back = Math.Abs(j - center) < 2 && Math.Abs(i - center) < 2 ? Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255))))) : Color.White;
                    TextBox textBox = new TextBox()
                    {
                        Text = text.ToString(),
                        TextAlign = HorizontalAlignment.Center,
                        ForeColor = font,
                        BackColor = back,
                        Width = flowLayoutPanel1.Size.Width / 7 - 4,
                        Height = flowLayoutPanel1.Size.Height / 7 - 4,
                        Multiline = true,
                        Margin = new Padding(2)
                    };
                    Outputs[i, j] = textBox;
                    flowLayoutPanel3.Controls.Add(textBox);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double mse = 0d, mae = 0d, psnr = 0d;
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    int result = GetResult(i, j);
                    Outputs[i, j].Text = result.ToString();
                }
            }

            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    mse += Math.Pow(Convert.ToInt32(Inputs[j, i].Text) - Convert.ToInt32(Outputs[j, i].Text), 2);
                    mae += Math.Abs(Convert.ToInt32(Inputs[j, i].Text) - Convert.ToInt32(Outputs[j, i].Text));
                }
            }
            mse /= 49;
            mae /= 49;
            psnr = 10 * Math.Log10(255 * 255 / mse);
            textBox1.Text = mse.ToString();
            textBox2.Text = mae.ToString();
            textBox3.Text = psnr.ToString();
        }

        private int GetResult(int y, int x)
        {
            int result = 0;
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    int dx = Math.Abs(j - 1);
                    int dy = Math.Abs(i - 1);
                    result += Convert.ToInt32(Kernel[dy, dx].Text) * Convert.ToInt32(Inputs[y + i, x + j].Text);
                }
            }
            return result;
        }
    }
}
