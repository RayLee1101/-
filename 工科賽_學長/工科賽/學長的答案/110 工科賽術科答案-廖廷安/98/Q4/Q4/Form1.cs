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

namespace Q4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = File.ReadAllText(Application.StartupPath + "\\" + textBox1.Text);
            var split = input.Split(' ').Select(x => Convert.ToDouble(x)).ToList();
            Console.WriteLine(split);
            List<double> newSplit = new List<double>();
            List<double> five = new List<double>();
            List<double> tw = new List<double>();
            List<double> air = new List<double>();
            List<double> tomorrow = new List<double>();
            for (int i = 0; i < 15; i++)
            {
                double fiveAvg = 0, twAvg = 0, a = 0, newP = 0;
                if (i <= 10)
                {
                    fiveAvg = split.Skip(i + 15).Take(5).Average();
                    twAvg = split.Skip(i).Take(20).Average();
                    a = fiveAvg - twAvg;
                    newP = split[i + 19];
                }
                five.Add(fiveAvg);
                tw.Add(twAvg);
                air.Add(a);
                newSplit.Add(newP);

                double x = split[i + 15];
                tomorrow.Add((1d / 3d) * (4d * x - split[i]));
            }

            textBox3.Text = string.Join(" ", newSplit.Select(x => x.ToString("00.00")));
            textBox4.Text = string.Join(" ", five.Select(x => x.ToString("00.00")));
            textBox5.Text = string.Join(" ", tw.Select(x => x.ToString("00.00")));
            textBox6.Text = string.Join(" ", air.Select(x => x.ToString("00.00")));
            textBox7.Text = string.Join(" ", tomorrow.Select(x => x.ToString("00.00")));
            StreamWriter writer = new StreamWriter(Application.StartupPath + "\\" + textBox2.Text);
            writer.WriteLine(string.Join(" ", newSplit.Select(x => x.ToString("00.00"))));
            writer.WriteLine(string.Join(" ", five.Select(x => x.ToString("00.00"))));
            writer.WriteLine(string.Join(" ", tw.Select(x => x.ToString("00.00"))));
            writer.WriteLine(string.Join(" ", air.Select(x => x.ToString("00.00"))));
            writer.WriteLine(string.Join(" ", tomorrow.Select(x => x.ToString("00.00"))));
            writer.Close();
        }
    }
}
