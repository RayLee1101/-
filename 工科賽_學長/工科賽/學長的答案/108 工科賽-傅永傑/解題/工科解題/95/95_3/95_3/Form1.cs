using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _95_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            g.Clear(Color.White);  
        }
        bool mod = true;
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            mod = ((RadioButton)sender).Checked;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            mod = ((RadioButton)sender).Checked;
        }
        Graphics g;
        private void button1_Click(object sender, EventArgs e)
        {
            g.Clear(Color.White);
            Pen p = new Pen(Color.Red, 1);
            List<PointF> li = new List<PointF>();
            for (int i = 0; i < 361; i++)
            {
                if(mod)
                    li.Add(new PointF(i, 70 * (1 - (float)Math.Sin((double)i / 180 * Math.PI)) + 30));
                else
                    li.Add(new PointF(i, 70 * (1 - (float)Math.Cos((double)i / 180 * Math.PI)) + 30));
            }
            g.DrawLine(Pens.Red, 0, 100, 360, 100);
            g.DrawLine(Pens.Red, 0, 0, 0, 200);
            g.DrawLines(p, li.ToArray());
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            g = p1.CreateGraphics();
        }
    }
}
