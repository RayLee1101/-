using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _103_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<double> per = new List<double>();
        private bool DataCheck()
        {
            txtans.Text = "";
            per = new List<double>();
            for (int i = 1; i <= 6; i++)
            {
                per.Add(double.Parse(Controls["t" + i.ToString()].Text));
                if (per.Last() < 0 || per.Last() > 1)
                {
                    txtans.Text = "無解";
                    return false;
                }
            }
            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (DataCheck())
            {
                double ans = per[0] * per[3] + per[1] * per[4] + per[2] * per[5];
                txtans.Text = "在台北市的上班族遲到的機率為:" + ans.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (DataCheck())
            {
                double ans = per[0] * per[3] + per[1] * per[4] + per[2] * per[5];
                ans = (per[2] * per[5]) / ans;
                txtans.Text = "如果已知有一個人上班遲到，那他是自己開車的機率為何:" + ans.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
