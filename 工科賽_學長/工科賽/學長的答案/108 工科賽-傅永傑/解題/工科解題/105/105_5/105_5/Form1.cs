using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _105_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string word = "abcdefghijklmnopqrstuvxywz";
            Random ra = new Random(Guid.NewGuid().GetHashCode());
            txtw1.Text = word[ra.Next(0, word.Length)].ToString();
            word = word.Replace(txtw1.Text, "");
            txtw2.Text = word[ra.Next(0, word.Length)].ToString();
            word = word.Replace(txtw2.Text, "");
            txtw3.Text = word[ra.Next(0, word.Length)].ToString();
            word = word.Replace(txtw3.Text, "");
            txtw4.Text = word[ra.Next(0, word.Length)].ToString();
            txtt1.Text = ra.Next(1, 1000).ToString();
            txtt2.Text = ra.Next(1, 1000).ToString();
            txtt3.Text = ra.Next(1, 1000).ToString();
            txtt4.Text = ra.Next(1, 1000).ToString();
            txtAns.Text = "";
            txtHoff.Text = "";
            txtoriginal.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int original = 0;
            for (int i = 1; i <= 4; i++)
            {
                original += int.Parse(Controls["txtt" + i].Text);
            }
            txtoriginal.Text = (original * 2).ToString();
            List<int> ary = new List<int>() { int.Parse(txtt1.Text), int.Parse(txtt2.Text), int.Parse(txtt3.Text) , int.Parse(txtt4.Text) };
            List<int> sum = new List<int>() { 0, 0, 0, 0, 0, 0, 0 };
            List<int> indexes = new List<int>();
            int num = 3;
            while(ary.Count != 7)
            {
                int n1 = ary.Where((x, i) => indexes.IndexOf(i) == -1).Min();
                indexes.Add(ary.IndexOf(n1));
                sum[ary.IndexOf(n1)] = num;
                int n2 = ary.Where((x, i) => indexes.IndexOf(i) == -1).Min();
                indexes.Add(ary.IndexOf(n2));
                sum[ary.IndexOf(n2)] = num;
                ary.Add(n1 + n2);
                num -= 1;
            }
            int ans = 0;
            for (int i = 0; i < 4; i++)
            {
                ans += (ary[i] * sum[i]);
            }
            txtHoff.Text = ans.ToString();
            txtAns.Text = ((double)(original * 2) / ans).ToString("0.0000");
        }
    }
}
