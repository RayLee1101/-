using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace _107_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int state = 1;
        lab[] label;
        private void button1_Click(object sender, EventArgs e)
        {
            state = 1;
            Shine();
        }

        private void Shine()
        {
            for (int i = 1; i <= 6; i++)
            {
                Controls["label" + i].Visible = false;
            }
            label[state].l1.Visible = true;
            label[state].l2.Visible = true;
        }

        class lab
        {
            public Label l1;
            public Label l2;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label = new lab[] {
                new lab{
                },
                new lab{
                    l1 = label1,
                    l2 = label6,
                },
                new lab{
                    l1 = label1,
                    l2 = label5,
                },
                new lab{
                    l1 = label1,
                    l2 = label4,
                },
                new lab{
                    l1 = label3,
                    l2 = label4,
                },
                new lab{
                    l1 = label2,
                    l2 = label4,
                },
                new lab{
                    l1 = label1,
                    l2 = label4,
                }
            };
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            state = state + 1 > 6 ? 1 : state + 1;
            Shine();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 6; i++)
            {
                Controls["label" + i].Visible = false;
            }
        }

        private void label1_Paint(object sender, PaintEventArgs e)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddEllipse(new Rectangle(0,0,39,39));
            label1.Region = new Region(gp);
        }

        private void Paint(object sender, PaintEventArgs e)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddEllipse(new Rectangle(0, 0, 39, 39));
            ((Label)sender).Region = new Region(gp);
        }
    }
}
