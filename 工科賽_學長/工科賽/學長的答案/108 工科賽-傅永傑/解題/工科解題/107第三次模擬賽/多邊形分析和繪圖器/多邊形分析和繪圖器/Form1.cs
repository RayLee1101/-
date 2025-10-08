using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace 多邊形分析和繪圖器
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = p1.CreateGraphics();
            g.Clear(Color.White);
            g.DrawLine(Pens.Blue, 300, 0, 300, 600);
            g.DrawLine(Pens.Blue, 0, 300, 600, 300);
            string[][] data = txtData.Text.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries).Select(x => Regex.Replace(x, "[\\s]+", "").Split(',')).ToArray();
            List<Line> lines = new List<Line>();
            List<Point> allpoint = new List<Point>();
            for (int i = 0; i < data.Length; i++)
            {
                lines.Add(new Line(new List<Point>() { new Point(int.Parse(data[i][0]), int.Parse(data[i][1])), new Point(int.Parse(data[i][2]), int.Parse(data[i][3])) }));
                allpoint.Add(new Point(int.Parse(data[i][0]), int.Parse(data[i][1])));
                allpoint.Add(new Point(int.Parse(data[i][2]), int.Parse(data[i][3])));
            }
            for (int i = 0; i < lines.Count; i++)
            {
                g.DrawLine(Pens.Black, new Point(300 + lines[i].point[0].X, 300 - lines[i].point[0].Y), new Point(300 + lines[i].point[1].X, 300 - lines[i].point[1].Y));
            }
            ans = new List<int>();
            while (lines.Count != 0)
            {
                Line line = lines[0];
                lines.RemoveAt(0);
                Search(ref lines, 1, new List<Point>(line.point));
            }
            if (ans.Count == 0)
                lblAns.Text = "無解";
            else
            {
                lblAns.Text = "結果：";
                var list = ans.GroupBy(x => x).ToArray();
                for (int i = 0; i < list.Length; i++)
                {
                    lblAns.Text += " " + list[i].Count().ToString() + "個" + list[i].Key.ToString() + (list[i].Key == 3 ? "角" : "邊") + "形";
                }
            }
        }
        List<int> ans = new List<int>();
        void Search(ref List<Line> lines, int count, List<Point> list)
        {
            if(lines.Count == 0)
            {
                if (count > 2)
                    ans.Add(count);
                return;
            }
            int times = 0;
            for (int i = 0; i < lines.Count; i++)
            {
                Line line = lines[i];
                for (int j = 0; j < line.point.Count; j++)
                {
                    if(list.Contains(line.point[j]))
                    {
                        list.Remove(line.point[j]);
                        list.Add(line.point[j == 1 ? 0 : 1]);
                        lines.RemoveAt(i);
                        i -= 1;
                        Search(ref lines, count + 1, new List<Point>(list));
                        times += 1;
                        break;
                    }
                }
            }
            if (times == 0)
                if (count > 2)
                    ans.Add(count);
        }
        class Line
        {
            public List<Point> point;
            public Line(List<Point> point)
            {
                this.point = point;
            }
        }
    }
}
