using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int minute = 0;
        int second = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            minute = Convert.ToInt32(txtMinute.Text);
            second = Convert.ToInt32(txtSecond.Text);

            second -= 1;
            txtMinute.Text = (minute - (second < 0 ? 1 : 0)).ToString();
            txtSecond.Text = (second < 0 ? 59 : second).ToString();

            if (minute - (second < 0 ? 1 : 0) == 0 && second == 0)
            {
                timer1.Enabled = false;
                MessageBox.Show("時間到了","時間",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }
    }
}
