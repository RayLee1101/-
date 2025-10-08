using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("0", typeof(string));
            dataTable.Columns.Add("1", typeof(string));
            dataTable.Columns.Add("2", typeof(string));
            dataTable.Columns.Add("3", typeof(string));
            dataTable.Columns.Add("4", typeof(string));
            dataTable.Rows.Add("10", "01", "11", "001", "000");
            dataTable.Rows.Add("A", "B", "C", "D", "E");
            dataGridView1.DataSource = dataTable;
            dataGridView1.Columns[0].Width = 75;
            dataGridView1.Columns[1].Width = 75;
            dataGridView1.Columns[2].Width = 75;
            dataGridView1.Columns[3].Width = 75;
            dataGridView1.Columns[4].Width = 75;
            textBox2.ForeColor = Color.Red;
            textBox5.ForeColor = Color.Red;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            Random rnd = new Random();
            int num = rnd.Next(26, 51);
            for (int i = 0; i < num; i++)
            {
                textBox1.Text = textBox1.Text + rnd.Next(0, 2);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            Random rnd = new Random();
            int num = rnd.Next(26, 51);
            for (int i = 0; i < num; i++)
            {
                textBox4.Text = textBox4.Text + rnd.Next(0, 2);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            string str = textBox1.Text;
            check(str,1);
            str = textBox4.Text;
            check(str, 2);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void check(string str, int n)
        {
            string[] ints = new string[] { "10", "01", "11", "001", "000" };
            string[] chars = new string[] { "A", "B", "C", "D", "E" };
            string result = "";
            bool state = true;
            for (int i = 0; i < str.Length; i++)
            {
                bool b = false;
                for(int j = 0; j < 5; j++)
                {
                    if(i + ints[j].Length <= str.Length)
                    {
                        string s = str.Substring(i, ints[j].Length);
                        if(s == ints[j])
                        {
                            result += chars[j];
                            b = true;
                            i += ints[j].Length - 1;
                            break;
                        }
                    }
                }
                if (!b)
                {
                    state = false;
                }
            }
            if(n == 1)
            {
                if (state)
                {
                    textBox3.Text = result;
                }
                else
                {
                    textBox2.Text = "不合理";
                }
            }
            else
            {
                if (state)
                {
                    textBox6.Text = result;
                }
                else
                {
                    textBox5.Text = "不合理";
                }
            }
        }
    }
}
