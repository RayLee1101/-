using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Drawing2D;

namespace _04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public List<List<int>>  data = new List<List<int>>();
        public double all = 0, all_num = 0;
        private void 選取資料ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string path = openFileDialog.FileName;
                string[] content = File.ReadAllLines(path);
                for(int i = 0; i < content.Length; i++)
                {
                    List<int> list = content[i].Split(' ').Select(x => int.Parse(x)).ToList();
                    all += list.Count;
                    all_num += list.Sum();
                    string str = String.Join("   ", content[i].Split(' ').Select(x=>(int.Parse(x).ToString("0.00"))));
                    textBox1.Text += $"麵[{i + 1}]:   " + str + "\r\n" ;
                    data.Add(list);
                }
            }
        }

        private void 求F統計值和自由度dfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int[] df = new int[2] { data.Count - 1, (int)all - data.Count };
            double ut = all_num / all;
            double ssw = 0, ssb = 0;
            foreach (List<int> i in data)
            {
                ssb += i.Count * Math.Pow(i.Average() - ut, 2);
                foreach (int j in i)
                {
                    ssw += Math.Pow(j - i.Average(), 2);
                }
            }   
            
            double msb = ssb / df[0], msw = ssw / df[1];
            double F = msb / msw;
            textBox2.Text = "F統計值計算：\r\nF = " + F.ToString("0.000") + "\r\n自由度df:" + df[0] + "," + df[1]  ;
        }

        private void 結束ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
