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

namespace Q2
{
    public partial class Form1 : Form
    {
        List<double> maxPrices, miniPrices, endPrices;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            maxPrices = new List<double>();
            miniPrices = new List<double>();
            endPrices = new List<double>();
            StreamReader reader = new StreamReader(Application.StartupPath + "\\data1.txt");
            string line = "";
            int index = 0;
            while ((line = reader.ReadLine()) != null)
            {
                if (index == 1)
                {
                    maxPrices = line.Split(' ').Select(x => Convert.ToDouble(x)).ToList();
                }
                else if (index == 3)
                {
                    endPrices = line.Split(' ').Select(x => Convert.ToDouble(x)).ToList();
                }
                else if (index == 5)
                {
                    miniPrices = line.Split(' ').Select(x => Convert.ToDouble(x)).ToList();
                }

                index += 1;
            }

            double[] pdms = new double[maxPrices.Count];
            double[] mdms = new double[maxPrices.Count];
            for (int i = 1; i < pdms.Length; i++)
            {
                double pdm = maxPrices[i] - maxPrices[i - 1];
                double mdm = miniPrices[i - 1] - miniPrices[i];
                pdm = Math.Max(pdm, 0);
                mdm = Math.Max(mdm, 0);
                if (pdm > mdm)
                {
                    mdm = 0;
                }
                else if (pdm < mdm)
                {
                    pdm = 0;
                }
                else
                {
                    pdm = 0;
                    mdm = 0;
                }
                mdms[i] = mdm;
                pdms[i] = pdm;
            }

            double[] trs = new double[pdms.Length];
            for (int i = 1; i < pdms.Length; i++)
            {
                double a = Math.Abs(maxPrices[i] - miniPrices[i]);
                double b = Math.Abs(maxPrices[i] - endPrices[i - 1]);
                double c = Math.Abs(miniPrices[i] - endPrices[i - 1]);
                trs[i] = new double[] { a, b, c }.Max();
            }

            double[] dx = new double[pdms.Length];
            for (int i = 10; i < pdms.Length; i++)
            {
                double pdi = pdms.Skip(i - 9).Take(10).ToList().Average();
                double mdi = mdms.Skip(i - 9).Take(10).ToList().Average();
                double tr = trs.Skip(i - 9).Take(10).ToList().Average();
                dx[i] = 100f * Math.Abs(pdi - mdi) / (pdi + mdi);
            }

            double[] adxs = new double[pdms.Length];
            for (int i = 19; i < pdms.Length; i++)
            {
                adxs[i] = dx.Skip(i - 9).Take(10).Average();
            }

            StreamWriter writer = new StreamWriter(Application.StartupPath + "\\out.txt");
            string line1 = "ADX:";
            string line2 = "預測";
            for (int i = 20; i < pdms.Length; i++)
            {
                line1 += adxs[i].ToString("0.00").PadLeft(4, ' ') + " ";
                line2 += (adxs[i] >= adxs[i - 1] ? 1 : 0).ToString().PadLeft(2, ' ').PadRight(4, ' ') + " ";
            }
            writer.WriteLine(line1);
            writer.WriteLine(line2);
            writer.Dispose();
        }
    }
}
