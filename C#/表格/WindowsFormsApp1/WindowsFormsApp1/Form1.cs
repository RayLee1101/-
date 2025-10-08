using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataGridView dataGridView = dataGridView1;
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("姓名");
            dataTable.Columns.Add("年齡");
            dataTable.Rows.Add("John Doe", 25);
            dataTable.Rows.Add("Jane Doe", 24);
            dataGridView.DataSource = dataTable;
            this.Controls.Add(dataGridView);
        }
    }
}
