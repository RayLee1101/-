using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 李承叡_Q3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<List<int>> px = new List<List<int>>();
        private void button1_Click(object sender, EventArgs e)
        {
            px = new List<List<int>>();
            OpenFileDialog ofd = new OpenFileDialog();
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                string path = ofd.FileName;
                Bitmap bit = new Bitmap(path);
                for(int i = 0; i < bit.Height; i++) 
                { 
                    List<int> list = new List<int>();
                    for(int j = 0; j < bit.Width; j++)
                    {
                        Color c = bit.GetPixel(j, i);
                        if (c.R == 0 && c.G == 0 && c.B == 0) 
                            list.Add(1);
                        else
                            list.Add(0);
                    }
                    px.Add(list);
                }
                draw();
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            List<List<int>> px2 = new List<List<int>>();
            for (int i = 0; i < px.Count; i++)
            {
                List<int> list = new List<int>();
                for (int j = 0; j < px[i].Count; j++)
                    list.Add(0);
                px2.Add(list);
            }
            for (int i = 0; i < px.Count; i++)
            {
                for (int j = 0; j < px[i].Count; j++)
                {
                    if (px[i][j] == 1)
                    {
                        if (i > 0)
                            px2[i - 1][j] = 1;
                        if (j > 0)
                            px2[i][j - 1] = 1;
                        if (i < px.Count - 1)
                            px2[i + 1][j] = 1;
                        if (j < px[i].Count - 1)
                            px2[i][j + 1] = 1;
                    }
                }
            }
            px = px2;
            draw();
        }
        public void draw()
        {
            SolidBrush Black = new SolidBrush(Color.Black);
            SolidBrush White = new SolidBrush(Color.White);
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            for(int i = 0; i < px.Count; i++)
            {
                for(int j = 0; j < px[i].Count; j++)
                {
                    if (px[i][j]==1)
                        g.FillRectangle(Black, j * 5, i * 5, 5, 5);
                    else
                        g.FillRectangle(White, j * 5, i * 5, 5, 5);
                }
            }
        }
    }
}
