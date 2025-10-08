using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace 可移動智慧盤
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txt1 = new TextBox[] { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox7, textBox8, textBox9 };
            txt2 = new TextBox[] { textBox10, textBox11, textBox12, textBox13, textBox14, textBox15, textBox16, textBox17, textBox18 };
            
        }
        TextBox[] txt1;
        TextBox[] txt2;
        private void button1_Click(object sender, EventArgs e)
        {
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            int[] data = Enumerable.Range(0, 9).OrderBy(x => ra.Next(0, 10)).ToArray();
            for (int i = 0; i < txt1.Length; i++)
            {
                if (data[i] != 0)
                    txt1[i].Text = data[i].ToString();
                else
                    txt1[i].Text = "";
            }
            data = Enumerable.Range(0, 9).OrderBy(x => ra.Next(0, 10)).ToArray();
            data = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 0 };
            for (int i = 0; i < txt2.Length; i++)
            {
                if (data[i] != 0)
                    txt2[i].Text = data[i].ToString();
                else
                    txt2[i].Text = "";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Run(500);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Run(100);
        }
        int[][] direction = new int[][]
        {
            new int[] { 1, 3 },
            new int[] { 0,2,4 },
            new int[] { 1,5 },
            new int[] { 0,4,6 },
            new int[] { 1,3,5,7 },
            new int[] { 2,4,8 },
            new int[] { 3,7 },
            new int[] { 4,6,8 },
            new int[] { 5,7 },
        };
        List<string> ans = new List<string>();
        void Run(int seconds)
        {
            string target = txt2.Select(x => x.Text == "" ? "0" : x.Text).Aggregate((a, b) => a + b);
            string state = txt1.Select(x => x.Text == "" ? "0" : x.Text).Aggregate((a, b) => a + b);
            Stopwatch sw = new Stopwatch();
            sw.Start();
            Queue<Puzzle> queue = new Queue<Puzzle>();
            queue.Enqueue(new Puzzle(null, state));
            SortedList<string, bool> list = new SortedList<string, bool>();
            ans = new List<string>();
            list.Add(state, true);
            while(queue.Count != 0)
            {
                Puzzle puzzle = queue.Dequeue();
                if(puzzle.state.Equals(target))
                {
                    while(puzzle.father != null)
                    {
                        ans.Add(puzzle.state);
                        puzzle = puzzle.father;
                    }
                    ans.Reverse();
                    break;
                }
                int zero = puzzle.state.IndexOf("0");
                foreach (var item in direction[zero])
                {
                    string next = swap(puzzle.state, zero, item);
                    if (list.Keys.Contains(next))
                        continue;
                    list.Add(next, true);
                    Puzzle new_puzzle = new Puzzle(puzzle, next);
                    queue.Enqueue(new_puzzle);   
                }
            }
            sw.Stop();
            if(ans.Count == 0)
            {
                lblStep.Text = sw.ElapsedMilliseconds.ToString() + " 無法解決";
                return;
            }
            else
            {
                lblStep.Text = sw.ElapsedMilliseconds.ToString() + $" 需要步數:{ans.Count}";
            }
            count = 0;
            timer.Interval = seconds;
            timer.Start();
        }
        int count = 0;
        private void Timer_Tick(object sender, EventArgs e)
        {
            if(count == ans.Count)
            {
                timer.Stop();
                return;
            }
            for(int i = 0; i < txt1.Length; i ++)
            {
                txt1[i].Text = "";
                if (ans[count][i] != '0')
                    txt1[i].Text = ans[count][i].ToString();                 
            }
            count++;
        }

        string swap(string state, int a, int b)
        {
            StringBuilder sb = new StringBuilder(state);
            char temp = sb[a];
            sb[a] = sb[b];
            sb[b] = temp;
            return sb.ToString();
        }

        class Puzzle
        {
            public string state;
            public Puzzle father;
            public Puzzle(Puzzle father, string state)
            {
                this.state = state;
                this.father = father;
            }
        }
    }
}
