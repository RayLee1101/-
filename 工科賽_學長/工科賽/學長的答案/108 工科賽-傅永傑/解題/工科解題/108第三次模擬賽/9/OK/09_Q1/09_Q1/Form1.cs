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
            txtAns.Text = (IsMatch(txtS.Text, txtP.Text)) ? "相符" : "不相符";
        }
        bool IsMatch(string s, string p)
        {
            if (p.Length == 0) return s.Length == 0;
            bool first_match = (!(s.Length == 0) && (p[0] == s[0] || p[0] == '?'));
            if (p.Length >= 2 && p[1] == '*')
            {
                return IsMatch(s, p.Substring(2)) || (first_match && IsMatch(s.Substring(1), p));
            }
            else
            {
                return first_match && IsMatch(s.Substring(1), p.Substring(1));
            }
        }
    }
}
