using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _106_3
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
        Dictionary<string, int> dictionary = new Dictionary<string, int>()
        {
            {  "1111110", 0 },
            {  "0110000", 1 },
            {  "0000110", 1 },
            {  "1101101", 2 },
            {  "1111001", 3 },
            {  "0110011", 4 },
            {  "1011011", 5 },
            {  "1011111", 6 },
            {  "0011111", 6 },
            {  "1110000", 7 },
            {  "1111111", 8 },
            {  "1111011", 9 },
            {  "1110011", 9 },
        };
        private void button1_Click(object sender, EventArgs e)
        {
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            for (int i = 1; i <= 7; i++)
            {
                Controls["q" + i.ToString()].BackColor = ra.Next(0, 2) == 1 ? Color.Red : Color.White;
            }
            textBox1.Text = Check();
        }

        string Check()
        {
            string ans = "";
            for (int i = 1; i <= 7; i++)
            {
                if (Controls["q" + i.ToString()].BackColor == Color.Red)
                    ans += "1";
                else
                    ans += "0";
            }
            if (dictionary.ContainsKey(ans))
                return dictionary[ans].ToString();
            else
                return "非數字";
        }

        private void q3_Click(object sender, EventArgs e)
        {
            Label l = (Label)sender;
            l.BackColor = l.BackColor == Color.Red ? Color.White : Color.Red;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = Check();
        }
    }
}
