using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace 李承叡_Q3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen pen = new Pen(Color.Black);
            for(int i = 1; i < 15; i++)
            {
                g.DrawLine(pen, 0, i * 30, 450, i * 30);
                g.DrawLine(pen, i * 30, 0, i * 30, 450);
            }
        }
        List<List<int>> group = new List<List<int>>();
        private void button1_Click(object sender, EventArgs e)
        {
            group = new List<List<int>>();
            Graphics g = pictureBox1.CreateGraphics();
            OpenFileDialog ofd = new OpenFileDialog();
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                StreamReader sr = new StreamReader(ofd.FileName);
                string line = sr.ReadLine();
                do
                {
                    group.Add(line.Split(',').Select(x => int.Parse(x)).ToList());
                    line = sr.ReadLine();
                } while (line != null);

                g.Clear(Color.White);
                pictureBox1.Size = new Size(group[0].Count * 30, group.Count * 30);
                
                Color[] colors= new Color[] { Color.White, Color.Green, Color.Red, Color.Gray };
                for(int i = 0; i < group.Count; i++)
                    for(int j = 0; j < group[i].Count; j++)
                        g.FillRectangle(new SolidBrush(colors[group[i][j]]), j * 30, i * 30, 30, 30);

                Pen pen = new Pen(Color.Black);
                for (int i = 1; i < group.Count; i++)
                    g.DrawLine(pen, 0, i * 30, 450, i * 30);
                for (int i = 1; i < group[0].Count; i++)
                    g.DrawLine(pen, i * 30, 0, i * 30, 450);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            group = new List<List<int>>();
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            pictureBox1.Size = new Size(450, 450);
            Pen pen = new Pen(Color.Black);
            for (int i = 1; i < 15; i++)
            {
                g.DrawLine(pen, 0, i * 30, 450, i * 30);
                g.DrawLine(pen, i * 30, 0, i * 30, 450);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            List<List<string>> result = new List<List<string>>();
            for(int i = 0; i < group.Count; i++)
            {
                for(int j = 0; j < group[i].Count; j++)
                {
                    if (group[i][j] == 1)
                    {
                        result = search(i, j);
                    }
                }
            }
            if (result.Count > 0)
            {
                Graphics g = pictureBox1.CreateGraphics();
                SolidBrush solidBrush = new SolidBrush(Color.Blue);
                int i = 0; int j = 0;
                for (int k = 0; k < group.Count; k++)
                    for (int l = 0; l < group[k].Count; l++)
                        if (group[k][l] == 2)
                        {
                            i = k; j = l;
                        }
                int n = 0, num = 10000000;
                for(int q = 0; q < result.Count;q++)
                    if (result[q].Count < num)
                    {
                        n = q;
                        num = result[q].Count;
                    }
                for(int q = 0; q < result[n].Count - 1; q++)
                {
                    if (result[n][q] == "right")
                        j--;
                    else if (result[n][q] == "left")
                        j++;
                    else if (result[n][q] == "up")
                        i++;
                    else if (result[n][q] == "down")
                        i--;
                    if (result[n][q] != "end")
                        g.FillRectangle(solidBrush, j * 30, i * 30, 30, 30);
                }
                Pen pen = new Pen(Color.Black);
                for (i = 1; i < group.Count; i++)
                    g.DrawLine(pen, 0, i * 30, 450, i * 30);
                for (i = 1; i < group[0].Count; i++)
                    g.DrawLine(pen, i * 30, 0, i * 30, 450);
            }
            else
                MessageBox.Show("找不到最短路徑");
        }
        
        public List<List<string>> search(int i, int j)
        {
            List<List<string>> result = new List<List<string>>();
            if (group[i][j] == 2)
            {
                List<string> list = new List<string>();
                list.Add("end");
                result.Add(list);
            }
            if(j > 0)
            {
                if (group[i][j - 1] == 2 || group[i][j - 1] == 0)
                {
                    group[i][j] = 5;
                    List<List<string>> res = search(i, j - 1);
                    group[i][j] = 0;
                    if (res.Count > 0)
                    {
                        foreach(List<string> r in res)
                        {
                            r.Add("left");
                            result.Add(r);
                        }
                    }
                }
            }
            if (j < group[i].Count - 1)
            {
                if (group[i][j + 1] == 2 || group[i][j + 1] == 0)
                {
                    group[i][j] = 5;
                    List<List<string>> res = search(i, j + 1);
                    group[i][j] = 0;
                    if (res.Count > 0)
                    {
                        foreach (List<string> r in res)
                        {
                            r.Add("right");
                            result.Add(r);
                        }
                    }
                }
            }
            if(i > 0)
            {
                if (group[i - 1][j] == 2 || group[i - 1][j] == 0)
                {
                    group[i][j] = 5;
                    List<List<string>> res = search(i - 1, j);
                    group[i][j] = 0;
                    if (res.Count > 0)
                    {
                        foreach (List<string> r in res)
                        {
                            r.Add("up");
                            result.Add(r);
                        }
                    }
                }
            }
            if(i < group.Count - 1)
            {
                if (group[i + 1][j] == 2 || group[i + 1][j] == 0)
                {
                    group[i][j] = 5;
                    List<List<string>> res = search(i + 1, j);
                    group[i][j] = 0;
                    if (res.Count > 0)
                    {
                        foreach (List<string> r in res)
                        {
                            r.Add("down");
                            result.Add(r);
                        }
                    }
                }
            }
            return result;
        }
    }
}
