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

namespace Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<List<double>> all = new List<List<double>>();
            FileStream fileStream = new FileStream(Application.StartupPath + "\\" + textBox1.Text, FileMode.Open);
            StreamReader reader = new StreamReader(fileStream, Encoding.Default);
            string line = reader.ReadLine();

            while (line != null)
            {
                var split = line.Split(' ').Select(x => Convert.ToDouble(x)).ToList();
                all.Add(split);
                line = reader.ReadLine();
            }
            reader.Close();
            fileStream.Close();

            List<double> high = all[0];
            List<double> low = all[1];
            List<double> over = all[2];
            List<double> ks = new List<double>() { Convert.ToDouble(textBox3.Text)};
            List<double> ds = new List<double>() { Convert.ToDouble(textBox4.Text)};
            int n = 9;

            for (int i = 0; i < 4; i++)
            {
                var h = high.Skip(i).Take(n).ToList();
                var l = low.Skip(i).Take(n).ToList();
                double o = over[i + n - 1];
                double rsv = (o - l.Min()) / (h.Max() - l.Min()) * 100d;
                double k = ks[i] * 2d / 3d + rsv / 3d;
                double d = ds[i] * 2d / 3d + k / 3d;
                ds.Add(d);
                ks.Add(k);
            }

            StreamWriter writer = new StreamWriter(Application.StartupPath + "\\" + textBox2.Text);
            writer.WriteLine(string.Join(" ", ks.Select(x => x.ToString("00.00"))));
            writer.WriteLine(string.Join(" ", ds.Select(x => x.ToString("00.00"))));
            writer.Close();
        }
    }
}
