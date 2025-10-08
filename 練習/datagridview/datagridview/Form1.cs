using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace datagridview
{
    public partial class Form1 : Form
    {
        List<Student> students = new List<Student>();
        public Form1()
        {
            DataTable dt = new DataTable();
            InitializeComponent();
            dt.Clear();
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Height", typeof(int));
            dt.Columns.Add("Weight", typeof(int));
            dataGridView1.DataSource = dt;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //dt.Rows.Add("Ray",178,100);
            //dataGridView1.DataSource = students.Select(x => new
            //{
            //    Name = x.name,
            //    Height = x.height,
            //    Weight = x.weight
            //}).ToList();
            students.Add(new Student("asdf", 0, 10));
            dataGridView1.DataSource = students.Select(x => 
            {
                return new
                {
                    Name = x.name,
                    Height = x.height,
                    Weight = x.weight
                };
            }).ToList();
        }
    }
}
