using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace _01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public List<int> math = new List<int>();
        public List<int> english = new List<int>();
        public Random rand = new Random();
        public List<int> MSE = new List<int>();

        private void button1_Click(object sender, EventArgs e)
        {
            int N = Convert.ToInt32(textBox1.Text);
            for (int i = 0; i < N; i++)
            {
                label3.Text += (i+1).ToString().PadRight(4);
                int _math = rand.Next(0, 100);
                int _english = rand.Next(0, 100);
                textBox3.Text += _math.ToString().PadRight(4);
                textBox4.Text += _english.ToString().PadRight(4);
                math.Add(_math);
                english.Add(_english);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int N = Convert.ToInt32(textBox1.Text);
            for(int i = 0; i < N; i++)
                textBox5.Text += ((english[i] > math[i])?"1":"2").ToString().PadRight(5);
            int Q = Convert.ToInt32(textBox2.Text);
            int P = 0;
            int[,] U = new int[2,2]
            {
                { 0, 0 },
                { 1, 0 },
            };
            for(int i = 0; i < 2; i++)
            {
                int j = rand.Next(0, N);
                U[i, 0] = math[j];
                U[i, 1] = english[j];
            }
            while(P < Q)
            {
                List<List<int>> group = new List<List<int>>()
                {
                    new List<int>(),
                    new List<int>()
                };
                for(int i = 0; i < N; i++)
                {
                    double n1 = Math.Sqrt(Math.Pow(math[i] - U[0,0],2)+ Math.Pow(english[i] - U[0, 1], 2));
                    double n2 = Math.Sqrt(Math.Pow(math[i] - U[1,0],2)+ Math.Pow(english[i] - U[1, 1], 2));
                    group[(n1 > n2)? 1 : 0].Add(i);
                }
                for(int i = 0; i < 2; i++)
                {
                    int sum1 = 0;
                    int sum2 = 0;
                    for(int j = 0; j < group[i].Count; j++)
                    {
                        sum1 += math[group[i][j]];
                        sum2 += english[group[i][j]];
                    }
                    U[i, 0] = sum1 / group[i].Count;
                    U[i, 1] = sum2 / group[i].Count;
                }
                int mse = 0;
                for (int i = 0; i < N; i++)
                {
                    double n1 = Math.Sqrt(Math.Pow(math[i] - U[0, 0], 2) + Math.Pow(english[i] - U[0, 1], 2));
                    double n2 = Math.Sqrt(Math.Pow(math[i] - U[1, 0], 2) + Math.Pow(english[i] - U[1, 1], 2));
                    int cluster = (n1 > n2) ? 1 : 0;
                    mse += (int)Math.Pow(math[i] - U[cluster, 0], 2) + (int)Math.Pow(english[i] - U[cluster, 1], 2);
                }
                MSE.Add(mse / N);
                P++;
            }
        } 
        private void button3_Click(object sender, EventArgs e)
        {
            chart1.ChartAreas[0].AxisX.Title = "疊帶次數";
            chart1.ChartAreas[0].AxisX.Minimum = 0;
            chart1.ChartAreas[0].AxisY.Title = "MSE";
            chart1.Titles.Add("");
            Series series = new Series("");
            
            series.ChartType = SeriesChartType.Line;
            for(int i = 0; i < MSE.Count; i++)
                series.Points.AddXY(i, MSE[i]);
            chart1.Series.Add(series);
            chart1.Show();
        }

    }
}
