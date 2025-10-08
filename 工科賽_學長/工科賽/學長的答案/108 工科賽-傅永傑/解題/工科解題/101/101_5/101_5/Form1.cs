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
using System.Diagnostics;

namespace _101_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }
        List<int> state = new List<int>();
        int[] answer = new int[9];
        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i <= 8; i++)
            {
                TextBox l = new TextBox();
                l.Font = lblStep.Font;
                l.Multiline = true;
                l.Size = new Size(40, 40);
                l.BorderStyle = BorderStyle.FixedSingle;
                l.Name = "p1_" + i.ToString();
                l.TextAlign = HorizontalAlignment.Center;
                l.Location = new Point((int)(40 * (Math.Floor((double)i % 3))), (int)(40 * (Math.Floor((double)i / 3))));
                p1.Controls.Add(l);
            }
            for (int i = 0; i <= 8; i++)
            {
                TextBox l = new TextBox();
                l.Font = lblStep.Font;
                l.Multiline = true;
                l.Size = new Size(40, 40);
                l.BorderStyle = BorderStyle.FixedSingle;
                l.Name = "p2_" + i.ToString();
                l.TextAlign = HorizontalAlignment.Center;
                l.Location = new Point((int)(40 * (Math.Floor((double)i % 3))), (int)(40 * (Math.Floor((double)i / 3))));
                p2.Controls.Add(l);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            state = new List<int>();
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            List<int> data = new List<int>(){ 1, 2, 3, 4, 5, 6, 7, 8, 0 };
            for (int i = 0; i < 9; i++)
            {
                int num = data[ra.Next(0, data.Count)];
                state.Add(num);
                data.Remove(num);
            }
            for (int i = 0; i <= 8; i++)
            {
                p1.Controls["p1_" + i.ToString()].Text = "";
                if (state[i].ToString() != "0")
                {
                    p1.Controls["p1_" + i.ToString()].Text = state[i].ToString();
                }
            }
            data = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 0 };
            answer = new int[9];
            for (int i = 0; i < 9; i++)
            {
                int num = data[ra.Next(0, data.Count)];
                answer[i] = num;
                data.Remove(num);
            }
            for (int i = 0; i <= 8; i++)
            {
                p2.Controls["p2_" + i.ToString()].Text = "";
                if (answer[i].ToString() != "0")
                {
                    p2.Controls["p2_" + i.ToString()].Text = answer[i].ToString();
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Run(100);
        }

        void Run(int interval)
        {
            state = new List<int>();
            for (int i = 0; i <= 8; i++)
            {
                state.Add(Convert.ToInt32(p1.Controls["p1_" + i.ToString()].Text == "" ? "0" : p1.Controls["p1_" + i.ToString()].Text));
            }
            answer = new int[9];
            for (int i = 0; i <= 8; i++)
            {
                answer[i] = Convert.ToInt32(p2.Controls["p2_" + i.ToString()].Text == "" ? "0" : p2.Controls["p2_" + i.ToString()].Text);
            }
            Stopwatch sw = new Stopwatch();
            sw.Start();
            List<Node> walk = Walking(state.ToArray());
            sw.Stop();
            if(walk == null)
            {
                lblStep.Text = sw.ElapsedMilliseconds.ToString() + " Can't Walk";
                return;
            }
            
            Timer timer = new Timer();
            timer.Interval = interval;
            lblStep.Text = sw.ElapsedMilliseconds.ToString() + " " + walk.Count.ToString();
            int index = 0;
            timer.Tick += (s, eve) =>
            {
                if (index > walk.Count - 1)
                {
                    timer.Stop();
                    return;
                }
                Node now = walk[index];
                for (int i = 0; i <= 8; i++)
                {
                    p1.Controls["p1_" + i.ToString()].Text = "";
                    if (now.map[i].ToString() != "0")
                        p1.Controls["p1_" + i.ToString()].Text = now.map[i].ToString();
                }
                index += 1;
            };
            timer.Start();
        }

        List<Node> Walking(int[] source)
        {
            Queue<Node> queue = new Queue<Node>();
            SortedList<string, bool> book = new SortedList<string, bool>();
            Node start = new Node(source, null);
            Node end = new Node(answer, null);
            queue.Enqueue(start);
            book.Add(start.ToOther(), true);
            while(queue.Count != 0)
            {
                Node now = queue.Dequeue();
                if (now.ToOther() == end.ToOther())
                {
                    List<Node> re = new List<Node>();
                    while(now.father != null)
                    {
                        re.Add(now);
                        now = now.father;
                    }
                    re.Reverse();
                    return re;
                }
                List<Node> next = GetNext(now);
                next.ForEach(x =>
                {
                    if (!book.Keys.Contains(x.ToOther()))
                    {
                        queue.Enqueue(x);
                        book.Add(x.ToOther(), true);
                    }
                });
            }
            return null;
        }

        List<Node> GetNext(Node now)
        {
            int index = Array.IndexOf(now.map.ToArray(), 0);
            int col = index % 3;
            int row = index / 3;
            List<Node> re = new List<Node>();
            int[] next;
            if(row != 0)
            {
                next = (int[])now.map.Clone();
                Change(ref next, index, index - 3);
                re.Add(new Node(next, now));
            }
            if (row != 2)
            {
                next = (int[])now.map.Clone();
                Change(ref next, index, index + 3);
                re.Add(new Node(next, now));
            }
            if (col != 0)
            {
                next = (int[])now.map.Clone();
                Change(ref next, index, index - 1);
                re.Add(new Node(next, now));
            }
            if (col != 2)
            {
                next = (int[])now.map.Clone();
                Change(ref next, index, index + 1);
                re.Add(new Node(next, now));
            }
            return re;
        }
        static void Change(ref int[] next, int s1, int s2)
        {
            int s = next[s1];
            next[s1] = next[s2];
            next[s2] = s;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Run(500);
        }
    }
    public class Node
    {
        public int[] map;
        public Node father = null;
        public Node(int[] map, Node father)
        {
            this.map = map;
            this.father = father;
        }
        public string ToOther()
        {
            return String.Join("", this.map);
        }
    }
}
