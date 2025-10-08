using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _99_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listView1.Columns.Add("資料筆數", 125);
            listView1.Columns.Add("輸入資料", 125);
            listView1.Columns.Add("算術平均數", 125);
            listView1.Columns.Add("標準差", 125);
            listView1.Columns.Add("幾何平均數", 125);
            listView1.Columns.Add("均方根平均數", 125);
            listView1.Columns.Add("調和平均數", 125);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
        int count = 1;
        int total = 0;
        private void txtData_TextChanged(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            total = 0;
            data = new List<double>();
            if(int.TryParse(txtData.Text, out total))
            {
                count = 1;
                lblResult.Text = $"請輸入第{count}筆資料";
            }
        }
        List<double> data = new List<double>();
        private void button1_Click(object sender, EventArgs e)
        {
            if (count > total)
                return;
            try
            {
                data.Add(double.Parse(txtData2.Text));
                double standard = 0;
                if (data.Count != 1)
                    standard = Math.Sqrt((((double)data.Count * data.Sum(x => Math.Pow(x, 2))) - Math.Pow(data.Sum(), 2)) / ((double)data.Count * ((double)data.Count - 1)));
                else
                    standard = 0;
                standard = Math.Floor(standard * 1000) / 1000;
                double geometric = 0;
                data.ForEach(x =>
                {
                    if (geometric != 0)
                        geometric *= x;
                    else
                        geometric = x;
                });
                geometric = Math.Pow(geometric, 1 / (double)data.Count);
                geometric = Math.Floor(geometric * 1000) / 1000;
                double root = Math.Sqrt(data.Sum(x => Math.Pow(x, 2)) / (double)data.Count);
                root = Math.Floor(root * 1000) / 1000;
                double harmonic = (double)data.Count / data.Sum(x => 1 / x);
                harmonic = Math.Floor(harmonic * 1000) / 1000;
                ListViewItem lvi = new ListViewItem(new string[] { data.Count.ToString(), data.Last().ToString(),(Math.Floor(data.Average() * 100) / 100).ToString("0.00"), standard.ToString("0.000"), geometric.ToString("0.000"), root.ToString("0.000"), harmonic.ToString("0.000") });
                listView1.Items.Add(lvi);
                count += 1;
                if (count <= total)
                    lblResult.Text = $"請輸入第{count}筆資料";
                else
                    lblResult.Text = "資料已輸入完畢!";
            }
            catch (Exception ex)
            {
                return;
            }
        }
    }
}
