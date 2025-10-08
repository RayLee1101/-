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

namespace Q2
{
    public partial class Form1 : Form
    {
        string[] fuckArr = { "157", "204", "421", "442", "7198", "7323", "8573" };

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string isbn = textBox1.Text.Replace("-", "");
            if (isbn.ToCharArray().Select(x => x.ToString()).Any(x => "0123456798".IndexOf(x) == -1))
            {
                textBox2.Text = "輸入號碼不對";
                textBox3.Text = "輸入號碼不對";
                return;
            }
            textBox2.Text = ISBN10(isbn);
            textBox3.Text = ISBN13(isbn);
        }

        private string ISBN10(string input)
        {
            int sum = 0;
            for (int i = 0; i < input.Length; i++)
            {
                string s = input.Substring(i, 1);
                int a = Convert.ToInt32(s);
                sum += a * (10 - i);
            }

            int m = sum % 11;
            int n = 11 - m;
            string check = n.ToString();
            if (n == 10)
            {
                check = "X";
            } else if (n == 11)
            {
                check = "0";
            }
            string result = "";
            int[] arr = { 3, 4, 2 };
            string fuck = input.Substring(3, 3);
            if (fuckArr.ToList().IndexOf(fuck) != -1)
            {
                arr[1] = 3;
                arr[2] = 3;
            }
            for (int i = 0; i < 3; i++)
            {
                result += input.Substring(arr.Take(i).Sum(), arr[i]) + "-";
            }
            result += check;
            return result;
        }

        private string ISBN13(string input)
        {
            input = "978" + input;
            int sum = 0;
            for (int i = 0; i < input.Length; i++)
            {
                string s = input.Substring(i, 1);
                int a = Convert.ToInt32(s);
                a *= i % 2 == 0 ? 1 : 3;
                sum += a;
            }

            int m = sum % 10;
            int n = 10 - m;
            string result  = "";
            int[] arr = { 3, 3, 4, 2 };
            string fuck = input.Substring(6, 3);
            if ( fuckArr.ToList().IndexOf(fuck) != -1)
            {
                arr[2] = 3;
                arr[3] = 3;
            }
            for (int i = 0; i < 4; i++)
            {
                result += input.Substring(arr.Take(i).Sum(), arr[i]) + "-";
            }
            result += n.ToString();
            return result;
        }
    }
}
