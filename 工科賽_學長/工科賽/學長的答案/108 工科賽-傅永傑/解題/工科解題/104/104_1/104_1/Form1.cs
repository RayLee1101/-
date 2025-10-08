using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _104_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Label now = new Label();
        Point Pnow = new Point();
        private void label1_MouseDown(object sender, MouseEventArgs e)
        {
            now = ((Label)sender);
            Pnow = new Point(int.Parse(now.Name.Substring(1, now.Name.Length - 1).Split('_')[0]), int.Parse(now.Name.Substring(1, now.Name.Length - 1).Split('_')[1]));
        }

        private void button5_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (Controls["l" + j.ToString() + "_" + i.ToString()].Text.Length > 1)
                        Controls["l" + j.ToString() + "_" + i.ToString()].Text = "";
                    if (Controls["l" + j.ToString() + "_" + i.ToString()].Text == "")
                    {
                        this.Controls["l" + j.ToString() + "_" + i.ToString()].Text = String.Join(",", Can_Put(new Point(j, i)));
                    }
                }
            }
        }

        List<int> Can_Put(Point p)
        {
            int num = 1;
            List<int> ans = new List<int>();
        A:;
            while(num <= 4)
            {
                for (int i = 0; i < 4; i++)
                {
                    if(Controls["l" + p.X.ToString() + "_" + i.ToString()].Text == num.ToString())
                    {
                        num += 1;
                        goto A;
                    }
                }
                for (int i = 0; i < 4; i++)
                {
                    if (Controls["l" + i.ToString() + "_" + p.Y.ToString()].Text == num.ToString())
                    {
                        num += 1;
                        goto A;
                    }
                }
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        if(Get_Num(j) == Get_Num(p.X) && Get_Num(i) == Get_Num(p.Y))
                        {
                            if (Controls["l" + j.ToString() + "_" + i.ToString()].Text == num.ToString())
                            {
                                num += 1;
                                goto A;
                            }
                        }
                    }
                }
                ans.Add(num);
                num += 1;
            }
            return ans;
        }

        int Get_Num(int num)
        {
            
            return num / 2;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Controls["l" + Pnow.X.ToString() + "_" + Pnow.Y.ToString()].Text = ((Button)sender).Text;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int row_sum = 0;
            int col_sum = 0;
            int[,] cube_sum = new int[2, 2];
            cube_sum.Initialize();
            try
            {
                for (int i = 0; i < 4; i++)
                {
                    row_sum = 0;
                    col_sum = 0;
                    for (int j = 0; j < 4; j++)
                    {
                        row_sum += int.Parse(Controls["l" + j.ToString() + "_" + i.ToString()].Text);
                        col_sum += int.Parse(Controls["l" + i.ToString() + "_" + j.ToString()].Text);
                        cube_sum[Get_Num(j), Get_Num(i)] += int.Parse(Controls["l" + j.ToString() + "_" + i.ToString()].Text);
                    }
                    if (row_sum != 10 || col_sum != 10)
                    {
                        lblTip.Text = "錯誤";
                        return;
                    }
                }
                for (int i = 0; i < 2; i++)
                {
                    for (int j = 0; j < 2; j++)
                    {
                        if (cube_sum[i, j] != 10)
                        {
                            lblTip.Text = "錯誤";
                            return;
                        }
                    }
                }
                lblTip.Text = "正確";
            }
            catch(Exception ex)
            {
                lblTip.Text = "錯誤";
            }
            
        }
    }
}
