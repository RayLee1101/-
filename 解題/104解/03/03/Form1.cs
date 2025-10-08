using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int S = 0;
        public int[] E = new int[8];
        public int[] M = new int[23];
        private void button1_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            S = random.Next(0,2);
            for (int i = 0; i < 8; i++)
                E[i] = (random.Next(0,2) == 1) ? 1: 0;
            for (int i = 0; i < 23; i++)
                M[i] = (random.Next(0, 2) == 1) ? 1 : 0;
            textBox1.Text = S.ToString();
            textBox2.Text = string.Join("", E);
            textBox3.Text = string.Join("", M);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double _s = (textBox1.Text == "1") ? -1: 1;
            double _e = Convert.ToInt32(textBox2.Text,2) - 127;
            double _m = 1;
            char[] s = textBox3.Text.ToCharArray();
            for(int i = 0; i < s.Length; i++)
            {
                if (s[i] == '1')
                    _m += Math.Pow(2, -1 * (i + 1));
            }
            double result = _s * _m * Math.Pow(2,_e);
            textBox4.Text = result.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
