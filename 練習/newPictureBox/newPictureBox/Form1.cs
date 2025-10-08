using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace newPictureBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PictureBox pb = new PictureBox();
            pb.Location = new Point(75, 50);
            pb.Size = new Size(250, 250);
            pb.BackColor = Color.White;
            pb.Paint += new PaintEventHandler((s, ev) =>
            {
                Graphics g = ev.Graphics;
                g.FillRectangle(new SolidBrush(Color.Blue), new Rectangle(0, 0, 250, 250));
            });
            this.Controls.Add(pb);
            pb.Visible = true;
        }
    }
}
