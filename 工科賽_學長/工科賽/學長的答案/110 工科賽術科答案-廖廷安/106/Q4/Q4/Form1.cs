using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q4
{
    public partial class Form1 : Form
    {
        List<string> data;
        double[] w;

        public Form1()
        {
            InitializeComponent();
        }

        private void 檔案ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string input = System.IO.File.ReadAllText(dialog.FileName);
                textBox1.Text = input;
                data = input.Replace("\r", "").Replace(")", "").Replace("(", "").Split('\n').ToList();
            }
        }

        private void button1_Click(object sender, EventArgs ea)
        {
            List<List<double>> input = new List<List<double>>();
            data.ForEach(x =>
            {
                List<double> line = new List<double>();
                line = x.Split(new char[] { ' ', ',' }).Select(y => Convert.ToDouble(y)).ToList();
                input.Add(line);
            });
            int index = 0;
            w = textBox4.Text.Split(';').Select(x => Convert.ToDouble(x)).ToArray();
            double e = 0;
            double n = Convert.ToDouble(textBox3.Text);
            while (index < input.Count)
            {
                double newF = 0;
                var list = input[index];
                for (int i = 0; i < 3; i++)
                {
                    newF += w[i] * list[i];
                }
                newF = Sign(newF);

                if (newF != list[3])
                {
                    for (int i = 0; i < 3; i++)
                    {
                        w[i] = w[i] + 0.1 * (list[3] - newF) * list[i];
                    }
                    e = e + 0.5 * Math.Pow(Math.Abs(list[3] - newF), 2);
                }

                if (e > 0 && index == input.Count - 1)
                {
                    e = 0;
                    index = 0;
                    continue;
                }
                index += 1;
            }
            textBox5.Text = String.Join("；", w.Select(x => Math.Round(x * 100) / 100).ToArray());
        }

        private int Sign(double f)
        {
            return f >= 0 ? 1 : -1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double f = 0;
            var list = textBox9.Text.Split(';').Select(x => Convert.ToDouble(x)).ToList();
            for (int i = 0; i < 3; i++)
            {
                f += w[i] * list[i];
            }
            label9.Text = "機器人向: " + Sign(f) + "(" + (Sign(f) == 1 ? "左" : "右") + ")";
        }
    }
}
