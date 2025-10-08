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

namespace test
{
    public partial class Form1 : Form
    {
        private int m_nTimeCount = 0;
        Random clsRanom = new Random();
        Timer timer;
        int num = 0;
        Random random = new Random();
        public Form1()
        {
            InitializeComponent();

            //// 設定ChartArea
            ChartArea chtarea = new ChartArea("asdf ");
            chart1.ChartAreas[0] = chtarea; // chart new 出來時就有內建第一個 chartarea

            // 設定 timer
            Timer clstimer = new Timer();
            clstimer.Tick += new EventHandler(RefreshChart);
            clstimer.Interval = 300;
            clstimer.Start();

            ChartArea chartArea = new ChartArea("testline");
            chartArea.AxisX.Minimum = 9;
            chartArea.AxisX.Title = "X軸";
            chartArea.AxisY.Title = "Y軸";
            chart2.ChartAreas.Add(chartArea);

            Series series = new Series();
            series.Name = "sdsdsdfa";
            series.ChartType = SeriesChartType.Line;
            chart2.Series.Add(series);

            timer = new Timer();
            timer.Interval = 300;
            timer.Tick += new EventHandler(fun);
            timer.Start();
        }

        private void RefreshChart(object sender, EventArgs e)
        {
            // 新增一個點至Series中
            chart1.Series[0].Points.AddXY(m_nTimeCount, clsRanom.Next(0, 100));
            
            m_nTimeCount++;
        }
        public void fun(object sender, EventArgs e)
        {
            chart2.Series[0].Points.AddXY(num++, random.Next(0, 100));
            chart2.Series[1].Points.AddXY(num++, random.Next(0, 100));
        }
    }
}
