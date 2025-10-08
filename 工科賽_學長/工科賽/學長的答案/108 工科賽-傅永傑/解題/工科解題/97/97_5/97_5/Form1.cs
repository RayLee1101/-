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

namespace _97_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }
        List<double> High = new List<double>();
        List<double> Low = new List<double>();
        List<double> Collect = new List<double>();
        private void button1_Click(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader(txtInput.Text);
            High = sr.ReadLine().Split(' ').Select(x => double.Parse(x)).ToList();
            Low = sr.ReadLine().Split(' ').Select(x => double.Parse(x)).ToList();
            Collect = sr.ReadLine().Split(' ').Select(x => double.Parse(x)).ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<double> K = new List<double>() { double.Parse(txtK.Text) };
            List<double> D = new List<double>() { double.Parse(txtD.Text) };
            List<double> ans = new List<double>();
            for (int i = 9; i < 13; i++)
            {
                double RSV = (Collect[i - 1] - Low.Skip(i - 9).Take(9).Min()) / (High.Skip(i - 9).Take(9).Max() - Low.Skip(i - 9).Take(9).Min()) * 100;
                double k = (K[i - 9] * 2 / 3) + (RSV / 3);
                double d = (D[i - 9] * 2 / 3) + (k / 3);
                K.Add(k);
                D.Add(d);
            }
            StreamWriter sw = new StreamWriter(txtOutput.Text);
            for (int i = 0; i < K.Count; i++)
            {
                sw.Write(K[i].ToString("0.00") + " ");
            }
            sw.WriteLine();
            for (int i = 0; i < D.Count; i++)
            {
                sw.Write(D[i].ToString("0.00") + " ");
            }
            sw.WriteLine();
            sw.Close();
        }
    }
}
