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

namespace _107_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<double> high = new List<double>();
        List<double> collect = new List<double>();
        List<double> bottom = new List<double>();
        List<double> PDM = new List<double>();
        List<double> MDM = new List<double>();
        List<double> TR = new List<double>();
        List<double> DX = new List<double>();
        List<double> ADX = new List<double>();
        List<int> result = new List<int>();
        private void Form1_Load(object sender, EventArgs e)
        {
            StreamWriter sw = new StreamWriter("out.txt");
            for (int i = 1; i <= 2; i++)
            {
                StreamReader sr = new StreamReader("data" + i.ToString() + ".txt");
                sr.ReadLine();
                high = sr.ReadLine().Split(' ').Select(x => double.Parse(x)).ToList();
                sr.ReadLine();
                collect = sr.ReadLine().Split(' ').Select(x => double.Parse(x)).ToList();
                sr.ReadLine();
                bottom = sr.ReadLine().Split(' ').Select(x => double.Parse(x)).ToList();
                sr.Close();
                for (int j = 0; j < 35; j++)
                {
                    if(j >= 1)
                    {
                        double now_PDM = high[j] - high[j - 1] < 0 ? 0 : high[j] - high[j - 1];
                        double now_MDM = bottom[j - 1] - bottom[j] < 0 ? 0 : bottom[j - 1] - bottom[j];
                        double now_TR = (new double[] { (Math.Abs(high[j] - bottom[j])), (Math.Abs(high[j] - collect[j - 1])), (Math.Abs(bottom[j] - collect[j - 1])) }).Max();
                        if (now_PDM > now_MDM)
                            now_MDM = 0;
                        else if (now_PDM < now_MDM)
                            now_PDM = 0;
                        else
                        {
                            now_PDM = 0;
                            now_MDM = 0;
                        }
                        PDM.Add(now_PDM);
                        MDM.Add(now_MDM);
                        TR.Add(now_TR);
                    }
                    if(j >= 10)
                    {
                        double APDM = 0;
                        double AMDM = 0;
                        double ATR = 0;
                        for (int z = 0; z < 10; z++)
                        {
                            APDM += PDM[j - z - 1];
                            AMDM += MDM[j - z - 1];
                            ATR += TR[j - z - 1];
                        }
                        APDM /= 10;
                        AMDM /= 10;
                        ATR /= 10;
                        double PDI = APDM / ATR;
                        double MDI = AMDM / ATR;
                        DX.Add(100 * Math.Abs(PDI - MDI) / (PDI + MDI));
                    }
                    if(j >= 19)
                    {
                        double now_ADX = 0;
                        for (int z = 0; z < 10; z++)
                        {
                            now_ADX += DX[j - z - 10];
                        }
                        ADX.Add(now_ADX / 10);
                    }
                    if(j >= 20)
                    {
                        result.Add(ADX[j - 19] >= ADX[j - 1 - 19] ? 1 : 0);
                    }
                }
                sw.Write("ADX： ");
                for (int j = 1; j <= 15; j++)
                {
                    sw.Write(" ");
                    sw.Write(ADX[j].ToString("0.00"));
                }
                sw.WriteLine();
                sw.Write("預測：");
                for (int j = 0; j < 15; j++)
                {
                    sw.Write("  ");
                    sw.Write(result[j]);
                    sw.Write("   ");
                }
                sw.WriteLine();
                sw.WriteLine();
            }
            sw.Close();
        }
    }
}
