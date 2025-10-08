using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q2
{
    public partial class Form1 : Form
    {
        double basicMaxHeight, manMaxHeight, basicMaxWidth, manMaxWidth, basicMinHeight, basicMinWidth, manMinHeight, manMinWidth;

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(dialog.FileName);

                Bitmap bitmap = (Bitmap)Image.FromFile(dialog.FileName);
                int mode = 0;
                basicMaxHeight = 0;
                basicMaxWidth = 0;
                manMaxWidth = 0;
                manMaxHeight = 0;
                basicMinHeight = bitmap.Height;
                basicMinWidth = bitmap.Width;
                manMinHeight = bitmap.Height;
                manMinWidth = bitmap.Width;
                for (int i = 0; i < bitmap.Width; i++)
                {
                    int times = 0;
                    for (int j = 0; j < bitmap.Height; j++)
                    {
                        Color color = bitmap.GetPixel(i, j);
                        double colorValue = color.R * 0.3 + color.G * 0.59 + color.B * 0.11;
                        if (colorValue > 200)
                        {
                            times += 1;
                            if (times == bitmap.Height - 1 && i > basicMaxWidth && basicMaxWidth != 0)
                            {
                                mode = 1;
                            }
                            continue;
                        }

                        if (mode == 0)
                        {
                            basicMaxHeight = Math.Max(basicMaxHeight, j);
                            basicMaxWidth = Math.Max(basicMaxWidth, i);
                            basicMinHeight = Math.Min(basicMinHeight, j);
                            basicMinWidth = Math.Min(basicMinWidth, i);
                        }
                        else
                        {
                            manMaxHeight = Math.Max(manMaxHeight, j);
                            manMaxWidth = Math.Max(manMaxWidth, i);
                            manMinHeight = Math.Min(manMinHeight, j);
                            manMinWidth = Math.Min(manMinWidth, i);
                        }
                    }
                }
            }
            textBox1.Text = "";
            textBox2.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double d = 830 / (basicMaxHeight - basicMinHeight);
            textBox1.Text = (d * (manMaxHeight - manMinHeight)).ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double d = 830 / (basicMaxHeight - basicMinHeight);
            textBox2.Text = (d * (manMaxWidth - manMinWidth)).ToString();
        }
    }
}
