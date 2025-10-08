using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _97_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<string> outset = new List<string>() { "157", "204", "421", "442", "7198", "7323", "8573" };
        private void button1_Click(object sender, EventArgs e)
        {
            string data = String.Join("",txtData.Text.Split('-'));
            int result = 0;
            if(data.Length != 9)
            {
                txtisbn10.Text = "輸入號碼不對";
                txtisbn13.Text = "輸入號碼不對";
                return;
            }
            int S = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if(int.TryParse(data[i].ToString(),out result))
                {
                    S += result * (10 - i);
                }
                else
                {
                    txtisbn10.Text = "輸入號碼不對";
                    txtisbn13.Text = "輸入號碼不對";
                    return;
                }
            }
            int M = S % 11;
            int N = 11 - M;
            data += new string[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "X", "0" }[N];
            OutISBN10(data);
            data = "978" + data.Substring(0, 9);
            S = 0;
            for (int i = 0; i < data.Length; i++)
            {
                S += int.Parse(data[i].ToString()) * ((i % 2 == 0) ? 1 : 3);
            }
            data += (S % 10 == 0 ? 0 : 10 - (S % 10)).ToString() ;
            OutISBN13(data);
        }
        void OutISBN10(string data)
        {
            txtisbn10.Text = data.Substring(0, 3) + "-";
            if (outset.IndexOf(data.Substring(3, 3)) != -1)
                txtisbn10.Text += data.Substring(3, 3) + "-" + data.Substring(6, 3) + "-" + data.Substring(9, 1);
            else if (outset.IndexOf(data.Substring(3, 4)) != -1)
                txtisbn10.Text += data.Substring(3, 4) + "-" + data.Substring(7, 2) + "-" + data.Substring(9, 1);
        }
        void OutISBN13(string data)
        {
            txtisbn13.Text = data.Substring(0, 3) + "-" + data.Substring(3, 3) + "-";
            if (outset.IndexOf(data.Substring(6, 3)) != -1)
                txtisbn13.Text += data.Substring(6, 3) + "-" + data.Substring(9, 3) + "-" + data.Substring(12, 1);
            else if (outset.IndexOf(data.Substring(6, 4)) != -1)
                txtisbn13.Text += data.Substring(6, 4) + "-" + data.Substring(10, 2) + "-" + data.Substring(12, 1);
        }
    }
}
