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

namespace _107_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<List<double>> n = new List<List<double>>();
        private void 選取資料ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = Environment.CurrentDirectory;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                StreamReader sr = new StreamReader(ofd.FileName, Encoding.Default);
                string data = sr.ReadLine();
                txtData.Text += data + Environment.NewLine;
                n = new List<List<double>>();
                n.Add(ReadTheString(sr, data));
                data = sr.ReadLine();
                txtData.Text += data + Environment.NewLine;
                n.Add(ReadTheString(sr, data));
                data = sr.ReadLine();
                txtData.Text += data + Environment.NewLine;
                n.Add(ReadTheString(sr, data));
            }
        }

        List<double> ReadTheString(StreamReader sr,  string data)
        {
            string[] data2 = data.Split(' ');
            return data2.Where((x, y) => y != 0).Select(x => double.Parse(x)).ToList();
        }

        private void 求F統計值和自由度dfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double SSw = 0;
            double SSb = 0;
            double UT = 0;
            double N = n.Select(x => x.Count).Sum();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < n[i].Count; j++)
                {
                    UT += n[i][j] / N;
                }
            }
            for (int i = 0; i < 3; i++)
            {
                SSb += n[i].Count * Math.Pow(n[i].Average() - UT, 2);
                for (int j = 0; j < n[i].Count; j++)
                {
                    SSw += Math.Pow(n[i][j] - n[i].Average(), 2);
                }
            }
            double MSb = SSb / 2;
            double MSw = SSw / (n.Select(x => x.Count).Sum() - 3);
            double F = MSb / MSw;
            txtAns.Text = $"F統計值計算:\r\nF = {F.ToString("0.000")}\r\n自由度df:2,{N - 3}";
        }
    }
}
