using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _99_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            lblTrangle.Text = "";
            lblTrangle2.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n = int.Parse(txtNumber.Text);
            lblTrangle.Text = "";
            lblTrangle2.Text = "";
            lblDirect.Text = $"顯示方向：{ (mod ? "正向" : "垂直反轉")}";
            lblNumber.Text = $"{n}";
            if (middle)
            {
                lblDirect2.Text = $"顯示方向：{ (mod ? "正向" : "垂直反轉")}" + Environment.NewLine + "設為中空";
                lblNumber2.Text = $"{n}";
                label6.Visible = true;
            }
            else
            {
                label6.Visible = false;
                lblNumber2.Text = "";
                lblDirect2.Text = "";
            }
               
            if(mod)
            {
                int count = n % 2 == 0 ? n : n - 1;
                for (int i = count; i >= 0; i -= 2)
                {
                    string row = "";
                    for (int j = 0; j < i; j++)
                    {
                        row += " ";
                    }
                    for (int j = 0; j < n - i; j++)
                    {
                        row += "*";
                    }
                    for (int j = 0; j < i; j++)
                    {
                        row += " ";
                    }
                    if(row.IndexOf("*") != -1)
                        lblTrangle.Text += row + Environment.NewLine;
                }
            }
            else
            {
                for (int i = 0; i < n; i+=2)
                {
                    string row = "";
                    for (int j = 0; j < i; j++)
                    {
                        row += " ";
                    }
                    for (int j = 0; j < n - i; j++)
                    {
                        row += "*";
                    }
                    for (int j = 0; j < i; j++)
                    {
                        row += " ";
                    }
                    lblTrangle.Text += row + Environment.NewLine;
                }
            }
            if(middle)
            {
                if (mod)
                {
                    int count = n % 2 == 0 ? n : n - 1;
                    for (int i = count; i >= 0; i -= 2)
                    {
                        string row = "";
                        for (int j = 0; j < i; j++)
                        {
                            row += " ";
                        }
                        for (int j = 0; j < n - i; j++)
                        {
                            if ((j == 0 || j == n - i - 1) || i == 0)
                                row += "*";
                            else
                                row += "  ";
                        }
                        for (int j = 0; j < i; j++)
                        {
                            row += " ";
                        }
                        if (row.IndexOf("*") != -1)
                            lblTrangle2.Text += row + Environment.NewLine;
                    }
                }
                else
                {
                    for (int i = 0; i < n; i += 2)
                    {
                        string row = "";
                        for (int j = 0; j < i; j++)
                        {
                            row += " ";
                        }
                        for (int j = 0; j < n - i; j++)
                        {
                            if ((j == 0 || j == n - i - 1) || i == 0)
                                row += "*";
                            else
                                row += "  ";
                        }
                        for (int j = 0; j < i; j++)
                        {
                            row += " ";
                        }
                        lblTrangle2.Text += row + Environment.NewLine;
                    }
                }
            }
        }
        bool mod = true;
        bool middle = false;
        private void button2_Click(object sender, EventArgs e)
        {
            mod = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            mod = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            middle = !middle;
        }
    }
}
