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

namespace _102_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<int> ans = new List<int>();
        string[][] map = new string[10][];
        List<int> cost = new List<int>() { 0 };
        private void Form1_Load(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("input.txt");
            map = map.Select(x => new string[10]).ToArray();
            string row = "";
            while ((row = sr.ReadLine()) != null)
            {
                string[] data = row.Split(' ');
                map[Convert.ToInt32(data[0])][Convert.ToInt32(data[1])] = data[2];
            }
            int start = 1;
            int end = 7;
            Walking(end, start, new List<int>() { start }, new List<int>() { 0 });
            lbltotal.Text = "最低成本值總和:" + cost.Sum();
            lblorder.Text = "路徑次序:";
            lblnumber.Text = "連線數值: ";
            for (int i = 0; i < ans.Count; i++)
            {
                int length = cost[i].ToString().Length;
                lblorder.Text += " " + ans[i].ToString().PadLeft(length + 1);
                lblnumber.Text += " " + cost[i].ToString();
            }
        }
        void Walking(int end, int now, List<int> walk, List<int> nowcost)
        {
            if (!(cost.Count != 1 && nowcost.Sum() > cost.Sum()))
            {
                for (int i = 1; i <= 9; i++)
                {
                    if (map[now][i] != null && walk.FindIndex(x => x == i) == -1)
                    {
                        List<int> newwalk = new List<int>(walk);
                        newwalk.Add(i);
                        List<int> newcost = new List<int>(nowcost);
                        newcost.Add(Convert.ToInt32(map[now][i]));
                        if (end == i)
                        {
                            if ((newcost.Sum() < cost.Sum() && cost.Count != 1) || cost.Count == 1)
                            {
                                ans = newwalk;
                                cost = newcost;
                            }
                        }
                        else
                        {
                            Walking(end, i, newwalk, newcost);
                        }
                    }
                }
            }
        }
    }
}
