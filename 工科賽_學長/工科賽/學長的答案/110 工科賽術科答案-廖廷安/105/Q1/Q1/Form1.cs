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
        string[] bases = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int ten = Convert.ToInt32(textBox1.Text);
            int baseNum = Convert.ToInt32(textBox2.Text);
            List<string> result = new List<string>();
            int d = 0;
            while(ten != 0)
            {
                d = Math.Abs(ten % baseNum);
                result.Add(bases[d]);
                ten = (ten - d) / baseNum;
            }
            result.Reverse();
            textBox3.Text = String.Join(" ", result);
        }
    }
}
