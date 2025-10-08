using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace checkbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var value = panel1.Controls.OfType<CheckBox>().ToList();
            var ans = value.Where(x => x.Checked).Select(x => x.Text).ToList();
            MessageBox.Show(string.Join(", ", ans));
        }
    }
}
