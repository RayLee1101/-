using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q4
{
    public partial class Form1 : Form
    {
        bool upToBottom = true;
        bool air = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            upToBottom = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            upToBottom = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            air = !air;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Draw();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            lb_air.Text = "";
            lb_t1.Text = "";
            lb_t2.Text = "";
            lb_content1.Text = "顯示方向：";
            lb_content2.Text = "顯示方向：";
            lb_num1.Text = "數值：";
            lb_num2.Text = "數值：";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Draw()
        {
            int input = Convert.ToInt32(textBox1.Text);
            lb_num1.Text = $"數值：{input}";
            lb_content1.Text = upToBottom ? "正向" : "垂直翻轉";
            lb_t1.Text = "";
            int d = Convert.ToInt32(Math.Ceiling(input / 2d));
            lb_air.Visible = false;
            lb_content2.Visible = false;
            lb_num2.Visible = false;
            lb_t2.Visible = false;

            int counter = 0;
            if (!upToBottom)
            {
                for (int i = 0; i < d; i++)
                {
                    for (int j = 0; j < input; j++)
                    {
                        string star = "＊";
                        if ((j + input) % input - counter <= -1)
                        {
                            star = "  ";
                        }
                        lb_t1.Text += star;
                    }
                    counter += 2;
                    lb_t1.Text += "\r\n";
                }
            } else
            {
                counter = (d - 1) * 2;
                for (int i = 0; i < d; i++)
                {
                    for (int j = 0; j < input; j++)
                    {
                        string star = "＊";
                        if ((j + input) % input - counter <= -1)
                        {
                            star = "  ";
                        }
                        lb_t1.Text += star;
                    }
                    counter -= 2;
                    lb_t1.Text += "\r\n";
                }
            }

            if (air)
            {
                lb_air.Visible = true;
                lb_content2.Visible = true;
                lb_num2.Visible = true;
                lb_t2.Visible = true;
                lb_t2.Text = "";

                counter = 0;
                if (!upToBottom)
                {
                    for (int i = 0; i < d; i++)
                    {
                        for (int j = 0; j < input; j++)
                        {
                            string star = "    ";
                            if (i == 0)
                            {
                                star = "＊";
                            }
                            else if (j == counter || j + counter == input - 1)
                            {
                                star = "＊";
                            }
                            lb_t2.Text += star;
                        }
                        counter += 1;
                        lb_t2.Text += "\r\n";
                    }
                } else
                {
                    counter = (d - 1) * 1;
                    for (int i = 0; i < d; i++)
                    {
                        for (int j = 0; j < input; j++)
                        {
                            string star = "    ";
                            if (i == d - 1)
                            {
                                star = "＊";
                            }
                            else if (j == counter || j + counter == input - 1)
                            {
                                star = "＊";
                            }
                            lb_t2.Text += star;
                        }
                        counter -= 1;
                        lb_t2.Text += "\r\n";
                    }
                }
                
            }
        }
    }
}
