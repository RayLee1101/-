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

        int count = 0;
        List<double> data = new List<double>();
        public Form1()
        {
            InitializeComponent();
        }
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                count = Convert.ToInt32(textBox1.Text);
                panel1.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "第"+(data.Count()+1)+"筆資料";
            double val = Convert.ToDouble(textBox2.Text);
            data.Add(val);
            if (data.Count >= count)
            {
                button1.Visible = false;
            }
            double avg = data.Average();
            double s2 = 0;
            double s3 = 1;
            double s4 = 0;
            data.ForEach((a)=> {
                s2 += a*a;
                s3 *= a;
                s4 += 1d / a;
            });
            double sum = data.Sum();
            int n = data.Count();
            double v2 = Math.Sqrt((sum * sum) - s2) / (n*(n - 1f));
            if (n <= 1)
            {
                v2 = 0;
            }
            
            double v3 = Math.Pow(s3, 1f / n);
            double v4 = Math.Sqrt(s2 / n);
            double v5 = n / s4;
            dataGridView1.Rows.Add(new string[] {data.Count()+"",val+"",Math.Floor(avg*100)/100+"", Math.Floor(v2*1000)/1000 + "", Math.Floor(v3*1000)/1000 + "", Math.Floor(v4 * 1000) / 1000 + "", Math.Floor(v5 * 1000) / 1000 + "" });

        }
    }
}
