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
        TextBox[] textBoxes;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBoxes = new TextBox[6];
            foreach(Control control in this.Controls)
            {
                if (control is TextBox && control.Tag != null)
                {
                    textBoxes[Convert.ToInt32(control.Tag)] = (TextBox)control;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBoxes.Any(x => 
            {
                double value = Convert.ToDouble(x.Text);
                return value < 0 || value > 1;
            }))
            {
                textBox7.Text = "無解";
                return;
            }

            double result = textBoxes.Select(x => Convert.ToDouble(x.Text))
                .Take(3)
                .Select((x, index) => x * Convert.ToDouble(textBoxes[index + 3].Text))
                .Sum();
            textBox7.Text = "在台北市的上班族遲到的機率為: " + result.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBoxes.Any(x =>
            {
                double value = Convert.ToDouble(x.Text);
                return value < 0 || value > 1;
            }))
            {
                textBox7.Text = "無解";
                return;
            }

            double result = textBoxes.Select(x => Convert.ToDouble(x.Text))
                .Take(3)
                .Select((x, index) => x * Convert.ToDouble(textBoxes[index + 3].Text))
                .Sum();
            result = (Convert.ToDouble(textBoxes[2].Text) * Convert.ToDouble(textBoxes[5].Text)) / result;
            textBox7.Text = "如果已知有一個人上班遲到，那他是自己開車的機率為何: " + result.ToString();
        }
    }
}
