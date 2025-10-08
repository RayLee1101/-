using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _106_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        class Student
        {
            public double math;
            public double english;
            public int group;
            public Student(double math, double english)
            {
                this.math = math;
                this.english = english;
            }
        }
        List<Student> students = new List<Student>();
        int n = 0;
        int q = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            txtMath.Text = "";
            txtEnglish.Text = "";
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            n = int.Parse(txtN.Text);
            q = int.Parse(txtQ.Text);
            for (int i = 1; i <= n; i++)
            {
                txtMath.Text += ra.Next(0, 101).ToString() + " ";
                txtEnglish.Text += ra.Next(0, 101).ToString() + " ";
            }
        }
        List<double> MSEs = new List<double>();
        private void button2_Click(object sender, EventArgs e)
        {
            List<double> math = txtMath.Text.Trim().Split(' ').Select(x => double.Parse(x)).ToList();
            List<double> english = txtEnglish.Text.Trim().Split(' ').Select(x => double.Parse(x)).ToList();
            students.Clear();
            for (int i = 0; i < math.Count; i++)
            {
                students.Add(new Student(math[i], english[i]));
            }
            MSEs.Clear();
            List<Student>[] two = new List<Student>[] { new List<Student>(), new List<Student>() };
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            int index1 = ra.Next(0, students.Count);
            int index2 = ra.Next(0, students.Count);
            while(index1 == index2) index2 = ra.Next(0, students.Count);
            Student[] avg2 = new Student[] { students[index1], students[index2] };
            for (int i = 0; i < q; i++)
            {
                Array.ForEach(two, x => x.Clear());
                for (int j = 0; j < n; j++)
                {
                    Student student = students[j];
                    double[] distance = new double[] { 0, 0 };
                    for (int z = 0; z < 2; z++)
                    {
                        distance[z] = Math.Sqrt(Math.Pow(student.math - avg2[z].math, 2) + Math.Pow(student.english - avg2[z].english, 2));
                    }
                    if (distance[0] < distance[1])
                    {
                        student.group = 1;
                        two[0].Add(student);
                    }
                    else
                    {
                        student.group = 2;
                        two[1].Add(student);
                    }
                }
                for (int j = 0; j < 2; j++)
                {
                    avg2[j] = new Student(two[j].Average(x => x.math), two[j].Average(x => x.english));
                }
                double MSE = 0;
                for (int j = 0; j < 2; j++)
                {
                    MSE += two[j].Sum(x => Math.Sqrt(Math.Pow(x.math - avg2[j].math, 2) + Math.Pow(x.english - avg2[j].english, 2)) / n);
                }
                MSEs.Add(MSE);
            }
            txtGroup.Text = String.Join(" ", students.Select(x => x.group));
        }

        private void button3_Click(object sender, EventArgs e)
        {
            chart1.Series.Clear();
            chart1.Series.Add("123");
            chart1.Series[0].Points.Clear();
            chart1.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            for (int i = 0; i < MSEs.Count; i++)
            {
                chart1.Series[0].Points.AddY(MSEs[i]);
            }
        }
    }
}
