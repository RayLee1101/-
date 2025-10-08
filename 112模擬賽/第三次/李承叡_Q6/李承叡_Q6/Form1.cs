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

namespace 李承叡_Q6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string acc = textBox1.Text;
            string pw = textBox2.Text;
            StreamReader sr = new StreamReader("data.txt");
            string[] lines = sr.ReadToEnd().Split('\n');
            sr.Close();
            int idx = -1;
            for(int i = 0; i< lines.Length; i++)
            { 
                string[] line = lines[i].Split(',');
                if (line[0] == acc && line[1] == pw)
                    idx = i;
            }
            if (idx != -1)
            {
                MessageBox.Show("登入成功");
                Form3 f = new Form3();
                f.id = idx;
                f.Visible = true;
                this.Visible = false;
            }
            else
                MessageBox.Show("登入失敗");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            this.Visible = false;
            f.Visible = true;
        }
    }
}
