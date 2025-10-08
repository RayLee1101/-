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

namespace _98_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
        List<double> day5val = new List<double>();
        List<double> day20val = new List<double>();
        List<double> spaceval = new List<double>();
        List<double> decided = new List<double>();
        StreamWriter sw;
        private void button1_Click(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader(txtInput.Text);
            List<double> data = sr.ReadLine().Split(' ').Select(x => double.Parse(x)).ToList();
            int count = data.Count;
            for (int i = 20; i <= count + 4; i++)
            {
                if(i - count <= 0)
                {
                    day5val.Add(Math.Round(data.Skip(i - 5).Take(5).Average(), 2));
                    day20val.Add(Math.Round(data.Skip(i - 20).Take(20).Average(), 2));
                    spaceval.Add(day5val.Last() - day20val.Last());
                }
                else
                {
                    data.Add(0);
                    day5val.Add(0);
                    day20val.Add(0);
                    spaceval.Add(0);
                }
                decided.Add((4 * data[i - 5] - data[i - 20]) / 3);
            }
            sw = new StreamWriter(txtOutput.Text);
            Output(txt1, data.Skip(19).ToList());
            Output(txt2, day5val);
            Output(txt3, day20val);
            Output(txt4, spaceval);
            Output(txt5, decided);
            sw.Close();
        }
        void Output(TextBox tb, List<double> list)
        {
            tb.Text = "";
            foreach (var item in list)
            {
                tb.Text += item.ToString("00.00") + " ";
                sw.Write(item.ToString("00.00") + " ");
            }
            sw.WriteLine();
        }
    }
}
