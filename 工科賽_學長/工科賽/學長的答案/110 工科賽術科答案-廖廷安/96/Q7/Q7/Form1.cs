using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q7
{
    public partial class Form1 : Form
    {
        List<NumericUpDown> numericUpDowns;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            numericUpDowns = new List<NumericUpDown>();
            foreach(Control control in this.Controls)
            {
                if (control is GroupBox)
                {
                    foreach(Control c in control.Controls)
                    {
                        if (c is NumericUpDown)
                        {
                            numericUpDowns.Add((NumericUpDown)c);
                        }
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            numericUpDowns.ForEach(x =>
            {
                x.Value = 0;
            });
            lb_result.Text = "等待客人點餐中";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double sum = numericUpDowns.Sum(x => (double)x.Value * Convert.ToDouble(x.Tag));
            sum *= 1.05d;
            if (sum / 1d >= 0.5)
            {
                sum = Math.Ceiling(sum);
            } else
            {
                sum = Math.Floor(sum);
            }
            lb_result.Text = sum.ToString();
        }
    }
}
