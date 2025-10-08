using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _95_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int data = int.Parse(txtData.Text);
            List<int> ary = Enumerable.Range(2, data - 1).ToList();
            List<int> ans = new List<int>();
            while (ary.Count != 0)
            {
                int num = ary.First();
                ans.Add(num);
                ary = ary.Where(x => x % num != 0).ToList();
            }
            lblnumber.Text = $"質數個數有 {ans.Count} 個";
            lblBest.Text = $"最大的3個質數是 {String.Join(" ", ans.OrderByDescending(x => x).Take(3).OrderBy(x => x))}";
        }
    }
}
