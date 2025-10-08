using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace north_107_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string data = txtData.Text;
            ans = new List<string>();
            Permutations("", data);
            txtTimes.Text = ans.Count.ToString();
            txtAns.Text = String.Join(Environment.NewLine, ans);
        }
        List<string> ans = new List<string>();
        void Permutations(string target, string data)
        {
            if(data == "")
            {
                ans.Add(target);
                return;
            }
            for (int i = 0; i < data.Length; i++)
            {
                Permutations(target + data[i].ToString(), data.Substring(0, i) + data.Substring(i + 1));
            }
        }
    }
}
