using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace 李承叡_Q6
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        public int id = 0;
        private void Form3_Load(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            StreamReader sr = new StreamReader("data.txt");
            string[] lines = sr.ReadToEnd().Split('\n')[id].Split(',');
            label3.Text = lines[0];
            label4.Text = lines[2];

            if (lines[3] != "")
            {
                byte[] bytes = Convert.FromBase64String(lines[3]);
                Image image;
                using(MemoryStream ms = new MemoryStream(bytes))
                    image = Image.FromStream(ms);
                pictureBox1.Image = image;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox1.Size = new Size(200, 200);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("登出成功");
            Form1 f = new Form1();
            f.Visible = true;
            this.Visible = false;
        }
    }
}
