using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Numerics;

namespace _06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int x = Convert.ToInt32(textBox1.Text);
            int p = Convert.ToInt32(textBox2.Text);
            int n = Convert.ToInt32(textBox3.Text);
            //int num = 0; 
            //do
            //{
            //    num++;
            //} while (Math.Pow(x,num) % n != 1);

            //for(int i = p; i >= 0; i--)
            //{
            //    if(i % num == 0)
            //    {
            //        p -= i;
            //        break;
            //    }
            //}
            label5.Text = "" + Math.Pow(x % n, p) % p;
            
        }
    }
}
