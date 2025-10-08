using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace business_105_3_2_new
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StreamWriter sw = new StreamWriter(Directory.GetCurrentDirectory() + "/out.txt");
            for (int i = 1; i <= 2; i++)
            {
                StreamReader sr = new StreamReader(Directory.GetCurrentDirectory() + "/in" + i + ".txt");
                int w = Convert.ToInt32( sr.ReadLine());
                for (int z = 0; z < w; z++)
                {
                    List<double> a = sr.ReadLine().Split(',').Select(x => Convert.ToDouble(x)).ToList();
                    List<double> b = sr.ReadLine().Split(',').Select(x => Convert.ToDouble(x)).ToList();
                    List<double>  c = new List<double>();
                    string ans = "";
                    Tree(a, b, ref ans, c);
                    sw.WriteLine(ans.Remove(ans.Length - 1));
                }
                sw.WriteLine();
            }
            sw.Close();
        }

        public void Tree(List<double> a, List<double> b, ref string ans,List<double> d)
        {
            for (int i = 0; i < b.Count; i++)
            {
                if (a.IndexOf(b[i]) != -1)
                {
                    List<double> x = new List<double>(),y = new List<double>();
                    for (int j = 0; j < a.IndexOf(b[i]); j++) x.Add(a[j]);
                    for (int j = a.IndexOf(b[i]) + 1; j < a.Count; j++) y.Add(a[j]);
                    if (x.Count != 1) Tree(x, b, ref ans, d);
                    else if (d.Contains(x[0]) == false)
                    {
                        ans += x[0] + ","; d.Add(x[0]);
                    }
                    if (y.Count != 1) Tree(y, b, ref ans, d);
                    else if (d.Contains(y[0]) == false)
                    {
                        ans += y[0] + ","; d.Add(y[0]);
                    }
                }
            }
        }

    }
}
