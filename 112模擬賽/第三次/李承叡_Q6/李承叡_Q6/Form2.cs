using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Drawing2D;

namespace 李承叡_Q6
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        public string[] data = new string[4];
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string path = openFileDialog.FileName;
                byte[] images = File.ReadAllBytes(path);
                string base64 = Convert.ToBase64String(images);
                data[3] = base64;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            data[2] = textBox1.Text;
            data[0] = textBox2.Text;
            data[1] = textBox3.Text;
            StreamReader sr = new StreamReader("data.txt");
            string[] lines = sr.ReadToEnd().Split('\n');
            sr.Close();
            bool save = true;
            foreach(string line in lines)
            {
                string[] d = line.Split(',');
                if (d[0] == data[0])
                    save = false;
            }
            if(save)
            {
                StreamWriter sw = new StreamWriter("data.txt", true);
                sw.WriteLine(string.Join(",", data));
                sw.Close();
                MessageBox.Show("註冊成功");
                Form1 f = new Form1();
                this.Visible = false;
                f.Visible = true;
            }
            else
            {
                MessageBox.Show("註冊失敗");
            }
        }
    }
}
