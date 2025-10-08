using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _96_7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<TextBox> tb = new List<TextBox>();
        List<NumericUpDown> nu = new List<NumericUpDown>();
        private void Form1_Load(object sender, EventArgs e)
        {
            List<Control> controls = new List<Control>();
            for (int i = 0; i < Controls.Count; i++)
            {
                if (Controls[i].GetType().Name == "GroupBox")
                {
                    for (int j = 0; j < Controls[i].Controls.Count; j++)
                    {
                        controls.Add(Controls[i].Controls[j]);
                    }
                }
            }
            for (int i = 1; i < 38; i++)
            {
                tb.Add((TextBox)controls.Where(x => x.Name == "textBox" + i.ToString()).First());
                nu.Add((NumericUpDown)controls.Where(x => x.Name == "numericUpDown" + i.ToString()).First());
            }
            lblMessage.Text = "等待客人點餐中";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            nu.ForEach(x => x.Value = 0);
            lblMessage.Text = "等待客人點餐中";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            lblMessage.Text = Math.Round(nu.Select((x, index) => (double)x.Value * int.Parse(tb[index].Text)).Sum() * 1.05,MidpointRounding.AwayFromZero).ToString();
        }
    }
}
