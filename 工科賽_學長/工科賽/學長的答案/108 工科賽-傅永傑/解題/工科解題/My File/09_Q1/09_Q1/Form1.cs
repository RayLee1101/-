using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _09_Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            List<List<int>> map = new List<List<int>>();
            string[] data = txtData.Text.Split(new string[] { "\r\n" }, StringSplitOptions.None);
            Point now = new Point();
            int count = 0;
            for (int i = 0; i < data.Length; i++)
            {
                map.Add(new List<int>());
                for (int j = 0; j < data[i].Length; j++)
                {
                    map[i].Add(int.Parse(data[i][j].ToString()));
                    if (data[i][j].ToString() == "1")
                        now = new Point(j, i);
                    if (data[i][j].ToString() != "3")
                        count++;
                }
            }
            ans = new List<List<Point>>();
            Walk(now, new List<Point>(), map, count);
            if (ans.Count == 0)
                txtAns.Text = "無解";
            else
            {
                txtAns.Text = "";
                for (int i = 0; i < ans.Count; i++)
                {
                    txtAns.Text += (i + 1).ToString() + ". " + String.Join(",", ans[i].Select(x => "(" + x.Y.ToString()+ "," + x.X.ToString() + ")")) + Environment.NewLine;
                }
            }
        }
        List<List<Point>> ans = new List<List<Point>>();
        void Walk(Point now, List<Point> walked, List<List<int>> map, int count)
        {
            walked.Add(now);
            if (walked.Count == count)
            {
                if(map[now.Y][now.X] == 2)
                    ans.Add(walked);
                return;
            }
            if (now.X > 0 && map[now.Y][now.X - 1] != 3)
            {
                Point point = new Point(now.X - 1, now.Y);
                if (!walked.Contains(point))
                    Walk(point, new List<Point>(walked), map, count);
            }
            if (now.X < map[now.Y].Count - 1 && map[now.Y][now.X + 1] != 3)
            {
                Point point = new Point(now.X + 1, now.Y);
                if (!walked.Contains(point))
                    Walk(point, new List<Point>(walked), map, count);
            }
            if (now.Y > 0 && map[now.Y - 1][now.X] != 3)
            {
                Point point = new Point(now.X, now.Y - 1);
                if (!walked.Contains(point))
                    Walk(point, new List<Point>(walked), map, count);
            }
            if (now.Y < map.Count - 1 && map[now.Y + 1][now.X] != 3)
            {
                Point point = new Point(now.X, now.Y + 1);
                if (!walked.Contains(point))
                    Walk(point, new List<Point>(walked), map, count);
            }
        }
    }
}
