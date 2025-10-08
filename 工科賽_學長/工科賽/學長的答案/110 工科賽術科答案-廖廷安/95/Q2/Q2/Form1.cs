using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            if (input.ToCharArray().Any(x => "01".IndexOf(x) == -1))
            {
                MessageBox.Show("欲傳遞訊息的值應是0或1");
                return;
            }

            if (input.Length > 11)
            {
                MessageBox.Show("欲傳遞訊息的長度不超過11位元");
                return;
            }

            int n = input.Length;
            int k = 0;
            while (Math.Pow(2, k) < n + k + 1)
            {
                k += 1;
            }

            int[] ham = new int[n + k];
            int[] arr = { 1, 2, 4, 8 };
            arr = arr.Take(k).ToArray();
            int times = 0;
            int curr = 0;
            for (int i = ham.Length; i >= 1; i--)
            {
                if (Array.IndexOf(arr, i) != -1)
                {
                    times += 1;
                    continue;
                }
                string s = input.Substring(ham.Length - i - times, 1);
                if (curr == 0 && s == "1")
                {
                    curr = i;
                }
                else if (s == "1")
                {
                    curr ^= i;
                }
                ham[ham.Length - i] = Convert.ToInt32(s);
            }

            for (int i = 0; i < k; i++)
            {
                int ii = Convert.ToInt32(Math.Pow(2, i));
                ham[ham.Length - ii] = Convert.ToInt32(Convert.ToString(curr, 2).PadLeft(k, '0').Substring(k - i - 1, 1));
            }

            textBox2.Text = string.Join("", ham);
        }
    }
}
