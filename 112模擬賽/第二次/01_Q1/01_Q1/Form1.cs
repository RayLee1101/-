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

namespace _01_Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] str = textBox1.Text.Split('=');
            string unknow = "x";
            double _x2 = 0, _x1 = 0, _x0 = 0;
            string[] symbol = new string[] { "+", "-", "*", "/", "(", ")", "^" };
            foreach (char c in str[0])
                if (Convert.ToInt32(c) >= 65 && Convert.ToInt32(c) <= 90 || Convert.ToInt32(c) >= 97 && Convert.ToInt32(c) <= 122)
                    unknow = c.ToString();
            string left = easy(str[0]);
            string right = easy(str[1]);
            string search = $"{unknow}^2";
            int index_x2 = left.IndexOf($"{unknow}^2");
            if (index_x2 != -1)
            {
                MessageBox.Show(left[index_x2-2].ToString());
                if(index_x2 <= 2 )
                {
                    int n = 1;
                    if (left[index_x2 - 1] == '*')
                        n *= Convert.ToInt32(left[index_x2-2]);
                    else if (left[index_x2 - 1] == '/')
                        n /= Convert.ToInt32(left[index_x2 - 2]);
                    _x2 += n;
                }
                if (index_x2 - 3 >= left.Length)
                {
                    int n = 1;
                    if (left[index_x2 + 3] == '*')
                        n *= Convert.ToInt32(left[index_x2 + 4]);
                    else if (left[index_x2 + 3] == '/')
                        n /= Convert.ToInt32(left[index_x2 + 4]);
                    _x2 += n;
                }
            }
            MessageBox.Show(_x2.ToString());

            if (_x2 == 0)
            {
                label3.Text = $"{unknow}={-1*_x0 / _x1}";
            }
            else
            {
                int result1 = (int)(-1 * _x1 + Math.Sqrt(_x1 * _x1 - 4 * _x2 * _x0) / 2 * _x2);
                int result2 = (int)(-1 * _x1 - Math.Sqrt(_x1 * _x1 - 4 * _x2 * _x0) / 2 * _x2);
                label3.Text = $"{unknow}={result1}, {unknow}={result2}";
            }
        }
        public string easy(string str)
        {
            return str;
        }
    }
}
