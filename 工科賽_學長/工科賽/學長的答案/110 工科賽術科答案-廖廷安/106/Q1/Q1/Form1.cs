using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q1
{
    public partial class Form1 : Form
    {
        int n, q;
        List<Student> students;
        List<double> mses;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            students = new List<Student>();
            n = Convert.ToInt32(tb_n.Text);
            q = Convert.ToInt32(tb_q.Text);
            lb_title.Text = "";
            tb_means.Text = "";
            tb_eng.Text = "";
            tb_math.Text = "";
            Random random = new Random(Guid.NewGuid().GetHashCode());
            for (int i = 0; i < n; i++)
            {
                lb_title.Text += i + " ";
                tb_eng.Text += random.Next(0, 101).ToString().PadLeft(3, ' ') + " ";
                tb_math.Text += random.Next(0, 101).ToString().PadLeft(3, ' ') + " ";
                students.Add(new Student()
                {
                    Math = random.Next(0, 101),
                    English = random.Next(0, 101)
                });
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            chart1.Series.Clear();
            chart1.Series.Add("aaa");
            chart1.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            for (int i = 0; i < q; i++)
            {
                chart1.Series[0].Points.AddXY(i, mses[i]);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            int index1 = random.Next(0, students.Count);
            int index2 = random.Next(0, students.Count);
            while (index1 == index2)
            {
                index2 = random.Next(0, students.Count);
            }

            Student[] avgStu = { students[index1], students[index2] };
            mses = new List<double>();
            for (int i = 0; i < q; i++)
            {
                for (int j = 0; j < students.Count; j++)
                {
                    double[] d = { 0, 0 };
                    for (int k = 0; k < 2; k++)
                    {
                        d[k] = Math.Sqrt(Math.Pow(students[j].Math - avgStu[k].Math, 2) + Math.Pow(students[j].English - avgStu[k].English, 2));
                    }
                    students[j].Group = d[0] > d[1] ? 1 : 2;
                }
                double mse = 0;
                for (int j = 0; j < 2; j++)
                {
                    mse += students.Where(x => x.Group == j + 1).Sum(x => Math.Sqrt(Math.Pow(x.Math - avgStu[j].Math, 2) + Math.Pow(x.English - avgStu[j].English, 2)) / n);
                    avgStu[j] = new Student()
                    {
                        Math = students.Where(x => x.Group == j + 1).Average(x => x.Math),
                        English = students.Where(x => x.Group == j + 1).Average(x => x.English)
                    };
                }

                mses.Add(mse);
            }
            tb_means.Text = String.Join(" ", students.Select(x => x.Group.ToString().PadLeft(3, ' ')).ToArray());
        }
    }

    public class Student
    {
        public double Math { get; set; }
        public double English { get; set; }
        public int Group { get; set; }
    }
}
