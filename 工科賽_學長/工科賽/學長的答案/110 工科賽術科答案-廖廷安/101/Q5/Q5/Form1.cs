using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q5
{
    public partial class Form1 : Form
    {
        int[] init = { 2, 5, 1, 6, 0, 4, 8, 7, 3 };
        int[] goal = { 4, 5, 6, 3, 0, 7, 2, 1, 8 };
        int[] round = { 0, 1, 2, 5, 8, 7, 6, 3 };
        List<string> result;
        int currIndex = 0;
        TextBox[] inits, goals;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            inits = new TextBox[9];
            goals = new TextBox[9];
            for (int i = 0; i < 9; i++)
            {
                TextBox textBox = new TextBox()
                {
                    Height = flowLayoutPanel1.Size.Height / 3,
                    Width = flowLayoutPanel1.Size.Width / 3,
                    Margin = new Padding(0),
                    Multiline = true
                };
                inits[i] = textBox;
                flowLayoutPanel1.Controls.Add(textBox);

                TextBox textBox2 = new TextBox()
                {
                    Height = flowLayoutPanel1.Size.Height / 3,
                    Width = flowLayoutPanel1.Size.Width / 3,
                    Margin = new Padding(0),
                    Multiline = true
                };
                goals[i] = textBox2;
                flowLayoutPanel2.Controls.Add(textBox2);
            }
            Display();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            List<int> range = Enumerable.Range(0, 9).ToList();
            for (int i = 0; i < 9; i++)
            {
                int r = random.Next(0, range.Count);
                init[i] = range[r];
                range.RemoveAt(r);
            }

            range = Enumerable.Range(1, 8).ToList();
            int rr = random.Next(1, range.Count);
            for (int i = 0; i < 8; i++)
            {
                goal[round[i]] = range[(rr + i) % range.Count];
            }
            goal[4] = 0;
            Display();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            result = GetRoad(string.Join("", init), string.Join("", goal));
            if (result.Count == 0)
            {
                lb_steps.Text = "無法到達";
                return;
            }
            timer1.Interval = 16;
            lb_steps.Text = $"Steps: {result.Count}";
            currIndex = 0;
            timer1.Start();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            result = GetRoad(string.Join("", init), string.Join("", goal));
            if (result.Count == 0)
            {
                lb_steps.Text = "無法到達";
                return;
            }
            timer1.Interval = 500;
            lb_steps.Text = $"Steps: {result.Count}";
            currIndex = 0;
            timer1.Start();
        }

        List<string> GetRoad(string input, string goal)
        {
            Queue<List<string>> queue = new Queue<List<string>>();
            queue.Enqueue(new List<string>() { input });
            List<string> history = new List<string>() { input };
            while (queue.Count > 0)
            {
                var list = queue.Dequeue();
                var last = list.Last();
                if (last == goal)
                {
                    return list;
                }
                int index = last.IndexOf("0");
                int[] range = new int[] { index - 1, index + 1, index - 3, index + 3 }.Where(x => x >= 0 && x < last.Length).ToArray();
                for (int i = 0; i < range.Length; i++)
                {
                    List<int> newLast = last.ToCharArray().Select(x => Convert.ToInt32(x.ToString())).ToList();
                    int f = newLast[index];
                    newLast[index] = newLast[range[i]];
                    newLast[range[i]] = f;
                    string res = string.Join("", newLast);
                    if (history.IndexOf(res) != -1)
                    {
                        continue;
                    }
                    history.Add(res);
                    var newList = list.ToList();
                    newList.Add(res);
                    queue.Enqueue(newList);
                }
            }
            return new List<string>();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (currIndex == result.Count)
            {
                timer1.Stop();
                return;
            }
            init = result[currIndex].ToCharArray().Select(x => Convert.ToInt32(x.ToString())).ToArray();
            Display();
            currIndex += 1;
        }

        private void Display()
        {
            for (int i = 0; i < 9; i++)
            {
                inits[i].Text = init[i].ToString() == "0" ? "" : init[i].ToString();
                goals[i].Text = goal[i].ToString() == "0" ? "" : goal[i].ToString();
            }
        }
    }
}
