using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics graphics = pictureBox1.CreateGraphics();
            int num1 = Convert.ToInt32(textBox1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);
            for (int i = 0; i < num1 / 10; i++)
            {
                Pen pen = new Pen(Color.Red);
                graphics.DrawLine(pen, 220 + i * 10 + 5, 10 + i * 10 - 5, 10 + i * 10 - 5, 220 + i * 10 + 5);
            }
            for (int i = 0; i < num1 % 10; i++)
            {
                Pen pen = new Pen(Color.Red);
                graphics.DrawLine(pen, 230 - i * 10 - 5, 440 - i * 10 + 5, 440 - i * 10 + 5, 230 - i * 10 - 5);
            }
            for (int i = 0; i < num2 / 10; i++)
            {
                Pen pen = new Pen(Color.Blue);
                graphics.DrawLine(pen, 230 + i * 10 + 5, 450- (10 + i * 10) + 5, 10 + i * 10 - 5, 450 - (230 + i * 10) - 5);
            }
            for (int i = 0; i < num2 % 10; i++)
            {
                Pen pen = new Pen(Color.Blue);
                graphics.DrawLine(pen, 450 - (230 + i * 10) - 5, 10 + i * 10 - 5, 450 - (10 + i * 10) + 5, 230 + i * 10 + 5);
            }
        }
    }
}
