using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _09_Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string result = "";
        List<double> num = new List<double>();
        List<string> ope = new List<string>();
        private void button14_Click(object sender, EventArgs e)
        {
            num.Clear();
            ope.Clear();
            result = "0";
            t1.Text = double.Parse(result).ToString();
            ReviewText();
        }

        private void ReviewText()
        {
            lblCal.Text = "";
            for (int i = 0; i < num.Count; i++)
            {
                lblCal.Text += num[i];
                if (ope.Count - 1 >= i)
                {
                    lblCal.Text += ope[i];
                }
            }
            lblCal.Text += result;
        }
        private void button11_Click(object sender, EventArgs e)
        {
            if (result != "")
            {
                ope.Add(((Button)sender).Text);
                num.Add(double.Parse(result));
            }
            result = "";
            ReviewText();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            result = "";
            t1.Text = result;
            ReviewText();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (result == "0" && ((Button)sender).Text != ".")
                result = ((Button)sender).Text;
            else
                result += ((Button)sender).Text;
            double num = 0;
            if (double.TryParse(result, out num))
            {
                t1.Text = num.ToString();
            }
            
            ReviewText();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            if(result != "")
                num.Add(double.Parse(result));
            result = "";
            for (int i = 0; i < ope.Count; i++)
            {
                while (ope.Count - 1 >= i && (ope[i] == "*" || ope[i] == "/"))
                {
                    if (ope[i] == "*")
                    {
                        num[i] = num[i] * num[i + 1];
                        num.RemoveAt(i + 1);
                        ope.RemoveAt(i);
                    }
                    else if (ope[i] == "/")
                    {
                        num[i] = num[i] / num[i + 1];
                        num.RemoveAt(i + 1);
                        ope.RemoveAt(i);
                    }
                }
            }
            while (num.Count != 1)
            {
                if(ope[0] == "+")
                    num[0] = num[0] + num[1];
                else if (ope[0] == "-")
                    num[0] = num[0] - num[1];
                ope.RemoveAt(0);
                num.RemoveAt(1);
            }
            ope = new List<string>();
            t1.Text = num[0].ToString();
            num.Clear();
            lblCal.Text = "";
        }
    }
}
