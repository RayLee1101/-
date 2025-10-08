using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03
{
    public partial class Form1 : Form
    {
        DataTable dataTable;
        public Form1()
        {
            InitializeComponent();
            dataTable = new DataTable();
            dataTable.Columns.Add("資料比數", typeof(string));
            dataTable.Columns.Add("輸入資料", typeof(string));
            dataTable.Columns.Add("算數平均值", typeof(string));
            dataTable.Columns.Add("標準差", typeof(string));
            dataTable.Columns.Add("幾何平均數", typeof(string));
            dataTable.Columns.Add("均方根平均數", typeof(string));
            dataTable.Columns.Add("調和平均值", typeof(string));
            dataGridView1.DataSource = dataTable;
        }

        public List<List<string>> data = new List<List<string>>();
        public int number = 1;
        
        private void button1_Click(object sender, EventArgs e)
        {
            double num = Convert.ToDouble(textBox2.Text);
            List<string> lists = new List<string>();

            double moaa = num, s1 = Math.Pow(num,2), s2 = num, gm = num, rmsa = Math.Pow(num,2), hm = 1 / num;
            for(int i = 0; i < data.Count; i++)
            {
                double d = Convert.ToDouble(data[i][1]);
                moaa += d;
                s1 += Math.Pow(d, 2);
                s2 += d;
                gm *=    d;
                rmsa += Math.Pow(d, 2);
                hm += 1 / d;
            }
            double N = data.Count + 1;
            lists.Add( (N).ToString() );
            lists.Add( (num).ToString() );
            lists.Add( (moaa / N).ToString("0.00") );
            if (N == 1)
                lists.Add("0.000");
            else
                lists.Add((Math.Sqrt((N * s1 - s2 * s2) / (N * (N - 1)))).ToString("0.000"));
            lists.Add( ( Math.Pow(gm, 1 / N) ).ToString("0.000") );
            lists.Add( (Math.Sqrt(rmsa / N)).ToString("0.000") );
            lists.Add( (N / hm).ToString("0.000") );
            data.Add(lists);
            if (number == Convert.ToInt32(textBox1.Text))
                label2.Text = "資料已輸入完畢!";
            else
                label2.Text = $"請輸入第{++number}筆資料";
            textBox2.Text = "";

            dataTable.Rows.Add(lists.ToArray());
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
