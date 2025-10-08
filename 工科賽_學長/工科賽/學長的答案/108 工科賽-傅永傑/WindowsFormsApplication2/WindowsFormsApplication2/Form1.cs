using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApplication2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //StreamWriter sw = new StreamWriter(Directory.GetCurrentDirectory() + @"\out.txt");
        private void Form1_Load(object sender, EventArgs e)
        {
            //for (int i = 1; i < 3; i++)
            //{
            //    StreamReader sr = new StreamReader(Directory.GetCurrentDirectory() + @"\in"+i+".txt");
            textBox1.Text = Fbi(100).ToString();
            //    sw.WriteLine();
            //}
            //sw.Close();
        }
        private void Write(StreamReader sr)
        {
            //int count = Convert.ToInt32(sr.ReadLine());
            //for (int i = 0; i < count; i++)
            //{
            //    int num = Convert.ToInt32(sr.ReadLine());
            //    int old = num;
            //    sw.Write(num + "=");
            //    for (int j = 18; j > 1; j--)
            //    {
            //        int n1 = Fbi(j);
            //        if (num >= n1)
            //        {
            //            sw.Write("1");
            //            num -= n1;
            //        }
            //        else if(old != num)
            //        {
            //            sw.Write("0");
            //        }
            //    }
            //    sw.WriteLine();
            //}
        }
        int Fbi(int n)
        {
            if (n <= 1)
            {
                return n;
            }
            else
            {
                return Fbi(n - 1) + Fbi(n - 2);
            }
        }
    }
}
