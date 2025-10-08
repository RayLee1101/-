using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q3
{
    public partial class Form1 : Form
    {
        int dataCount = 0;
        List<double> data;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double input = Convert.ToDouble(textBox2.Text);
            data.Add(input);
            double a = data.Count;
            double b = input;
            double avg = data.Average();
            double stand = 0;
            if (data.Count == 1)
            {
                stand = 0d;
            } else
            {
                stand = Math.Sqrt((data.Select(x => Math.Pow(x, 2)).Sum() * data.Count - Math.Pow(data.Sum(), 2)) / (data.Count * (data.Count - 1)));
            }

            double c = 1;
            data.ForEach(x =>
            {
                c *= x;
            });
            double gm = Math.Pow(c, 1d / data.Count);

            double rmsa = Math.Sqrt((1d / data.Count) * data.Select(x => Math.Pow(x, 2)).Sum());
            double hm = data.Count / data.Select(x => 1 / x).Sum();
            dataGridView1.Rows.Add(new object[]
            {
                a,
                b,
                (Math.Floor(avg * 100) / 100).ToString("0.00"),
                (Math.Floor(stand * 1000) / 1000).ToString("0.000"),
                (Math.Floor(gm * 1000) / 1000).ToString("0.000"),
                (Math.Floor(rmsa * 1000) / 1000).ToString("0.000"),
                (Math.Floor(hm * 1000) / 1000).ToString("0.000")
            });
            label2.Text = $"請輸入第{data.Count + 1}筆資料";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                return;
            }
            dataCount = Convert.ToInt32(textBox1.Text);
            data = new List<double>();
            dataGridView1.Rows.Clear();
        }
    }
}
