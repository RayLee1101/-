using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace _09_Q2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Graphics g;
        int n = 8;
        Label[,] label = new Label[8, 8];
        private void Form1_Load(object sender, EventArgs e)
        {
            Color c = Color.Orange;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Label l = new Label();
                    l.AutoSize = false;
                    l.Size = new Size(100, 100);
                    c = c == Color.Orange ? Color.White : Color.Orange;
                    l.BackColor = c;
                    l.Location = new Point(j * 100, i * 100);
                    l.Name = "map" + i.ToString() + j.ToString();
                    panel1.Controls.Add(l);
                    label[j, i] = l;
                }
                c = c == Color.Orange ? Color.White : Color.Orange;
            }
            g = panel1.CreateGraphics();
        }
        Point[] data = new Point[]
        {
            new Point(-1, 2),
            new Point(1, 2),
            new Point(2, 1),
            new Point(2, -1),
            new Point(1, -2),
            new Point(-1, -2),
            new Point(-2, 1),
            new Point(-2, -1),
        };
        List<Point> ans = new List<Point>();
        private void button1_Click(object sender, EventArgs e)
        {
            Point horse = new Point(int.Parse(txtX.Text), int.Parse(txtY.Text));
            for (int i = 0; i < panel1.Controls.Count; i++)
            {
                panel1.Controls[i].Text = "";
                panel1.Controls[i].Visible = false;
            }
            ans = new List<Point>();
            g.Clear(panel1.BackColor);
            Pen c = new Pen(Color.Red, 10);
            ans.Add(horse);
            cellVisits = 0;
            ans = visitNextPosition(horse);
            ans.Reverse();

            // Draw the map
            Brush brush = Brushes.Orange;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    brush = brush == Brushes.Orange ? Brushes.White : Brushes.Orange;
                    g.FillRectangle(brush, j * 100, i * 100, 100, 100);
                }
                brush = brush == Brushes.Orange ? Brushes.White : Brushes.Orange;
            }
            c.Width = 5;
            brush = Brushes.Red;
            for (int i = 1; i < ans.Count; i++)
            {
                g.FillEllipse(brush, ans[i - 1].X * 100 + 45, ans[i - 1].Y * 100 + 45, 10, 10);
                g.DrawString(i.ToString(), label1.Font, Brushes.Black, ans[i - 1].X * 100, ans[i - 1].Y * 100);
                g.DrawString((i + 1).ToString(), label1.Font, Brushes.Black, ans[i].X * 100, ans[i].Y * 100);
                g.DrawLine(c, ans[i - 1].X * 100 + 50, ans[i - 1].Y * 100 + 50, ans[i].X * 100 + 50, ans[i].Y * 100 + 50);
                g.FillEllipse(brush, ans[i].X * 100 + 45, ans[i].Y * 100 + 45, 10, 10);
                brush = brush == Brushes.Red ? Brushes.Blue : Brushes.Red;
                c.Color = c.Color == Color.Red ? Color.Blue : Color.Red;
            }
        }
        int cellVisits = 0;
        List<Point> visitNextPosition(Point now)
        {
            cellVisits++;
            label[now.X, now.Y].Text = cellVisits.ToString();
            var moves = Can_Move(now);
            if(moves.Count == 0)
            {
                return new List<Point>() { new Point(now.X, now.Y) };
            }
            moves = warnsdorff(moves);
            foreach (var item in moves)
            {
                var path = visitNextPosition(item);
                if (path.Count != 0)
                {
                    path.Add(now);
                    return path;
                }
            }
            return new List<Point>();
        }

        List<Point> warnsdorff(List<Point> move)
        {
            Dictionary<Point, int> answer = new Dictionary<Point, int>();
            foreach (var item in move)
            {
                int weight = Can_Move(item).Count;
                answer.Add(item, weight);
            }
            return answer.OrderBy(x => x.Value).Select(x => x.Key).ToList();
        }

        List<Point> Can_Move(Point now)
        {
            List<Point> answer = new List<Point>();
            for (int i = 0; i < data.Length; i++)
            {
                if(
                    now.X + data[i].X >= 0 && now.X + data[i].X <= (n - 1) &&
                    now.Y + data[i].Y >= 0 && now.Y + data[i].Y <= (n - 1) &&
                    label[now.X + data[i].X, now.Y + data[i].Y].Text == ""
                )
                {
                    answer.Add(new Point(now.X + data[i].X, now.Y + data[i].Y));
                }
            }
            return answer;
        }
    }
}
