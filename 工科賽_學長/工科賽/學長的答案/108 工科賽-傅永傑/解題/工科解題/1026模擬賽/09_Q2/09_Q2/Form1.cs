using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _09_Q2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int maxx = 0;
        int maxy = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            string[] dd = txtData.Text.Split(new string[]{ "\r\n" }, StringSplitOptions.RemoveEmptyEntries).ToArray();
            maxx = dd[0].Length;
            maxy = dd.Length;
            map = new int[dd[0].Length, dd.Length];
            List<Point> ans = new List<Point>();
            for (int i = 0; i < dd.Length; i++)
            {
                for (int j = 0; j < dd[i].Length; j++)
                {
                    map[j, i] = int.Parse(dd[i][j].ToString());
                    if (map[j, i] != 0)
                        ans.Add(new Point(j, i));
                }
            }
            List<List<Point>> an = new List<List<Point>>();
            int count = 0;
            while (ans.Count != 0)
            {
                Point first = ans.First();
                if (an.Any(y => y.Any(x => Math.Abs(x.X - first.X) <= 1 && Math.Abs(x.Y - first.Y) <= 1)))
                {
                    an.Where(y => y.Any(x => Math.Abs(x.X - first.X) <= 1 && Math.Abs(x.Y - first.Y) <= 1)).First().Add(first);
                    ans.RemoveAt(0);
                    count = 0;
                }
                else
                {
                    ans.RemoveAt(0);
                    count += 1;
                    if (count > ans.Count)
                    {
                        an.Add(new List<Point>() { first });
                        count = 0;
                    }
                    else
                        ans.Add(first);
                }
            }
            txtAns.Text = an.Count.ToString() + Environment.NewLine;
            foreach (var item in an)
            {
                txtAns.Text += item.Sum(x => map[x.X, x.Y]) + Environment.NewLine;
            }
        }
        Point[] data = new Point[] 
        { 
            new Point(1,0),
            new Point(0,1),
            new Point(-1,0),
            new Point(0,-1),
            new Point(-1,-1),
            new Point(1,1),
            new Point(1,-1),
            new Point(-1,1),
        };
        int[,] map = new int[20, 30];
    }
}
