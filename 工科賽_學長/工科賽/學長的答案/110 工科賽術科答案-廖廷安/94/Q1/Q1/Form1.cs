using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q1
{
    public partial class Form1 : Form
    {
        List<List<string>> hash = new List<List<string>>() {
            new List<string>() {"09", "12", "33", "47", "53", "67", "78", "92"},
            new List<string>() {"48", "81"},
            new List<string>() {"13", "41", "62"},
            new List<string>() {"01", "03", "45", "79"},
            new List<string>() {"14", "16", "24", "44", "46", "55", "57", "64", "74", "82", "87", "98"},
            new List<string>() {"10", "31"},
            new List<string>() {"06", "25"},
            new List<string>() {"23", "39", "50", "56", "65", "68"},
            new List<string>() {"32", "70", "73", "83", "88", "83"},
            new List<string>() {"15"}
        };
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] times = new int[hash.Count];
            string s = "ABCDEFGHIJ";
            var arr = textBox1.Text.ToUpper().ToCharArray()
                .Select(x =>
                {
                    int index = s.IndexOf(x);
                    var list = hash[index];
                    string result = list[times[index] % list.Count];
                    times[index] += 1;
                    return result;
                }).ToList();
            textBox2.Text = string.Join(" ", arr);
        }
    }
}
