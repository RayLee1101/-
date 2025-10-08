using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace _02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public TextBox[] boxs = new TextBox[] { };
        Random rand = new Random();
        int add = 0,remove = 0;

        private void Form1_Load(object sender, EventArgs e)
        {
            boxs = new TextBox[] { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, };
            int n = rand .Next(0,4);
            boxs[n].Text = rand.Next(1,999).ToString();
            boxs[n + 1].Text = rand.Next(1,999).ToString();
            remove = n;
            add = (remove + 2) % 6;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string num = rand.Next(1, 999).ToString();
            boxs[add].Text = num;
            add = (++add) % 6;
            textBox7.Text = "Added " + num;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox7.Text = "Remove " + boxs[remove].Text;
            boxs[remove].Text = "";
            remove = (++remove) % 6;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
