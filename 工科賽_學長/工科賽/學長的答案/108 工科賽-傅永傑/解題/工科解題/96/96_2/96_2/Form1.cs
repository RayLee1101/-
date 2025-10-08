using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _96_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Queue<int> queue = new Queue<int>();
        int front = -1;
        int rear = -1;
        int now_count = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
            queue.Enqueue(35);
            queue.Enqueue(128);
            now_count = 6;
            front = 3;
            rear = 5;
            Print_Queue();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        void Print_Queue()
        {
            panel1.Controls.Clear();
            for (int i = 0; i < now_count; i++)
            {
                TextBox tb = new TextBox();
                tb.Name = "t" + i.ToString();
                tb.Size = new Size(40, 20);
                tb.Location = new Point(i * 40, 20);
                panel1.Controls.Add(tb);
            }
            int times = front + 1 >= now_count ? 0 : front + 1;
            foreach (var item in queue)
            {
                panel1.Controls["t" + times.ToString()].Text = item.ToString(); 
                times = times + 1 >= now_count ? 0 : times + 1;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            int num = ra.Next(1, 1000);
            rear = rear + 1 >= now_count ? 0 : rear + 1;
            if (rear == front)
            {
                now_count += 6;
                front += 6;
            }
            queue.Enqueue(num);
            txtMessage.Text = $"Added   {num}";
            Print_Queue();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(rear == front)
            {
                txtMessage.Text = "Queue is empty";
                return;
            }
            if(queue.Count <= now_count - 6)
            {
                now_count -= 6;
                if (front > now_count)
                    front -= 6;
                if (rear > now_count)
                    rear -= 6;
            }
            front = front + 1 >= now_count ? 0 : front + 1;
            int num = queue.Dequeue();
            txtMessage.Text = $"Removed   {num}";
            Print_Queue();
        }
    }
}
