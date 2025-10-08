using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace _01_Q2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<Rectangle> re = new List<Rectangle>();
        Graphics g;
        int times = 0;
        Random ra = new Random(Guid.NewGuid().GetHashCode());
        private void button1_Click(object sender, EventArgs e)
        {
            int h, w, x, y;
            ra = new Random(Guid.NewGuid().GetHashCode());
            txtblock.Text = ra.Next(20, 201).ToString();
            g = pb.CreateGraphics();
            g.Clear(pb.BackColor);
            times = Convert.ToInt32(txtblock.Text);
            for (int i = 0; i < times; i++)
            {
                h = ra.Next(10, 26);
                w = ra.Next(10, 26);
                x = ra.Next(25, 640 - 25);
                y = ra.Next(25, 480 - 25);
                re.Add(new Rectangle(x, y, w, h));
                g.DrawRectangle(Pens.Black, re[i]);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            int count = 0;
            for (int i = 0; i < times; i++)
            {
                for (int j = 0; j < times; j++)
                {
                    if(i != j)
                    {
                        Rectangle oldre = Rectangle.Intersect(re[i], re[j]);
                        if(!oldre.IsEmpty)
                        {
                            count += 1;
                            g.FillRectangle(Brushes.Black, oldre);
                        }
                    }
                }
            }
            sw.Stop();
            txtover.Text = count.ToString();
            lbltime.Text = $"Running time:{sw.ElapsedMilliseconds}ms";
        }
    }
}
