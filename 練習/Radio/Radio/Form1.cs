using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Radio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var value = panel1.Controls.OfType<RadioButton>().ToList();
            foreach(RadioButton radio in value)
            {
                if (radio.Checked)
                    MessageBox.Show(radio.Text);
            }
        }
    }
}
