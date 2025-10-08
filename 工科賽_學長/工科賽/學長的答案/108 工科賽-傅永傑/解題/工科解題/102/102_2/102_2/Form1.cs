using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _102_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            lblreal.Text = (ra.NextDouble() * 10000).ToString("0.000000");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double data = Convert.ToDouble(lblreal.Text);
            string right = "";
            int[] num = data.ToString().Split('.').Select(x => Convert.ToInt32(x)).ToArray();
            int integer = num[0];
            double fraction = data - integer;
            string left = Convert.ToString(integer, 2);
            while (fraction != 0d && right.Length != 10)
            {
                right += Math.Floor(fraction * 2).ToString();
                fraction = (fraction * 2) - Math.Floor(fraction * 2);
            }
            lblbinary.Text = left + "." + right;
            lblfinal.Text = left + "." + right.TrimEnd('0');
        }
    }
}
