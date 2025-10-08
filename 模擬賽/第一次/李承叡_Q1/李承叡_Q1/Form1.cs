using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 李承叡_Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button1.Text = "筆刷";
            mode = true;
            comboBox1.Items.Add("Black");
            comboBox1.Items.Add("Red");
            comboBox1.Items.Add("Blue");
            comboBox1.Items.Add("Green");
            
        }
        public bool mode = true;
        public bool down = false;
        private void button1_Click(object sender, EventArgs e)
        {
            button1.Text = (button1.Text == "筆刷") ? "橡皮擦": "筆刷";
            mode = !mode;
        }
        Pen pen = new Pen(Color.Black);
        Point last = new Point();
        int[] size = new int[] {15,25,50};
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (comboBox1.Text == "Black")
                pen = new Pen(Color.Black, (float)numericUpDown1.Value);
            if (comboBox1.Text == "Red")
                pen = new Pen(Color.Red, (float)numericUpDown1.Value);
            if (comboBox1.Text == "Blue")
                pen = new Pen(Color.Blue, (float)numericUpDown1.Value);
            if (comboBox1.Text == "Green")
                pen = new Pen(Color.Green, (float)numericUpDown1.Value);
            if (comboBox1.Text!="")
            {
                last = new Point(e.X, e.Y);
                down = true;
            }
        }
        
        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            Graphics g = pictureBox1.CreateGraphics();
            if (down)
            {
                if (mode)
                {
                    g.DrawLine(pen,last.X,last.Y,e.X,e.Y);
                }
                else
                {
                    g.DrawLine(new Pen(Color.WhiteSmoke, size[ex]), last.X, last.Y, e.X, e.Y);
                }
                last.X= e.X;
                last.Y= e.Y;
            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            last = new Point();
            down = false;
        }
        public int ex = 0;
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            ex = 0;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ex = 1;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            ex = 2;
        }
    }
}
