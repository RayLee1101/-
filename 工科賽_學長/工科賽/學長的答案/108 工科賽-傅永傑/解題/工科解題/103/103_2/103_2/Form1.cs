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

namespace _103_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lildata.View = View.Details;
            lildata.Columns.Add("筆數", 50);
            lildata.Columns.Add("體重", 50);
            lildata.Columns.Add("身高", 50);
            lilresult.View = View.Details;
            lilresult.Columns.Add("分堆結果", 150);
            lil0.View = View.Details;
            lil0.Columns.Add("筆數", 50);
            lil0.Columns.Add("體重", 50);
            lil0.Columns.Add("身高", 50);
            lil1.View = View.Details;
            lil1.Columns.Add("筆數", 50);
            lil1.Columns.Add("體重", 50);
            lil1.Columns.Add("身高", 50);
            lil2.View = View.Details;
            lil2.Columns.Add("筆數", 50);
            lil2.Columns.Add("體重", 50);
            lil2.Columns.Add("身高", 50);
        }
        public class People
        {
            public float height;
            public float weight;
            public int count;
            public int group;
            public People(float weight, float height, int count)
            {
                this.height = height;
                this.weight = weight;
                this.count = count;
            }
        }
        List<People> peoples = new List<People>();
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = Environment.CurrentDirectory;
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                Random ra = new Random(Guid.NewGuid().GetHashCode());
                peoples = new List<People>();
                StreamReader sr = new StreamReader(ofd.FileName, Encoding.Default);
                string[] data = sr.ReadLine().Split(' ');
                int n = int.Parse(data[0]);
                for(int i = 0;i< n;i++)
                {
                    string[] row = sr.ReadLine().Split(' ');
                    peoples.Add(new People(float.Parse(row[0]), float.Parse(row[1]), i));
                    if (i > 2)
                        peoples[i].group = ra.Next(0, 3);
                    else
                        peoples[i].group = i;
                    ListViewItem lvi = new ListViewItem(new string[] { i.ToString(), float.Parse(row[0]).ToString(), float.Parse(row[1]).ToString() });
                    lildata.Items.Add(lvi);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            lilresult.Items.Clear();
            lil0.Items.Clear();
            lil1.Items.Clear();
            lil2.Items.Clear();
            for (int times = 0; times < 200; times++)
            {
                List<People> new_peoples = new List<People>(peoples);
                for (int i = 0; i < new_peoples.Count; i++)
                {
                    double min = 2147483647;
                    int min_group = 0;
                    for (int j = 0; j < 3; j++)
                    {
                        double ave_height = peoples.Where(x => x.group == j).Select(x => x.height).Average();
                        double ave_weight = peoples.Where(x => x.group == j).Select(x => x.weight).Average();
                        double val = Math.Sqrt(Math.Pow(new_peoples[i].height - ave_height, 2) + Math.Pow(new_peoples[i].weight - ave_weight, 2));
                        if (min > val)
                        {
                            min = val;
                            min_group = j;
                        }  
                    }
                    new_peoples[i].group = min_group;
                }
                peoples = new List<People>(new_peoples);
            }
            for(int i = 0;i< peoples.Count;i++)
            {
                ListViewItem lvi = new ListViewItem(new string[] { $"第{peoples[i].count}筆屬於{peoples[i].group}堆" });
                lilresult.Items.Add(lvi);
            }
            List<People> l1 = peoples.Where(x => x.group == 0).ToList();
            for (int i = 0; i < l1.Count; i++)
            {
                ListViewItem lvi = new ListViewItem(new string[] { l1[i].count.ToString(), l1[i].weight.ToString(), l1[i].height.ToString() });
                lil0.Items.Add(lvi);
            }
            List<People> l2 = peoples.Where(x => x.group == 1).ToList();
            for (int i = 0; i < l2.Count; i++)
            {
                ListViewItem lvi = new ListViewItem(new string[] { l2[i].count.ToString(), l2[i].weight.ToString(), l2[i].height.ToString() });
                lil1.Items.Add(lvi);
            }
            List<People> l3 = peoples.Where(x => x.group == 2).ToList();
            for (int i = 0; i < l3.Count; i++)
            {
                ListViewItem lvi = new ListViewItem(new string[] { l3[i].count.ToString(), l3[i].weight.ToString(), l3[i].height.ToString() });
                lil2.Items.Add(lvi);
            }
        }
    }
}
