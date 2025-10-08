using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q2
{
    public partial class Form1 : Form
    {
        List<string> data = new List<string>()
        {
            "AEIOUYWH",
            "BPFV",
            "CSKGJQXZ",
            "DT",
            "L",
            "MN",
            "R"
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            for (int i = 0; i < textBox1.Lines.Length; i++)
            {
                string line = textBox1.Lines[i];
                string soundex = line.Substring(0, 1);
                string index = data.FindIndex(x => x.IndexOf(soundex) != -1).ToString();
                for (int j = 0; j < line.Length; j++)
                {
                    string s = line.Substring(j, 1);
                    string index2 = data.FindIndex(x => x.IndexOf(s) != -1).ToString();
                    if (index2 != index)
                    {
                        soundex += index2;
                        index = index2;
                    }
                }

                for (int j = 1; j < soundex.Length; j++)
                {
                    if (soundex.Substring(j - 1, 1) == soundex.Substring(j, 1))
                    {
                        soundex = soundex.Remove(j, 1);
                    }
                }
                soundex = soundex.Replace("0", "");
                soundex = soundex.PadRight(4, '0').Substring(0, 4);
                textBox2.Text += soundex + "\r\n";
            }
        }
    }
}
