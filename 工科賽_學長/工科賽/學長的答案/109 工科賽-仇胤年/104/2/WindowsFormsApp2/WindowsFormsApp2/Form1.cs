using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<string> data = new List<string>(textBox1.Lines);
            List<string> o = new List<string>();

            foreach (string name in data)
            {
                int[] d = new int[name.Length];
                for(int i = 0; i <= name.Length - 1; i++)
                {
                    string t = name[i] + "";
                    d[i] = f(t);
                }
                string os = name[0]+"";
                for (int i = 1; i <= d.Length - 1; i++) {
                    int c = d[i];
                    if(d[i] != d[i-1] && c != 0)
                    {
                        os += c;
                    }
                }
                os += "0000";
                if (os.Length > 4)
                {
                    os = os.Substring(0, 4);
                }
                o.Add(os);
            }
            textBox2.Text = String.Join("\r\n",o);
        }

        public int f(string t)
        {
            int n = 0;
            if (t == "B" || t == "P" || t == "F" || t == "V")
            {
                n = 1;
            }
            else if (t == "C" || t == "S" || t == "K" || t == "G" || t == "J" || t == "Q" || t == "X" || t == "Z")
            {
                n = 2;
            }
            else if (t == "D" || t == "T")
            {
                n = 3;
            }
            else if (t == "L")
            {
                n = 4;
            }
            else if (t == "M" || t == "N")
            {
                n = 5;
            }
            else if (t == "R")
            {
                n = 6;
            }
            return n;
        }
    }
}
