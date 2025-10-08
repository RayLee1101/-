using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _102_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        TextBox[,] data = new TextBox[6, 6];
        TextBox[,] mask = new TextBox[3, 3];
        private void Form1_Load(object sender, EventArgs e)
        {
            for(int i = 0;i<6;i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    TextBox tb = new TextBox();
                    tb.Location = new Point(i * 35, j * 27);
                    tb.Size = new Size(30, 22);
                    tb.Text = "100";
                    tb.Name = "p1_" + i.ToString() + j.ToString();
                    data[i, j] = tb;
                    p1.Controls.Add(tb);
                }
            }
            int count = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    TextBox tb = new TextBox();
                    tb.Location = new Point(j * 35, i * 27);
                    tb.Size = new Size(30, 22);
                    tb.Text = "0";
                    tb.Name = "p2_" + count.ToString();
                    mask[i, j] = tb;
                    p2.Controls.Add(tb);
                    count += 1;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Point first = new Point(Convert.ToInt32(area_x.Text), Convert.ToInt32(area_y.Text));
            Point center = new Point(Convert.ToInt32(area_x.Text) + 1, Convert.ToInt32(area_y.Text) + 1);
            int cendata = convert(p1.Controls["p1_" + center.X.ToString() + center.Y.ToString()].Text);
            int ans = 0;
            for(int i = 0;i<9;i ++)
            {
                if (i == 4) continue;
                Point now = new Point(first.X + (i % 3), first.Y + (int)Math.Floor((double)i / 3));
                int ditdata = convert(p1.Controls["p1_" + now.X.ToString() + now.Y.ToString()].Text);
                ans += (ditdata - cendata >= 0 ? 1 : 0) * convert(p2.Controls["p2_" + i.ToString()].Text);
            }
            txtans.Text = ans.ToString();
        }

        int convert(string text)
        {
            return Convert.ToInt32(text);
        }
    }
}
