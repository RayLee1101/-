using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComboBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add(new { Key = 1, Value = "a" });
            comboBox1.Items.Add(new { Key = 2, Value = "b" });
            comboBox1.Items.Add(new { Key = 3, Value = "c" });
            comboBox1.Items.Add(new { Key = 4, Value = "d" });
            
            comboBox1.DisplayMember = "Value";
            comboBox1.ValueMember = "Key";

            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string v = ((dynamic)comboBox1.SelectedItem).Key.ToString();
            MessageBox.Show(v);
            string s = ((dynamic)comboBox1.SelectedItem).Value.ToString();
            MessageBox.Show(s);
        }
    }
}
