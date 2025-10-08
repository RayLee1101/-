using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace _104_2_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        StreamWriter sw = new StreamWriter(Directory.GetCurrentDirectory() + @"\out.txt");
        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i < 3; i++)
            {
                StreamReader sr = new StreamReader(Directory.GetCurrentDirectory() + @"\in" + i + ".txt");
                Write2(sr);
                sw.WriteLine();
            }
            sw.Close();
        }
        //private void Write(StreamReader sr)
        //{
        //    int count = Convert.ToInt32(sr.ReadLine());
        //    for (int i = 0; i < count; i++)
        //    {
        //        string[] a = sr.ReadLine().Split(',');
        //        int min = a.Min(x => Convert.ToInt32(x));
        //        for (int j = min; j >= 1; j--)
        //        {
        //            if (a.All(x => Convert.ToInt32(x) % j == 0))
        //            {
        //                sw.WriteLine(j);
        //                break;
        //            }
        //        }
        //    }
        //}
        private void Write2(StreamReader sr)
        {
            int count = Convert.ToInt32(sr.ReadLine());
            for (int i = 0; i < count; i++)
            {
                List<string> a = sr.ReadLine().Split(',').ToList();
                while (a.Count > 1)
                {
                    a[a.Count - 1] = ReDele(Convert.ToInt32(a[a.Count - 1]), Convert.ToInt32(a[0])).ToString();
                    a.RemoveAt(0);
                }
                sw.WriteLine(a[0]);
            }
        }
        int ReDele(int a,int b)
        {
            if (a % b == 0)
            {
                return b;
            }
            else 
            {
                return ReDele(b, a % b);
            }
        }
    }
}