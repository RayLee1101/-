using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace _09_Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string last = "";
            bool a = true;
            int count = 0;
            for (int i = 0; i < txtP.Text.Length; i++)
            {
                if (!a)
                    break;
                if (txtP.Text[i].ToString() == "!")
                {
                    if (last == "%")
                    {
                        i += 1;
                        if (i == txtP.Text.Length)
                            count = txtS.Text.Length;
                        last = "";
                        continue;
                    }
                    while (count < txtS.Text.Length)
                    {
                        if (txtS.Text[count].ToString() != last)
                            break;
                        count += 1;
                    }
                    last = "";
                }
                else if(txtP.Text[i].ToString() == "%")
                {
                    count += 1;
                    last = "%";
                    if (count == txtS.Text.Length)
                        break;
                }
                else
                {
                    if (last != "" && last != "!" && last != "%" && last != txtP.Text[i].ToString())
                    {
                        a = false;
                        break;
                    }
                    last = txtP.Text[i].ToString();
                    count += 1;
                }           
            }
            if (count != txtS.Text.Length)
                a = false;
            txtAns.Text = a ? "相符" : "不相符";
        }
    }
}
