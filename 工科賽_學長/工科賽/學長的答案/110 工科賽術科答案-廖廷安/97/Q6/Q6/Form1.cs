using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MSScriptControl;

namespace Q6
{
    public partial class Form1 : Form
    {
        string curr = "";
        int status = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach(Control control in this.Controls)
            {
                if (control is Button && control.Tag != null && control.Tag.ToString() != "")
                {
                    ((Button)control).Click += Form1_Click;
                }
            }
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            textBox1.Text += ((Button)sender).Text;
        }

        private void Clear()
        {
            curr = textBox1.Text;
            textBox1.Text = "";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Clear();
            status = 1;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Clear();
            status = 2;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Clear();
            status = 3;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Clear();
            status = 4;
        }

        private void button19_Click(object sender, EventArgs e)
        {
            string a = "";
            switch(status)
            {
                case 1:
                    a = "+";
                    break;
                case 2:
                    a = "*";
                    break;
                case 3:
                    a = "-";
                    break;
                case 4:
                    a = "/";
                    break;
            }

            MSScriptControl.ScriptControl scriptControl = new MSScriptControl.ScriptControlClass()
            {
                Language = "javascript"
            };

            string result = scriptControl.Eval($"{curr}{a}{textBox1.Text}").ToString();
            textBox1.Text = result;
            curr = "";

            status = 0;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double input = Convert.ToDouble(textBox1.Text);
            textBox1.Text = Math.Log10(input).ToString(); ;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            status = 0;
            curr = "";
            textBox1.Text = "0";
        }
    }
}
