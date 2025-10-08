using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _94_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>()
        {
            { "A", new List<string>() { "09", "12", "33", "47", "53", "67", "78", "92" } },
            { "B", new List<string>() { "48", "81" } },
            { "C", new List<string>() { "13", "41", "62" } },
            { "D", new List<string>() { "01", "03", "45", "79" } },
            { "E", new List<string>() { "14", "16", "24", "44", "46", "55", "57", "64", "74", "82", "87", "98" } },
            { "F", new List<string>() { "10", "31" } },
            { "G", new List<string>() { "06", "25" } },
            { "H", new List<string>() { "23", "39", "50", "56", "65", "68" } },
            { "I", new List<string>() { "32", "70", "73", "83", "88", "93" } },
            { "J", new List<string>() { "15" } },
        };
        private void button1_Click(object sender, EventArgs e)
        {
            List<string> ans = new List<string>();
            Dictionary<string, List<string>> dic = new Dictionary<string, List<string>>(dictionary);
            for (int i = 0; i < textBox1.Text.Length; i++)
            {
                string data = textBox1.Text[i].ToString().ToUpper();
                ans.Add(dic[data].First());
                dic[data].RemoveAt(0);
                dic[data].Add(ans.Last());
            }
            textBox2.Text = String.Join(" ", ans);
        }
    }
}
