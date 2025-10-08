using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 小明的第一份程式設計工作
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void 結束ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void 選取資料ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "txt file(*.txt)|*.txt";
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                var streamReader = new StreamReader(openFileDialog.FileName, Encoding.UTF8);
                txtInput.Text = streamReader.ReadToEnd();
                return;
            }
        }

        private void 求F統計值和自由度ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtOutput.Text = "";
            var resultString = new StringBuilder();
            resultString.AppendLine("F統計值計算：");
            var dataList = txtInput.Text.Split('\n').ToList();

            double ssw = 0;
            double ut = 0;
            double ssb = 0;
            var utList = new List<double>();
            var n = 0;

            dataList.ForEach(x =>
            {
                var list = x.Split(' ').ToList();
                var numList = list.Where(z => list.IndexOf(z) != 0).Select(z=>z.toDouble()).ToList();
                
                double uti = 0;
                for (int i = 0; i < numList.Count; i++)
                {
                    uti += numList[i] / numList.Count;
                    n++;
                }

                for (int i = 0; i < numList.Count; i++)
                {
                    ssw += Math.Pow(numList[i] - uti, 2);
                }

                utList.Add(uti);
            });

            dataList.ForEach(k =>
            {
                var list = k.Split(' ').ToList();
                var numList = list.Where(z => list.IndexOf(z) != 0).Select(z => z.toDouble()).ToList();
                for (int i = 0; i < numList.Count; i++)
                {
                    ut += numList[i] / n;
                }
            });

            dataList.ForEach(k =>
            {
                var list = k.Split(' ').ToList();
                var numList = list.Where(z => list.IndexOf(z) != 0).Select(z => z.toDouble()).ToList();
                var i = dataList.IndexOf(k);
                ssb += numList.Count * Math.Pow(utList[i] - ut, 2);
            });

            double dfb = dataList.Count - 1;
            double dfw = n - dataList.Count;
            double msb = ssb / dfb;
            double msw = ssw / dfw;

            double F = msb / msw;
            resultString.AppendLine("F = " + Math.Round(F * 1000) / 1000);
            resultString.AppendLine($"自由度df：{dfb},{dfw}");
            txtOutput.Text = resultString.ToString();
        }
    }

    static class Extension
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }

        public static double toDouble(this string str)
        {
            return Convert.ToDouble(str);
        }
    }
}
