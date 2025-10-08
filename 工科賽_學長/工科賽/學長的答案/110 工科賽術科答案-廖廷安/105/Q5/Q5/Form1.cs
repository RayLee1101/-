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
        TextBox[] textBoxes;
        int[] times;

        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            string[] words = new string[4];
            string word = "qwertyuiopasdfghjklzxcvbnm";
            for (int i = 0; i < 4; i++)
            {
                textBoxes[i].Text = random.Next(1, 1000).ToString();
                words[i] = word.Substring(random.Next(0, word.Length), 1);
            }

            textBox1.Text = words[0];
            textBox2.Text = words[1];
            textBox3.Text = words[2];
            textBox4.Text = words[3];

            textBox10.Text = "";
            textBox12.Text = "";
            textBox13.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            times = new int[4];
            foreach (TextBox item in textBoxes)
            {
                times[Convert.ToInt32(item.Tag)] = Convert.ToInt32(item.Text);
            }
            double origin = 2 * times.Sum() * 1.0f;
            textBox12.Text = origin.ToString();

            var list = times.ToList();
            list = list.OrderBy(x => x).ToList();
            MyNode left = new MyNode()
            {
                Value = list[0]
            };
            MyNode right = new MyNode()
            {
                Value = list[1]
            };
            MyNode myNode = new MyNode()
            {
                Value = left.Value + right.Value,
                Left = left,
                Right = right
            };
            list.RemoveRange(0, 2);
            while (list.Count != 0)
            {
                MyNode myNode1 = new MyNode()
                {
                    Value = list.First()
                };
                list.RemoveAt(0);
                if (myNode.Value > myNode1.Value)
                {
                    var c = myNode;
                    myNode = new MyNode()
                    {
                        Value = c.Value + myNode1.Value,
                        Left = myNode1,
                        Right = c
                    };
                }
                else
                {
                    var c = myNode;
                    myNode = new MyNode()
                    {
                        Value = c.Value + myNode1.Value,
                        Left = c,
                        Right = myNode1
                    };
                }
            }

            List<int> result = DFS(myNode);
            double h = result.Aggregate(0f, (curr, next) => curr + next) ;
            textBox10.Text = h.ToString();
            textBox13.Text = (origin / h * 1.0f).ToString("0.0000");
        }

        private List<int> DFS(MyNode myNode, int level = 0)
        {
            List<int> result = new List<int>();
            if (times.ToList().IndexOf(myNode.Value) != -1)
            {
                result.Add(level * myNode.Value);
            }
            if (myNode.Left != null)
            {
                result.AddRange(DFS(myNode.Left, level + 1));
            }
            if (myNode.Right != null)
            {
                result.AddRange(DFS(myNode.Right, level + 1));
            }
            return result;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBoxes = new TextBox[4];
            foreach (Control control in this.Controls)
            {
                if (control is TextBox && ((TextBox)control).Tag != null)
                {
                    textBoxes[Convert.ToInt32(control.Tag)] = ((TextBox)control);
                }
            }
        }
    }

    class MyNode
    {
        public int Value { get; set; }
        public int Bit { get; set; }
        public MyNode Left { get; set; }
        public MyNode Right { get; set; }
    }
}
