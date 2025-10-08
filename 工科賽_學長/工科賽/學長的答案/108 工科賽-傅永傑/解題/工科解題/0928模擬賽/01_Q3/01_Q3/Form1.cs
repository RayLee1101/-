using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _01_Q3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int data = Convert.ToInt32(txtdata.Text);
            List<int> array = new List<int>();
            List<int> num = new List<int>();
            for (int i = 2; i <= data; i++)
            {
                array.Add(i);
            }
            while (array.Count != 0)
            {
                int first = array.First();
                num.Add(first);
                array = array.Where(x => x % first != 0).ToList();
            }
            TextBox[] tt = new TextBox[] { txtm5, txtm4, txtm3, txtm2, txtm1 };
            for (int i = 0; i < tt.Length; i++)
            {
                tt[i].Text = "";
            }
            if (num.Count < 5)
            {
                if (num.Count != 0)
                {
                    for (int i = 0; i < num.Count; i++)
                    {
                        tt[4 - i].Text = num[i].ToString();
                    }
                }
            }
            else
            {
                for (int i = 0; i < 5; i++)
                {
                    tt[i].Text = num[num.Count - 1 - i].ToString();
                }
            }
            txttotal.Text = num.Count.ToString();
        }
    }
}
