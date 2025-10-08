using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        public  int number = 0;
        public  int english = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            number = 0;
            english = 0;
            string input = textBox1.Text;
            foreach(char c in input)
            {
                if (char.IsDigit(c))
                {
                    number++;
                }
                else
                {
                    english++;
                }
            }
            label2.Text = english + ", " + number ;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            int storge = 0;
            bool test1 = false;
            bool test2 = false;
            bool test3 = false;
            if (input.Length >= 12)
            {
                storge++;
                test1 = true;
            }
            if(english >0 && number > 0)
            {
                storge++;
                test2 = true;
            }
            if (english > number)
            {
                storge++;
                test3 = true;
            }
            if (input.Length >= 8 && input.Length < 12)
            {
                test1 = true;
            }
            if(english > 0 || number > 0)
            {
                test2 = true;
            }
            if(english <= number)
            {
                test3 = true;
            }
            if(test1 && test2 && test3)
            {
                if(storge == 3)
                {
                    label3.Text = "strong";
                }
                else
                {
                    label3.Text = "weak";
                }
            }
            else
            {
                label3.Text = "error";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            label2.Text = "";
            label3.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
