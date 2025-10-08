using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _100_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double Xtop = Convert.ToDouble(txtxt.Text);
            double Xbottom = Convert.ToDouble(txtxb.Text);
            double quarter = ((Xtop - Xbottom) * Math.Pow(10, Convert.ToInt32(txtdit.Text)));
            int length = (int)Math.Ceiling(Math.Log(quarter,2));
            if(txtdata.Text.Length == length)
            {
                int num = 0;
                for(int i = 0;i<txtdata.Text.Length;i++)
                {
                    num += (int)(Convert.ToInt32(txtdata.Text[i].ToString()) * Math.Pow(2, length - i - 1));
                }
                double ans = Xbottom + num * ((Xtop - Xbottom) / (Math.Pow(2, length) - 1));
                lblAns.Text = "Ans = " + Math.Round(ans, Convert.ToInt32(txtdit.Text), MidpointRounding.AwayFromZero);
            }
            else
            {
                int ans = (int)Math.Ceiling(((Convert.ToDouble(txtdata.Text) - Xbottom) * (Math.Pow(2, length) - 1)) / (Xtop - Xbottom));
                lblAns.Text = "Ans = " + Convert.ToString(ans, 2);
            }
        }
    }
}
