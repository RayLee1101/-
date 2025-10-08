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
            List<int> v = new List<int>();
            v.Add(1);
            v.Add(2);
            v.Add(4);
            v.Add(8);
            v.Add(16);
            v.Add(32);
            v.Add(64);
            string text = textBox1.Text;
            int a = Convert.ToInt32(text,16);
            string b = Convert.ToString(a,2);
            int[] data = new int[b.Length+1];
            for(int i = 0; i <= b.Length - 1; i++)
            {
                Console.WriteLine(Convert.ToInt32(b[i] + ""));
                data[b.Length-i] = Convert.ToInt32(b[i]+"");
            }
            string d = "";
            string vv = "";
            for(int i = 1; i <= data.Length-1; i++)
            {
                if (v.Contains(i))
                {
                    vv = data[i]+vv;
                }
                else
                {
                    d = data[i]+d;
                }
            }
            Console.WriteLine(d);
            textBox2.Text = Convert.ToString(Convert.ToInt32(d,2),16);


        }
    }
}
