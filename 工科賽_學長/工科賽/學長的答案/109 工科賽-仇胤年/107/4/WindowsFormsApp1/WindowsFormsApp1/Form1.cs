using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void 選取資料ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog f = new OpenFileDialog();
            f.ShowDialog();
            string data = System.IO.File.ReadAllText(f.FileName);
            textBox1.Text = data;
        }

        private void 結束ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Environment.Exit(0);
        }

        private void 求F統計和自由度DfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<List<double>> data = new List<List<double>>();
            int n = 0;
            foreach(string l in textBox1.Lines)
            {
                Regex r = new Regex(" {2,}");
                string al = r.Replace(l," ");
                string[] a = al.Split(' ');
                List<double> d = new List<double>();
                for(int i=1;i<=a.Length-1;i++)
                {
                    string aa = a[i];
                    d.Add(Convert.ToDouble(aa));
                    n++;
                }
                data.Add(d);
            }

            double[] ut = new double[data.Count()];
            for (int i = 0; i <= data.Count() - 1; i++)
            {
                ut[i] = data[i].Sum((x) => {
                    return x / data[i].Count();
                });
            }
            double UT = data.Sum((x)=> {
                return x.Sum((y) =>
                {
                    return y / n;
                });
            });
            double ssw = 0;
            int index = 0;
            data.ForEach((x) =>
            {
                x.ForEach((y) =>
                {
                    ssw += Math.Pow(y - ut[index],2);
                });
                index++;
            });

            double ssb = 0;
            index = 0;
            data.ForEach((x) =>
            {
                ssb += x.Count() * Math.Pow(x.Average() - UT, 2);
                index++;
            });

            int dfb = data.Count() - 1;
            int dfw = n - data.Count();

            double msb = ssb / dfb;
            double msw = ssw / dfw;
            double f = msb / msw;

            textBox2.Text = $"F統計值計算:\r\nF={f}\r\n自由度df:{dfb},{dfw}";


        }
    }
}
