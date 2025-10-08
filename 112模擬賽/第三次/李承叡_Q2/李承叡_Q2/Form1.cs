using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 李承叡_Q2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            item.Add("麥當勞");
            draw();

        }
        public Color[] colors = new Color[] { Color.Blue, Color.Azure, Color.Aqua, Color.Yellow, Color.Gray, Color.Green };
        public List<string> item = new List<string>();
        public int d = 0;
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.FillPie(new SolidBrush(Color.Blue), new Rectangle(25, 25, 400, 400), 0, 360);
        }

        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.FillPolygon(Brushes.Red, new Point[] { new Point(0, 15), new Point(30, 0), new Point(30, 30) });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            item.Add(textBox2.Text);
            MessageBox.Show($"{textBox2.Text} 新增成功");
            textBox2.Text = "";
            draw();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                string select = listBox1.SelectedItem.ToString();
                int index = listBox1.FindString(select);
                if(index != -1)
                {
                    MessageBox.Show("刪除成功");
                    item.RemoveAt(index);
                }
            }
            draw();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            d = rand.Next(0, 360);
        }
        public void draw()
        {
            listBox1.Items.Clear();
            for(int i = 0; i < item.Count;i++)
                listBox1.Items.Add((i + 1) + ". " + item[i].ToString());
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            g.TranslateTransform(pictureBox1.Width / 2, pictureBox1.Height / 2);
            g.RotateTransform(d);
            for (int i = 0; i < listBox1.Items.Count; i++)
                g.FillPie(new SolidBrush(colors[i]), new Rectangle(-200, -200, 400, 400),i * 360 / listBox1.Items.Count, 360 / listBox1.Items.Count);
        }
    }
}
