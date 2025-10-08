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
        TextBox[] datas;
        Label[] Labels;
        string[] status = { "Ld", "En", "Ih" };

        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            datas = new TextBox[4];
            Labels = new Label[4];
            foreach(Control control in this.Controls)
            {
                if (control is TextBox && control.Tag != null)
                {
                    datas[Convert.ToInt32(control.Tag)] = (TextBox)control;
                } else if (control is Label && control.Tag != null)
                {
                    Labels[Convert.ToInt32(control.Tag)] = (Label)control;
                    ((Label)control).Click += Lable_Click;
                }
            } 
        }

        private void Lable_Click(object sender, EventArgs e)
        {
            int tag = Convert.ToInt32(((Control)sender).Tag);
            Label label = Labels[tag];
            int index = status.ToList().IndexOf(label.Text);
            Labels[tag].Text = status[(index + 1) % status.Length];
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            for (int i = 0; i < 4; i++)
            {
                datas[i].Text = Convert.ToString(random.Next(0, Convert.ToInt32(Math.Pow(2, 7)) + 1), 2).PadLeft(8, '0');
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Labels.ToList().Count(x => x.Text == "En") != 1)
            {
                return;
            }
            int index = Labels.ToList().FindIndex(x => x.Text == "En");
            string data = datas[index].Text;
            for (int i = 0; i< 4; i++)
            {
                if (Labels[i].Text == "Ld")
                {
                    datas[i].Text = data;
                } 
            }
        }
    }
}
