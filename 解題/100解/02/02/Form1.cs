using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int cut_num = Convert.ToInt32(textBox1.Text.Split('/')[1]);
            string[] ints = textBox1.Text.Split('/')[0].Split('.');
            List<List<int>> cut = new List<List<int>>();
            for(int i = 0; i < 4; i++) 
            {
                List<int> list = new List<int>();
                for (int j = 0; j < 8; j++)
                    list.Add(0);
                cut.Add(list);
            }

            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 8; j++)
                    if (i * 8 + j < cut_num) cut[i][j] = 1;
            
            int[] intelnet = new int[4];
            for (int i = 0; i < 4; i++)
                intelnet[i] = Convert.ToInt32(ints[i]) & Convert.ToInt32(string.Join("", cut[i]), 2);
            textBox2.Text = string.Join(".", intelnet);

            string[] ip = new string[32];
            for (int i = 0; i < 32; i++)
                ip[i] =  "0";
            for (int i = 31; i >= cut_num; i--)
                ip[i] = "1";
            int[] ip2 = new int[4];
            string strings = string.Join("", ip);
            for (int i = 0; i < 4; i++)
                ip2[i] = Convert.ToInt32(strings.Substring(8 * i, 8), 2) | intelnet[i];
            textBox3.Text = string.Join(".", ip2);
            textBox4.Text = (Math.Pow(2, 32 - cut_num) - 2).ToString();
        }
    }
}
