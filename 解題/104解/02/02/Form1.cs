using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] Name = textBox1.Text.Split('\n');
            string[] n1 = new string[] { "B", "P", "F", "V" };
            string[] n2 = new string[] { "C", "S", "K", "G", "J", "Q", "X", "Z" };
            string[] n3 = new string[] { "D", "T" };
            string[] n4 = new string[] { "L" };
            string[] n5 = new string[] { "M", "N" };
            string[] n6 = new string[] { "R" };
            foreach(string n in Name)
            {
                char[][] strings = new char[][]
                {
                    new char[] { 'B','P','F','V' },
                    new char[] { 'C','S','K','G','J','Q','X','Z' },
                    new char[] { 'D','T' },
                    new char[] { 'L' },
                    new char[] { 'M','N' },
                    new char[] { 'R' },
                    new char[] { ' ' }
                };
                List<string> list = new List<string>();
                for(int i = 0; i < n.Length; i++)
                {
                    string s = n[i].ToString();
                    if (i == 0)
                        list.Add(s);
                    if(s == "B" || s == "P" || s == "F" || s == "V")
                    {
                        if (list[list.Count - 1] != "1")
                            list.Add("1");
                    }
                    else if (s == "C" || s == "S" || s == "K" || s == "G" || s == "J" || s == "Q" || s == "X" || s == "Z")
                    {
                        if (list[list.Count - 1] != "2")
                            list.Add("2");
                    }
                    else if (s == "D" || s == "T")
                    {
                        if (list[list.Count - 1] != "3")
                            list.Add("3");
                    }
                    else if (s == "L")
                    {
                        if (list[list.Count - 1] != "4")
                            list.Add("4");
                    }
                    else if (s == "M" || s == "N")
                    {
                        if (list[list.Count - 1] != "5")
                            list.Add("5");
                    }
                    else if (s == "R")
                    {
                        if (list[list.Count - 1] != "6")
                            list.Add("6");
                    }
                    else
                    {
                        list.Add("");
                    }
                }
                string str;
                list.Remove(list[1]);
                do
                {
                    list.Add("0");
                    str = string.Join("", list);
                } while (str.Length < 4);

                textBox2.Text += str.Substring(0, 4) + "\r\n" ;
            }
        }
    }
}