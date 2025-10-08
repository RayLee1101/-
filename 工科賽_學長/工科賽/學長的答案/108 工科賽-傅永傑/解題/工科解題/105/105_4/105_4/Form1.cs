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

namespace _105_4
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
                StreamReader sr = new StreamReader(ofd.FileName);
                txtOriginal.Text = sr.ReadToEnd();
                ProcessData();
            }
        }

        private void ProcessData()
        {
            string now = "";
            bool last = false;
            string data = txtOriginal.Text;
            List<string> ans = new List<string>();
            string splitchar = " ";
            if (data.IndexOf(splitchar) > 20)
                splitchar = "/";
            if (data.IndexOf("：：") != -1)
                data = data.Replace("：：", "：");
            
            for (int i = 0; i < data.Length; i++)
            {
                now += data[i].ToString();
                if(data[i].ToString() == "：")
                {
                    int index = now.LastIndexOf(splitchar);
                    if (index != -1)
                    {
                        ans.Add(now.Substring(0, index).Trim());
                        now = now.Substring(index + 1, now.Length - index - 1);
                    }
                    else
                    {
                        if (now.LastIndexOf("(") != -1)
                            last = true;
                    }
                }
                else if(data[i].ToString() == ")")
                {
                    if(last)
                    {
                        ans.Add(now.Substring(0, now.LastIndexOf("(")).Trim());
                        ans.Add(now.Substring(now.LastIndexOf("(") + 1, now.LastIndexOf(")") - now.LastIndexOf("(") - 1).Trim());
                        now = "";
                        last = false;
                    }
                }
            }
            ans.Add(now.Replace("?", "").Trim());
            txtAns.Text = String.Join("\r\n", ans);
        }
    }
}
