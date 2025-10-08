using System.IO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _104_1_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StreamWriter sw = new StreamWriter("out.txt");
            for (int i = 1; i < 3; i++)
            {
                StreamReader sr = new StreamReader("in" + i.ToString() + ".txt");
                int n = int.Parse(sr.ReadLine());
                List<int> price = sr.ReadLine().Split(',').Select(x => int.Parse(x)).ToList();
                for (int j = 0; j < n; j++)
                {
                    List<int> comb = sr.ReadLine().Split(',').Select(x => int.Parse(x)).ToList();
                    int[] ans = new int[] { 0, 0, 0, 0 };
                    for (int z = 0; z < comb.Count; z++)
                    {
                        int num = comb[z];
                        comb.RemoveAt(z);
                        int count = comb.Intersect(price).Count() - 2;
                        comb.Insert(z, num);
                        if (count >= 0)
                            ans[count]++;
                    }
                    sw.WriteLine(String.Join(",", ans));
                }
                sw.WriteLine();
            }
            sw.Close();
        }
    }
}
