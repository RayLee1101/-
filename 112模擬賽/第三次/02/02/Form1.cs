using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public List<string> items = new List<string>();

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text != "")
            {
                items.Add(textBox1.Text);
                MessageBox.Show($"{textBox1.Text}. 新增成功");
                chart1.Series[0].Points.AddXY(chart1.Series[0].Points.Count + 1, 1);
                textBox1.Text = "";
            }
            item_change();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(listBox1.SelectedItem != null)
            {
                items.RemoveAt(listBox1.SelectedIndex);
                chart1.Series[0].Points.RemoveAt(chart1.Series[0].Points.Count - 1);
                MessageBox.Show("刪除成功");
            }
            item_change();
        }

        public void item_change()
        {
            listBox1.Items.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                listBox1.Items.Add((i + 1) + ". " + items[i]);
            }
            listBox1.Refresh();
        }

        Timer timer;
        public int n = 0, num = 0;
        private void button3_Click(object sender, EventArgs e)
        {
            if(items.Count > 0)
            {
                n = 0;
                Random random = new Random();
                num = random.Next(1080, 1800);
                timer = new Timer();
                timer.Interval = 50;
                timer.Tick += rotate;
                timer.Start();
            }
            else
            {
                MessageBox.Show(" 尚未有任何資料");
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.FillPolygon(new SolidBrush(Color.Red), new Point[] { new Point(0,15), new Point(30,0), new Point(30,30) });
        }

        public void rotate(object sender, EventArgs e)
        {
            if(n <= num)
            {
                chart1.Series[0].CustomProperties = $"PieStartAngle={(n += 10) % 360}";
            }
            else
            {
                timer.Stop();
                int res = (360 - num % 360) / (360 / items.Count);
                MessageBox.Show($"{res + 1}. {items[res]}");
            }
        }
    }
}
