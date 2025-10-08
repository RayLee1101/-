using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q1
{
    public partial class Form1 : Form
    {
        Control[] controls;
        int[,] lights =
        {
            {1, 0,0,0,0,1 },
            {1,0,0,0,1,0 },
            {1,0,0,1,0,0 },
            {0,0,1,1,0,0 },
            {0,1,0,1,0,0 },
            {1,0,0,1,0,0 }
        };
        int status = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            controls = new Control[6];
            Brush[] colors = { Brushes.Red, Brushes.Orange, Brushes.Green };
            foreach (Control control in this.Controls)
            {
                if (control is PictureBox)
                {
                    controls[Convert.ToInt32(control.Tag) - 1] = ((PictureBox)control);
                    Bitmap bitmap = new Bitmap(32, 32);
                    Graphics graphics = Graphics.FromImage(bitmap);
                    int index = (Convert.ToInt32(control.Tag) - 1) % 3;
                    graphics.FillEllipse(colors[index], 4, 4, 24, 24);
                    ((PictureBox)control).Image = bitmap;
                    ((PictureBox)control).Visible = false;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            status = 0;
            Light();
        }

        private void Light()
        {
            foreach(var control in controls)
            {
                if (lights[status, Convert.ToInt32(control.Tag) - 1] == 1)
                {
                    control.Visible = true;
                } else
                {
                    control.Visible = false;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (status == -1)
            {
                return;
            }
            status = (status + 1) % 6;
            Light();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            status = -1;
            foreach (var control in controls)
            {
                control.Visible = false;
            }
        }
    }
}
