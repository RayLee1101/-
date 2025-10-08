using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace _104_2_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        StreamWriter sw = new StreamWriter(Directory.GetCurrentDirectory() + @"\out.txt");
        List<string> list = new List<string>();
        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i < 3; i++)
            {
                StreamReader sr = new StreamReader(Directory.GetCurrentDirectory() + @"\in" + i + ".txt");
                Write(sr);
                sw.WriteLine();
            }
            sw.Close();
        }
        private void Write(StreamReader sr)
        {
            int count = Convert.ToInt32(sr.ReadLine());
            for (int i = 0; i < count; i++)
            {
                string[] a = sr.ReadLine().Split(',');
                list = new List<string>();
                Comb("",a[0]);
                int ans = Convert.ToInt32(list[Convert.ToInt32(a[1]) - 1]) + Convert.ToInt32(list[Convert.ToInt32(a[2]) - 1]);
                sw.WriteLine(ans);
            }
        }
        void Comb(string fir, string text)
        {
            if (text == "") list.Add(fir);
            else for (int i = 0; i < text.Length; i++) Comb(fir + text[i].ToString(), text.Substring(0, i) + text.Substring(i + 1));
        }
    }
}
