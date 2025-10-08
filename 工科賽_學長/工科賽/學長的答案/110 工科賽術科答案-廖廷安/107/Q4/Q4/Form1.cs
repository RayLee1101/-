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
        List<List<double>> scores;

        public Form1()
        {
            InitializeComponent();
        }

        private void 選取檔案ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string input = System.IO.File.ReadAllText(dialog.FileName);
                textBox1.Text = input;
                data = input.Replace("\r", "").Split('\n').Select(x => x.Split(':').Last().Trim()).ToList();
            }
        }

        private void 求F統計值和自由度dfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            scores = new List<List<double>>();
            double totalScore = 0;
            int totalCount = 0;
            for (int i = 0; i < data.Count; i++)
            {
                List<double> score = data[i].Split(' ').Select(x => Convert.ToDouble(x)).ToList();
                totalCount += score.Count;
                totalScore += score.Sum();
                scores.Add(score);
            }

            double totalAvg = totalScore / totalCount;
            double dfb = scores.Count - 1;
            double dfw = totalCount - scores.Count;
            double msb = 0, msw = 0, ssb = 0, ssw = 0;

            for (int i = 0; i < scores.Count; i++)
            {
                var score = scores[i];
                var ni = score.Count;
                double uti = score.Average();
                double ut = totalAvg;

                score.ForEach(x =>
                {
                    ssw += Math.Pow(x - uti, 2);
                });

                ssb += ni * Math.Pow(uti - ut, 2);
            }
            double f = (ssb / dfb) / (ssw / dfw);
            f = Math.Round(f * 1000) / 1000;
            textBox2.Text = $"F統計值計算:\r\nF = {f}\r\n自由度df: {dfb}, {dfw}";
        }
    }
}
