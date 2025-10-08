using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Q4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string input = System.IO.File.ReadAllText(dialog.FileName);
                textBox1.Text = input;
                input = Regex.Replace(input, "[：]+", "：");
                input = Regex.Replace(input, "[\\?]{2,}", "");

                List<string> lines = new List<string>();
                string curr = "";
                for (int i = 0; i < input.Length; i++)
                {
                    string s = input.Substring(i, 1);
                    curr += s;
                    if (s == "：")
                    {
                        var split = curr.Split(new char[] { ' ' }).ToList();
                        if (input.IndexOf("/") < 10)
                        {
                            split = curr.Split(new char[] { ' ', '/', '(', ')' }).ToList();
                            if (Regex.IsMatch(curr, "[\\w]+\\([\\w]+\\)\\/[\\w]+"))
                            {
                                split = curr.Split(new char[] { ' ', '/' }).ToList();
                            }
                        }
                        int index = 0;
                        string col = split.LastOrDefault() ?? "";
                        string value = split.Aggregate("", (now, next) =>
                        {
                            if (index == split.Count - 1)
                            {
                                return now;
                            }
                            index += 1;
                            return now + next + " ";
                        });
                        value = value.Trim();
                        if (lines.Count > 0)
                        {
                            lines[lines.Count - 1] = lines.Last() + value;
                        }
                        curr = "";
                        lines.Add(col);
                    }
                }
                lines[lines.Count - 1] = lines.Last() + curr;

                textBox2.Text = string.Join("\r\n", lines);
            }
        }
    }
}
