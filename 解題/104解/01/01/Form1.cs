using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            _00.Text = "1";
            _11.Text = "2";
            _22.Text = "3";
            _33.Text = "4";
        }
        public TextBox select = new TextBox();

        private void _Click(object sender, EventArgs e)
        {
            select = sender as TextBox;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            select.Text = "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            select.Text = "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            select.Text = "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            select.Text = "4";
        }
        private void button5_Click(object sender, EventArgs e)
        {
            string[][] strings = new string[][] {
                new string[] { _00.Text, _01.Text, _02.Text, _03.Text },
                new string[] { _10.Text, _11.Text, _12.Text, _13.Text },
                new string[] { _20.Text, _21.Text, _22.Text, _23.Text },
                new string[] { _30.Text, _31.Text, _32.Text, _33.Text },
            };
            string[][] lists = new string[4][]
            {
                new string[4],
                new string[4],
                new string[4],
                new string[4],
            };
            string[] str = new string[] { "1", "2", "3", "4" };
            for (int i = 0; i < strings.Length; i++)
            {
                for(int j = 0;  j < strings[i].Length; j++)
                {
                    List<string> list = new List<string>();
                    
                    for (int k = 0;  k < 4; k++)
                    {
                        list.Add(strings[i][k]);
                        list.Add(strings[k][j]);
                    }
                    var where = list.Where(x => !string.IsNullOrEmpty(x)).ToList();
                    var group = where.GroupBy(x => x).ToList();
                    var select = group.Select(x => x.Key).ToList();
                    var result = str.Except(select).ToList();
                    if (strings[i][j] == "")
                    {
                        lists[i][j] = string.Join(", ", result);
                    }
                    else
                    {
                        lists[i][j] = strings[i][j];
                    }
                }
            }
            _00.Text = lists[0][0]; _01.Text = lists[0][1]; _02.Text = lists[0][2]; _03.Text = lists[0][3];
            _10.Text = lists[1][0]; _11.Text = lists[1][1]; _12.Text = lists[1][2]; _13.Text = lists[1][3];
            _20.Text = lists[2][0]; _21.Text = lists[2][1]; _22.Text = lists[2][2]; _23.Text = lists[2][3];
            _30.Text = lists[3][0]; _31.Text = lists[3][1]; _32.Text = lists[3][2]; _33.Text = lists[3][3];
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string[][] strings = new string[][] {
                new string[] { _00.Text, _01.Text, _02.Text, _03.Text },
                new string[] { _10.Text, _11.Text, _12.Text, _13.Text },
                new string[] { _20.Text, _21.Text, _22.Text, _23.Text },
                new string[] { _30.Text, _31.Text, _32.Text, _33.Text },
            };
            label1.Text = "成功";
            foreach(string[] s in strings)
            {
                var length = s.Where(x => x == "").ToList();
                if (length.Count > 0) label1.Text = "失敗";
                var str = s.GroupBy(x => x).ToList();
                if (str.Count < 4) label1.Text = "失敗";
            }
            for(int i = 0; i < strings.Length;i++)
            {
                List<string> list = new List<string>();
                for(int j = 0 ; j < strings[i].Length; j++)
                {
                    list.Add(strings[j][i]);
                }
                var str = list.GroupBy(x => x).ToList();
                if (str.Count < 4) label1.Text = "失敗";
                var length = list.Where(x => x == "").ToList();
                if (length.Count > 0) label1.Text = "失敗";
            }
        }
    }
}
