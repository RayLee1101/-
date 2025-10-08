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

namespace Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ScriptControl script = new MSScriptControl.ScriptControlClass()
            {
                Language = "javascript"
            };
            if (script.Eval(textBox1.Text + "*" + textBox2.Text).ToString() != textBox3.Text)
            {
                lb_w.Visible = true;
                lb_g.Visible = false;

                lb.Visible = true;
                int m = Convert.ToInt32(textBox1.Text);
                int n = Convert.ToInt32(textBox2.Text);
                lb.Text = "";
                int a = m + n % 10;
                lb.Text += $"(1) {m}+{n % 10}={a}\r\n";
                lb.Text += $"(2) {a}X10={a *= 10}\r\n";
                int b = (m % 10) * (n % 10);
                lb.Text += $"(3) {m % 10}X{n % 10}={b}\r\n";
                lb.Text += $"(4) {a}+{b}={a + b}";
            } else
            {
                lb_w.Visible = false;
                lb_g.Visible = true;
                lb.Visible = false;
            }
        }
    }
}
