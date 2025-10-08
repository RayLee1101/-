using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace _11_Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            string text = richTextBox1.Text;
            Regex r = new Regex("\\s");
            text = r.Replace(text,"\n");
            text = text.ToLower();
            string[] a = text.Split('\n');
            Dictionary<string, stringdata> data = new Dictionary<string, stringdata>();
            foreach(string b in a){
                if (b == "" || b == " ")
                {
                    continue;
                }
                if (!data.ContainsKey(b))
                {
                    data[b] = new stringdata(b,1);
                }
                else
                {
                    data[b].count  = data[b].count+1;
                }
            }
            List<stringdata> c = new List<stringdata>(data.Values);
            stringdata[] f = c.OrderByDescending((d) => d.count).ToArray();
            listBox1.Items.Add("總計"+f.Length+"字");
            foreach (stringdata k in f)
            {
                listBox1.Items.Add(k.data+":"+k.count);
            }

        }


        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == 0)
            {
                return;
            }
            string a = (string)listBox1.SelectedItem;
            if (a==null || a.IndexOf(":") == -1)
            {
                return;
            }
            string text = richTextBox1.Text.ToLower();
            string k = a.Split(':')[0];
            int index = text.IndexOf(k);

            richTextBox1.Select(0, text.Length);
            richTextBox1.SelectionColor = Color.Black;

            while (index != -1)
            {
                richTextBox1.Select(index,k.Length);
                richTextBox1.SelectionColor = Color.Red;
                index = text.IndexOf(k,index+1);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "";
            listBox1.Items.Clear();
        }
    }

    public class stringdata
    {
        public int count;
        public string data;
        public stringdata(string data, int count)
        {
            this.count = count;
            this.data = data;
        }
    }
}
