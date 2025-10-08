using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q3
{
    public partial class Form1 : Form
    {
        int[,] digit =
        {
            {1,1,1,1,1,1,0 },
            {0,1,1,0,0,0,0 },
            {0,0,0,0,1,1,0 },
            {1,1,0,1,1,0,1 },
            {1,1,1,1,0,0,1 },
            {0,1,1,0,0,1,1 },
            {1,0,1,1,0,1,1 },
            {1,0,1,1,1,1,1 },
            {0,0,1,1,1,1,1 },
            {1,1,1,0,0,0,0 },
            {1,1,1,1,1,1,1 },
            {1,1,1,1,0,1,1 },
            {1,1,1,0,0,1,1 }
        };
        int[] chart = { 0, 1, 1, 2, 3, 4, 5, 6, 6, 7, 8, 9, 9 };
        PictureBox[] picboxs;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            picboxs = new PictureBox[7];
            foreach(Control control in this.Controls)
            {
                if (control is PictureBox)
                {
                    picboxs[Convert.ToInt32(control.Tag)] = ((PictureBox)control);
                    ((PictureBox)control).Click += Form1_Click;
                    ((PictureBox)control).BackColor = Color.White;
                }
            }
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            ((PictureBox)sender).BackColor = ((PictureBox)sender).BackColor == Color.Black ? Color.White : Color.Black;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            int num = random.Next(0, chart.Length);
            for (int i = 0; i < 7; i++)
            {
                Color color = digit[num, i] == 1 ? Color.Black : Color.White;
                picboxs[i].BackColor = color;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int index = -1;
            for (int i = 0; i < chart.Length; i++)
            {
                bool pass = true;
                for (int j = 0; j < picboxs.Length; j++)
                {
                    Color color = picboxs[j].BackColor;
                    int num = digit[i, j];
                    Color color1 = num == 1 ? Color.Black : Color.White;
                    if (color1 != color)
                    {
                        pass = false;
                    }
                }
                if (pass)
                {
                    index = i;
                    break;
                }
            }
            if (index == -1)
            {
                textBox1.Text = "非數字";
            } else
            {
                textBox1.Text = chart[index].ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
