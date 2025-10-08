using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            pictureBox1.Paint += pictureBox1_Paint;
        }
        Graphics g;
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            g = e.Graphics;
            Pen pen = new Pen(Color.Black);
            for(int i = 0; i < 10; i++)
            {
                g.DrawLine(pen, 0, i * 50, 450, i * 50);
            }
            for (int i = 0; i < 10; i++)
            {
                g.DrawLine(pen, i * 50, 0, i * 50, 450);
            }
        }
        List<List<int>> list = new List<List<int>>();
        Random rand = new Random();
        private void button1_Click(object sender, EventArgs e)
        {
            while (list.Count < 7)
            {
                int x = rand.Next(2, 9);
                int y = rand.Next(2, 9);
                bool state = true;
                foreach (List<int> item in list)
                {
                    if (item[0] == x || item[1] == y)
                    {
                        state = false;
                    }
                }
                if (state)
                {
                    List<int> item = new List<int>();
                    item.Add(x);
                    item.Add(y);
                    list.Add(item);
                }
            }
            g = pictureBox1.CreateGraphics();
            for (int i = 0; i < list.Count; i++)
            {
                g.FillEllipse(Brushes.Black, list[i][0] * 50 - 5, list[i][1] * 50 - 5, 10, 10);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Pen pen = new Pen(Color.Red, 3);
            int start = 450;
            int end = 0;
            int num = 0;
            for(int i = 0; i < list.Count;i++)
            {
                num += Math.Abs(list[i][1] - 5);
                g.DrawLine(pen, list[i][0] * 50, list[i][1] * 50, list[i][0] * 50, 250);
                if(start > list[i][0])
                {
                    start = list[i][0];
                }
                if( end < list[i][1])
                {
                    end = list[i][1];
                }
            }
            g.DrawLine(pen, start * 50, 250, end * 50, 250);
            num += end - start;
            label3.Text = num.ToString();
            button1_Click(sender,e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
