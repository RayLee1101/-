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

namespace north_105_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int[][] map;
        private void button1_Click(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader(txtFile.Text);
            string row = "";
            map = new int[int.Parse(txtHeight.Text)][];
            int i = 0;
            txtData.Text = "";
            while((row = sr.ReadLine()) != null)
            {
                map[i] = row.Split(' ').Select(x => int.Parse(x)).ToArray();
                i++;
                txtData.Text += row + Environment.NewLine;
            }
        }
        Point[] move = new Point[]
        {
            new Point(1, 0),
            new Point(-1, 0),
            new Point(1, 1),
            new Point(1, -1),
            new Point(0, 1),
            new Point(0, -1),
            new Point(-1, 1),
            new Point(-1, -1),
        };
        private void button2_Click(object sender, EventArgs e)
        {
            int count = 0;
            for (int i = 0; i < map.Length; i++)
            {
                for (int j = 0; j < map[i].Length; j++)
                {
                    if (map[i][j] == 255)
                    {
                        count++;
                        map[i][j] = count;
                        Search(new Point(i, j), count);
                    }
                }
            }
            txtAns.Text = "";
            for (int i = 0; i < map.Length; i++)
            {
                txtAns.Text += " " + String.Join(" ", map[i]) + Environment.NewLine;
            }
            lblCount.Text = "物件個數=" + count.ToString();
        }
        void Search(Point now, int count)
        {
            for (int i = 0; i < move.Length; i++)
            {
                Point new_point = new Point(now.X + move[i].X, now.Y + move[i].Y);
                if (new_point.X == map.Length || new_point.X < 0 || new_point.Y < 0 || new_point.Y == map[0].Length)
                    continue;
                if(map[new_point.X][new_point.Y] == 255)
                {
                    map[new_point.X][new_point.Y] = count;
                    Search(new_point, count);
                }
            }   
        }
    }
}
