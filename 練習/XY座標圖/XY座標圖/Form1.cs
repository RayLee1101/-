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

namespace XY座標圖
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ChartArea chartArea1 = chart1.ChartAreas[0];
            chartArea1.AxisX.Minimum = 0;
            chartArea1.AxisX.Maximum = 10;
            chartArea1.AxisX.Interval = 1;
            chartArea1.AxisY.Minimum = 0;
            chartArea1.AxisY.Maximum = 10;
            chartArea1.AxisY.Interval = 1;

            chart1.Series[0].Points.AddXY(1,3);
            chart1.Series[0].Points[0].Label = "x1";
        }
    }
}
