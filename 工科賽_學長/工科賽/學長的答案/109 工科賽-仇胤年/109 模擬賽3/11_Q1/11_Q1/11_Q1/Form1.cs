using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _11_Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<string> data = new List<string>(textBox1.Text.Split(' '));
            while(data.Count() > 1)
            {
                List<string> data2 = new List<string>();
                for (int i = 0; i <= data.Count() - 1;i++ )
                {
                    if(data[i] == "+"){
                        int a = Convert.ToInt32(data[i - 2]);
                        int b = Convert.ToInt32(data[i - 1]);
                        int c = a + b;
                        data.RemoveRange(i-2,3);
                        data2.Add(c+"");
                        data2.AddRange(data);
                        data = data2;
                        break;
                    }
                    else if (data[i] == "-")
                    {
                        int a = Convert.ToInt32(data[i - 2]);
                        int b = Convert.ToInt32(data[i - 1]);
                        int c = a - b;
                        data.RemoveRange(i - 2, 3);
                        data2.Add(c + "");
                        data2.AddRange(data);
                        data = data2;
                        break;
                    }
                    else if (data[i] == "*")
                    {
                        int a = Convert.ToInt32(data[i - 2]);
                        int b = Convert.ToInt32(data[i - 1]);
                        int c = a * b;
                        data.RemoveRange(i - 2, 3);
                        data2.Add(c + "");
                        data2.AddRange(data);
                        data = data2;
                        break;
                    }
                    else if (data[i] == "/")
                    {
                        int a = Convert.ToInt32(data[i - 2]);
                        int b = Convert.ToInt32(data[i - 1]);
                        int c = a / b;
                        data.RemoveRange(i - 2, 3);
                        data2.Add(c + "");
                        data2.AddRange(data);
                        data = data2;
                        break;
                    }
                }
            }
            textBox2.Text = data[0];
        }
    }
}
