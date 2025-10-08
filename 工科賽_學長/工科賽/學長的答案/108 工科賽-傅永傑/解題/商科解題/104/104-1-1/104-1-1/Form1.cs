using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace _104_1_1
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
                for (int j = 0; j < n; j++)
                {
                    sr.ReadLine();
                    int[] data = sr.ReadLine().Split(',').Select(x => int.Parse(x)).ToArray();
                    int sum = 0;
                    for (int z = 1; z < data.Length; z++)
                    {
                        sum += Math.Abs(data[z] - data[z - 1]) * (data[z] > data[z - 1] ? 20 : 10);
                    }
                    sw.WriteLine(sum);
                }
                sw.WriteLine();
            }
            sw.Close();
        }
    }
}
