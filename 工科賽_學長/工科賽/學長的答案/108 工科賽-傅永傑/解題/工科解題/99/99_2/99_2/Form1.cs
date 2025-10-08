using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _99_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n = int.Parse(txtN.Text);
            for (int i = 1; i < 10000; i++)
            {
                List<int> ans = CalArea(n, i);
                if (ans.Last() == 13)
                {
                    txtM.Text = i.ToString();
                    break;
                }
            }
        }
        List<int> CalArea(int n, int m)
        {
            List<int> ans = new List<int>();
            List<int> data = new List<int>();
            for (int i = 1; i <= n; i++)
            {
                data.Add(i);
            }
            int count = 0;
            while(data.Count != 0)
            {
                ans.Add(data[count]);
                data.RemoveAt(count);
                count += (m - 1);
                while (data.Count != 0 && count > data.Count - 1)
                    count -= data.Count;
            }
            return ans;
        }
    }
}
