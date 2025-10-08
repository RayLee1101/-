using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01_Q1_test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label3.Text = "";
            string unknow = "";
            string equation = textBox1.Text;
            foreach(char c in equation)
            {
                int n = (int)c;
                if (n >= 64 && n <= 90 || n >= 97 && n <= 122)
                    unknow = c.ToString();
            }
            equation = equation.Replace("=", "-(") + ")";
            int[] range = Enumerable.Range(-10000, 20001).ToArray();
            DataTable dataTable = new DataTable();
            
            
            foreach (int i in range)
            {
                string temp = equation.Replace($"{unknow}","("+ i.ToString()+")");
                string pattern = @"\(([^)]*)\)\^(\d+)";                
                //string pattern2 = @"\(\(\d*[-+*](-?\d+)\)[-+*]\d+\)\^2";
                string pattern2 = @"\(\d*[-+*]?(\(-?\d*)\)[-+*]\d+\)\^2";
                Regex regex = new Regex(pattern);
                Regex regex2 = new Regex(pattern2);
                if (temp.IndexOf("^") != -1)
                {
                    Match matches;
                    matches = regex.Match(temp);
                    if(!matches.Success)
                        matches = regex2.Match(temp);
                    string[] val = matches.Value.Split('^');
                    if (!matches.Success)
                        MessageBox.Show(i + "   " + temp);
                    string num1 = val[0].Replace("(", "").Replace(")", "");
                    double num2 = Convert.ToDouble(val[1]);
                    string replace = (Math.Pow(Convert.ToDouble(dataTable.Compute(num1, "")), num2)).ToString();
                    temp = temp.Replace(matches.Value,replace);
                }
                var result = dataTable.Compute(temp, "");
                if (Math.Abs(Convert.ToDouble(result)) < 0.0001)
                    if(label3.Text!="")
                        label3.Text = $"{unknow}={i}, " + label3.Text;
                    else
                        label3.Text = $"{unknow}={i}";
            }
        }
    }
}
