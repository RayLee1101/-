using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q6
{
    public partial class Form1 : Form
    {
        TextBox[,] textBoxes;

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            int count = Convert.ToInt32(textBox1.Text);
            textBoxes = new TextBox[count, 2];
            flowLayoutPanel1.Controls.Clear();
            Panel panel = new Panel()
            {
                Width = flowLayoutPanel1.Size.Width,
            };
            flowLayoutPanel1.Controls.Add(panel);
            Label label = new Label()
            {
                Text = $"請輸入m1~m{count}的矩陣大小<維度>：",
                AutoSize = false,
                Width = panel.Size.Width,
                Height = panel.Size.Height,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(label);
            for (int i = 0; i < count; i++)
            {
                Panel p = new Panel()
                {
                    Width = flowLayoutPanel1.Size.Width - 4,
                    BorderStyle = BorderStyle.Fixed3D,
                    Height = 24
                };
                Label l = new Label()
                {
                    Text = $"m{i + 1}的矩陣大小：",
                    AutoSize = false,
                    Width = p.Size.Width / 2,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                p.Controls.Add(l);
                TextBox text1 = new TextBox()
                {
                    Width = p.Size.Width / 4,
                    Height = 24,
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    BorderStyle = BorderStyle.Fixed3D
                };
                TextBox text2 = new TextBox()
                {
                    Width = p.Size.Width / 4,
                    Height = 24,
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    BorderStyle = BorderStyle.Fixed3D
                };
                p.Controls.Add(text1);
                p.Controls.Add(text2);
                textBoxes[i, 0] = text1;
                textBoxes[i, 1] = text2;
                flowLayoutPanel1.Controls.Add(p);
            }
        }
    }
}
