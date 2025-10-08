using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _95_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtData.Text.Length > 11)
            {
                txtAns.Text = "欲傳遞訊息的長度不超過11位元";
                return;
            }
            if(txtData.Text.Replace("0","").Replace("1", "") != "")
            {
                txtAns.Text = "欲傳遞訊息的值應是0或1";
                return;
            }
            string data = txtData.Text;
            int n = txtData.Text.Length;
            int k = 0;
            for (int i = 1; i < 100; i++)
            {
                if(Math.Pow(2, i) >= n + i + 1)
                {
                    k = i;
                    break;
                }
            }
            int count = 0;
            List<string> list = new List<string>();
            for (int i = k + n; i >= 1; i--)
            {
                if((i & (i - 1)) != 0)
                {
                    if (data[count].ToString() == "1")
                        list.Add(Convert.ToString(i, 2).PadLeft(k, '0'));
                    if(list.Count == 2)
                    {
                        string row = "";
                        for (int j = 0; j < k; j++)
                        {
                            if (list[0][j].ToString() == list[1][j].ToString())
                                row += "0";
                            else
                                row += "1";
                        }
                        list.RemoveAll(x => x != "");
                        list.Add(row);
                    }
                    count += 1;
                }
            }
            string ans = "";
            count = 0;
            int count2 = 0;
            for (int i = k + n; i >= 1; i--)
            {
                if((i & (i - 1)) == 0)
                {
                    ans += list.First()[count2].ToString();
                    count2 += 1;
                }
                else
                {
                    ans += data[count];
                    count += 1;
                }
            }
            txtAns.Text = ans;
        }
    }
}
