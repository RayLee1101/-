using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4X4井字遊戲
{
    public partial class Form1 : Form
    {
        private bool isCircle = true;
        private bool isEnd = false;
        private PictureBox[,] picList = new PictureBox[4,4];
        private Image circle = Image.FromFile("..\\..\\Resources\\circle.PNG");
        private Image xmark = Image.FromFile("..\\..\\Resources\\xmark.PNG");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach(Control control in Controls)
            {
                if(control is PictureBox && control.Tag?.ToString() != "ignore")
                {
                    control.Click += imageClick;
                    var point = control.Tag.ToString().Split(',').Select(x => x.toInt()).ToList();
                    picList[point.First(), point.Last()] = (PictureBox)control;
                }
            }
        }

        private void imageClick(object sender, EventArgs e)
        {
            var picbox = (PictureBox)sender;
            if (picbox.Image != null || isEnd)
                return;

            picbox.Image = isCircle ? circle : xmark;
            isCircle = !isCircle;
            picCurrent.Image = isCircle ? circle : xmark;
            checkWinner();
        }

        private void checkWinner()
        {
            if (isEnd)
                return;

            // 橫向
            for (int i = 0; i < 4; i++)
            {
                var all = true;
                for (int j = 1; j < 4; j++)
                {
                    if(picList[j, i].Image != picList[j - 1,i].Image)
                    {
                        all = false;
                    } else if(picList[j, i].Image == null || picList[j - 1, i].Image == null)
                    {
                        all = false;
                    }
                }

                if(all)
                {
                    var winner = picList[0, i].Image == circle ? "O 獲勝" : "X 獲勝";
                    txtStatus.Text = "遊戲狀態：" +　winner;
                    isEnd = true;
                    return;
                }
            }

            // 直向
            for (int i = 0; i < 4; i++) // X
            {
                var all = true;
                for (int j = 1; j < 4; j++) // Y
                {
                    if (picList[i, j].Image != picList[i, j - 1].Image)
                    {
                        all = false;
                    }
                    else if (picList[i, j].Image == null || picList[i, j - 1].Image == null)
                    {
                        all = false;
                    }
                }

                if (all)
                {
                    var winner = picList[i, 0].Image == circle ? "O 獲勝" : "X 獲勝";
                    txtStatus.Text = "遊戲狀態：" + winner;
                    isEnd = true;
                    return;
                }
            }

            // 斜向 左到右
            var all_a = true;
            for (int i = 1; i < 4; i++)
            {
                for (int j = 1; j < 4; j++)
                {
                    if(j == i)
                    {
                        if (picList[i, j].Image != picList[i - 1, j - 1].Image)
                        {
                            all_a = false;
                        }
                        else if (picList[i, j].Image == null || picList[i - 1, j - 1].Image == null)
                        {
                            all_a = false;
                        }
                    }
                }
            }
            if (all_a)
            {
                var winner = picList[0, 0].Image == circle ? "O 獲勝" : "X 獲勝";
                txtStatus.Text = "遊戲狀態：" + winner;
                isEnd = true;
                return;
            }

            // 斜向 右到左
            var all_b = true;
            var tempList = new List<PictureBox> { picList[0,3], picList[1,2], picList[2,1], picList[3,0] };
            for (int i = 1; i < 4; i++)
            {
                if (tempList[i].Image != tempList[i - 1].Image)
                {
                    all_b = false;
                }
                else if (tempList[i].Image == null || tempList[i - 1].Image == null)
                {
                    all_b = false;
                }
            }

            if (all_b)
            {
                var winner = picList[3, 0].Image == circle ? "O 獲勝" : "X 獲勝";
                txtStatus.Text = "遊戲狀態：" + winner;
                isEnd = true;
                return;
            }

            // 四個角落
            if(picList[0,0].Image == picList[3,0].Image && picList[0,0].Image == picList[0,3].Image && picList[0,3].Image == picList[3,3].Image && picList[0,0].Image != null)
            {
                var winner = picList[0, 0].Image == circle ? "O 獲勝" : "X 獲勝";
                txtStatus.Text = "遊戲狀態：" + winner;
                isEnd = true;
                return;
            }

            //四個邊 上下
            for (int i = 1; i < 4; i++) 
            {
                if(picList[i- 1, 0].Image == picList[i, 0].Image && picList[i, 0].Image != null)
                {
                    if(picList[i- 1, 3].Image == picList[i, 3].Image && picList[i, 3].Image != null)
                    {
                        if(picList[i - 1, 0].Image == picList[i - 1,3].Image && picList[i , 0].Image == picList[i, 3].Image)
                        {
                            var winner = picList[i, 0].Image == circle ? "O 獲勝" : "X 獲勝";
                            txtStatus.Text = "遊戲狀態：" + winner;
                            isEnd = true;
                            return;
                        }
                    }
                }
            }

            //四個邊 左右
            for (int i = 1; i < 4; i++)
            {
                if (picList[0, i - 1].Image == picList[0, i].Image && picList[0, i].Image != null)
                {
                    if (picList[3, i - 1].Image == picList[3, i].Image && picList[3, i].Image != null)
                    {
                        if(picList[0, i - 1].Image == picList[3, i - 1].Image && picList[0, i].Image == picList[3,i].Image)
                        {
                            var winner = picList[0, i].Image == circle ? "O 獲勝" : "X 獲勝";
                            txtStatus.Text = "遊戲狀態：" + winner;
                            isEnd = true;
                            return;
                        }
                    }
                }
            }

            //周圍四個
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if(picList[i,j].Image == picList[i + 1, j].Image && picList[i,j].Image == picList[i, j + 1].Image && picList[i + 1,j].Image == picList[i + 1, j + 1].Image && picList[i,j].Image != null)
                    {
                        var winner = picList[i, j].Image == circle ? "O 獲勝" : "X 獲勝";
                        txtStatus.Text = "遊戲狀態：" + winner;
                        isEnd = true;
                        return;
                    }
                }
            }

            // 全部填滿、平局
            var allFull = true;
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if(picList[i,j].Image == null)
                    {
                        allFull = false;
                    }
                }
            }

            if(allFull)
            {
                txtStatus.Text = "遊戲狀態：" + "平局";
                isEnd = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            removeAllPicture();
            isCircle = true;
            picCurrent.Image = Image.FromFile("..\\..\\Resources\\circle.PNG");
            txtStatus.Text = "遊戲狀態：進行中";
            isEnd = false;  
        }

        private void removeAllPicture()
        {
            foreach(Control control in Controls)
            {
                if(control is PictureBox)
                {
                    ((PictureBox)control).Image = null;
                }
            }
        }
    }

    static class Extension
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }
    }
}
