using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public bool[] state = new bool[2] { false, false };
        public string[][] data = new string[2][]
        {
            new string[4],
            new string[4],
        };
        public string[][] p = new string[2][]
        {
            new string[4],
            new string[4],
        };
        public int[][] price = new int[2][]
        {
            new int[4],
            new int[4]
        };

        private void 蕃茄雞肉義大利麵ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][0] == null) ? 0: 1 ;
            data[n][0] = "蕃茄雞肉義大利麵";
            p[n][0] = "1";
            price[n][0] += 75;
            updata();
        }

        private void 羅勒海鮮義大利麵ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][0] == null) ? 0 : 1;
            data[n][0] = "羅勒海鮮義大利麵";
            price[n][0] += 70;
            p[n][0] = "2";
            updata();
        }

        private void 奶油燻雞ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][0] == null) ? 0 : 1;
            data[n][0] = "奶油燻雞義大利麵";
            price[n][0] += 65;
            p[n][0] = "3";
            updata();
        }

        private void 白酒蛤蠣義大利麵ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][0] == null) ? 0 : 1;
            data[n][0] = "白酒蛤蠣義大利麵";
            price[n][0] += 80;
            p[n][0] = "4";
            updata();
        }

        private void 水果優格沙拉ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][1] == null) ? 0 : 1;
            data[n][1] = "水果優格沙拉";
            price[n][1] += 45;
            p[n][1] = "5";
            updata();
        }

        private void 生春捲沙拉ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][1] == null) ? 0 : 1;
            data[n][1] = "生春捲沙拉";
            price[n][1] += 40;
            p[n][1] = "6";
            updata();
        }

        private void 筊白筍青蔬沙拉ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][1] == null) ? 0 : 1;
            data[n][1] = "筊白筍青蔬沙拉";
            price[n][1] += 50;
            p[n][1] = "7";
            updata();
        }

        private void 牛蕃茄沙拉ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][1] == null) ? 0 : 1;
            data[n][1] = "牛蕃茄沙拉";
            price[n][1] += 40;
            p[n][1] = "8";
            updata();
        }

        private void 大蒜蛤蜊湯ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][2] == null) ? 0 : 1;
            data[n][2] = "大蒜蛤蜊湯";
            price[n][2] += 45;
            p[n][2] = "9";
            updata();
        }

        private void 蕃茄海鮮湯ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][2] == null) ? 0 : 1;
            data[n][2] = "蕃茄海鮮湯";
            price[n][2] += 40;
            p[n][2] = "10";
            updata();
        }

        private void 吟釀味噌ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][2] == null) ? 0 : 1;
            data[n][2] = "吟釀味噌湯";
            price[n][2] += 40;
            p[n][2] = "11";
            updata();
        }

        private void 元氣牛肉湯ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][2] == null) ? 0 : 1;
            data[n][2] = "元氣牛肉湯";
            price[n][2] += 50;
            p[n][2] = "12";
            updata();
        }

        private void 原燒冰淇淋ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][3] == null) ? 0 : 1;
            data[n][3] = "原燒冰淇淋";
            price[n][3] += 40;
            p[n][3] = "13";
            updata();
        }

        private void 桂花紅豆湯ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][3] == null) ? 0 : 1;
            data[n][3] = "桂花紅豆湯";
            p[n][3] = "14";
            price[n][3] += 45;
            updata();
        }

        private void 白玉紫米ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][3] == null) ? 0 : 1;
            data[n][3] = "白玉紫米湯";
            price[n][3] += 40;
            p[n][3] = "15";
            updata();
        }

        private void 黑糖奶酪ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = (data[0][3] == null) ? 0 : 1;
            data[n][3] = "黑糖奶酪";
            price[n][3] += 35;
            p[n][3] = "16";
            updata();
        }

        public void updata()
        {
            PictureBox[][] ps = new PictureBox[2][]
            {
                new PictureBox[4]{ pictureBox1,pictureBox2,pictureBox3,pictureBox4 },
                new PictureBox[4]{ pictureBox5,pictureBox6,pictureBox7,pictureBox8 },
            };
            Label[][] labels = new Label[][]
            {
                new Label[4]{ label1, label2, label3, label4 },
                new Label[4]{ label5, label6, label7, label8 }
            };
            int[] number = new int[2];
            for(int i = 0; i < 2 ; i++)
            {
                for(int j = 0; j < 4; j++)
                {
                    if (data[i][j] != null)
                    {
                        labels[i][j].Text = $"{data[i][j]}({price[i][j]})";
                        if (p[i][j]!= null)
                        {
                            string path = $"a{p[i][j]}.jpg";
                            Bitmap bitmap = new Bitmap(path);
                            ps[i][j].Image = bitmap;
                        }
                        number[i] += price[i][j];
                    }
                }
            }
            num1.Text = $"總共{number[0]}元";
            num2.Text = $"總共{number[1]}元";
        }
    }
}
