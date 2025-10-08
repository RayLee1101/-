using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int[,] map = new int[4, 4];
            foreach(Control c in this.Controls)
            {
                if (c.Name.StartsWith("textBox"))
                {
                    int id = Convert.ToInt32(c.Name.Replace("textBox", ""))-1;
                    int x = id / 4;
                    int y = id % 4;
                    string s = c.Text;
                    if (s.IndexOf(",") == -1 && s.Length == 1)
                    {
                        map[x, y] = Convert.ToInt32(s);
                    }
                    else
                    {
                        label1.Text = "錯誤";
                        return;
                    }
                }
            }


            for (int x = 0; x <= 3; x++)
            {
                for (int y = 0; y <= 3; y++)
                {
                    int n = map[x, y];
                    if (!c(map, x, y, n))
                    {
                        label1.Text = "錯誤";
                        return;
                    }
                }
            }
            label1.Text = "正確";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[,] map = new int[4, 4];
            List<int>[,] tip = new List<int>[4, 4];
            Control[,] texts = new Control[4,4];
            foreach (Control c in this.Controls)
            {
                if (c.Name.StartsWith("textBox"))
                {
                    int id = Convert.ToInt32(c.Name.Replace("textBox", "")) - 1;
                    int x = id / 4;
                    int y = id % 4;
                    string s = c.Text;
                    texts[x, y] = c;
                    if (s.IndexOf(",") == -1 && s.Length == 1)
                    {
                        map[x, y] = Convert.ToInt32(s);
                        tip[x, y] = null;
                    }
                    else
                    {
                        map[x, y] = -1;
                        tip[x, y] = new List<int>() { 1, 2, 3, 4 };
                    }
                }
            }

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 0; y <= 3; y++)
                {
                    if (map[x, y] != -1)
                    {
                        int n = map[x, y];
                        remove(map, tip, x, y, n);
                    }
                }
            }

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 0; y <= 3; y++)
                {
                    if (map[x, y] == -1)
                    {
                        texts[x, y].Text = String.Join(",",tip[x,y]);
                    }
                }
            }
        }

        public void remove(int[,] map, List<int>[,] tip, int dx,int dy,int n)
        {
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 0; y <= 3; y++)
                {
                    if (map[x,y] == -1)
                    {
                        if (dx == x || dy == y || x / 2 == dx / 2 && y / 2 == dy / 2)
                        {
                            tip[x, y].Remove(n);
                        }
                    }
                }
            }
        }

        public bool c(int[,] map, int dx, int dy, int n)
        {
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 0; y <= 3; y++)
                {
                    if (x == dx && y == dy)
                    {
                        continue;
                    }
                    if (dx == x || dy == y || x / 2 == dx / 2 && y / 2 == dy / 2)
                    {
                        if (map[x, y] == n)
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }
    }
}
