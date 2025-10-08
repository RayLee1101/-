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

namespace north_105_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = Environment.CurrentDirectory;
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                for (int i = 1; i <= 5; i++)
                {
                    Controls["txt" + i.ToString()].Text = "";
                }
                List<string> fruit = new List<string>();
                StreamReader sr = new StreamReader(ofd.FileName, Encoding.Default);
                string row = "";
                while((row = sr.ReadLine()) != null)
                {
                    string[] data = row.Split('、');
                    foreach (var item in data)
                    {
                        fruit.Add(item);
                    }
                }
                string[] ans = fruit.OrderByDescending(x => fruit.Count(y => x == y)).Distinct().ToArray();
                for (int i = 0; i < Math.Min(4, ans.Length - 1); i++)
                {
                    Controls["txt" + (i + 1).ToString()].Text = ans[i];
                }
                txt5.Text = ans.Last();
            }
        }
    }
}
