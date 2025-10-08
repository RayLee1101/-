using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _104_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        TextBox[,] input = new TextBox[7, 7];
        TextBox[,] output = new TextBox[7, 7];
        TextBox[,] k = new TextBox[3, 3];
        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    TextBox tb = new TextBox();
                    tb.Size = new Size(30, 22);
                    tb.Location = new Point(35 * j, 27 * i);
                    tb.TextAlign = HorizontalAlignment.Center;
                    p1.Controls.Add(tb);
                    tb.Text = "0";
                    input[j, i] = tb;
                    TextBox tb2 = new TextBox();
                    tb2.Size = new Size(30, 22);
                    tb2.Location = new Point(35 * j, 27 * i);
                    p2.Controls.Add(tb2);
                    output[j, i] = tb2;
                    tb2.TextAlign = HorizontalAlignment.Center;
                    tb2.Text = "0";
                }
            }
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    TextBox tb = new TextBox();
                    tb.Size = new Size(30, 22);
                    tb.Location = new Point(35 * j, 27 * i);
                    p3.Controls.Add(tb);
                    k[2 - j,2 - i] = tb;
                    tb.TextAlign = HorizontalAlignment.Center;
                    tb.Text = "0";
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double ans1 = 0;
            double ans2 = 0;
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    int r = 0;
                    for (int g = -1; g < 2; g++)
                    {
                        for (int s = -1; s < 2; s++)
                        {
                            try
                            {
                                r += int.Parse(input[j + s, i + g].Text) * int.Parse(k[s + 1, g + 1].Text);
                            }
                            catch
                            {

                            }
                        }
                    }
                    output[j, i].Text = r.ToString();
                    ans1 += Math.Abs(int.Parse(input[j, i].Text) - int.Parse(output[j, i].Text));
                    ans2 += Math.Pow((int.Parse(input[j, i].Text) - int.Parse(output[j, i].Text)), 2);
                }
            }
            ans1 = ans1 / 49;
            ans2 = ans2 / 49;
            txtMSE.Text = ans2.ToString();
            txtMAE.Text = ans1.ToString();
            txtPSNR.Text = (10 * Math.Log10(255 * 255 / ans2)).ToString();
        }
    }
}
