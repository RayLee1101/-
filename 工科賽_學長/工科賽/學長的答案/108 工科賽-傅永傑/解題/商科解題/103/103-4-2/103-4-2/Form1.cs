using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace _103_4_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        StreamWriter sw = new StreamWriter(Directory.GetCurrentDirectory() + @"\out.txt");
        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i < 3; i++)
            {
                StreamReader sr = new StreamReader(Directory.GetCurrentDirectory() + @"\in" + i + ".txt");
                Write(sr);
                sw.WriteLine();
            }
            sw.Close();
        }
        private void Write(StreamReader sr)
        {
            int count = Convert.ToInt32(sr.ReadLine());
            for (int i = 0; i < count; i++)
            {
                string[] row = sr.ReadLine().Split(',');
                int node = Convert.ToInt32(row[0]);
                int treecount = Convert.ToInt32(row[1]);
                int start = Convert.ToInt32(row[2]);
                int root = 0;
                string[][] road = new string[node][];
                for (int j = 0; j < node; j++) { 
                    string str = sr.ReadLine();
                    str = new System.Text.RegularExpressions.Regex("[\\s]+").Replace(str," ");
                    road[j] = str.Split(' ');
                    if (road[j][1] == "999") 
                    {
                        root = j;
                    }
                }
                for (int j = 1; j <=treecount; j++)
                {
                    RunTree(root, start, road, new List<string>(), j);
                    if (j != treecount)
                    {
                        sw.Write(",");
                    }
                }
                sw.WriteLine();
            }
        }
        void RunTree(int root, int start, string[][] road,List<string> walk,int treeNum)
        {
            if (root == Convert.ToInt32( road[start][treeNum]))
            {
                sw.Write(walk.Count + 1);
            }
            else if (walk.IndexOf(road[start][treeNum]) == -1)
            {
                walk.Add(road[start][treeNum]);
                RunTree(root,Convert.ToInt32(road[start][treeNum]),road,walk,treeNum);
            }
        }
    }
}
