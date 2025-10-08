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

namespace _98_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        class IP
        {
            public string message;
            public string ip;
            public string Class;
            public IP(string message, string ip, string Class)
            {
                this.message = message;
                this.ip = ip;
                this.Class = Class;
            }

            public void FixIp()
            {
                string[] data = ip.Split('.');
                string first = Convert.ToString(int.Parse(data[0]), 2).PadLeft(8, '0');
                if(this.Class == "A")
                {
                    if (first.Substring(0, 1) != "0")
                        data[0] = (256 - int.Parse(data[0])).ToString();
                }
                else if (this.Class == "B")
                {
                    if (first.Substring(0, 2) != "10")
                        data[0] = (256 - int.Parse(data[0])).ToString();
                }
                else if (this.Class == "C")
                {
                    if (first.Substring(0, 3) != "110")
                        data[0] = (256 - int.Parse(data[0])).ToString();
                }
                this.ip = String.Join(".", data);
            }

            public string GetMessage()
            {
                return $"IP：{ip}, Message：{message}";
            }
        }
        List<IP> data_ip = new List<IP>();
        private void Form1_Load(object sender, EventArgs e)
        {
            cbMask.SelectedIndex = 0;
            cbNet.SelectedIndex = 0;
            StreamReader sr = new StreamReader("test.txt");
            string row = "";
            while((row = sr.ReadLine()) != null)
            {
                string[] dd = row.Split(',');
                data_ip.Add(new IP(dd[2], dd[1], dd[0]));
                data_ip.Last().FixIp();
            }
        }

        string GetMask(int mask)
        {
            List<string> ip = new List<string>();
            string last = "";
            for (int i = 1; i <= 32; i++)
            {
                last += i <= mask ? "1" : "0";
                if (last.Length == 8)
                {
                    ip.Add(Convert.ToInt32(last, 2).ToString());
                    last = "";
                }
            }
            return String.Join(".", ip.ToArray());
        }

        public string GetMaskIP(string ip, int mask)
        {
            int[] data = ip.Split('.').Select(x => int.Parse(x)).ToArray();
            int[] masks = GetMask(mask).Split('.').Select(x => int.Parse(x)).ToArray();
            int[] new_ip = new int[] { 0, 0, 0, 0 };
            for (int i = 0; i < 4; i++)
            {
                new_ip[i] =  data[i] & masks[i]; 
            }
            return String.Join(".", new_ip);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtAns.Text = "Net：" + cbNet.SelectedItem.ToString() + Environment.NewLine;
            txtAns.Text += "Mask：" + GetMask(int.Parse(cbMask.SelectedItem.ToString())) + Environment.NewLine;
            txtAns.Text += "---------------------------------------------------------" + Environment.NewLine;
            data_ip.ForEach(x =>
            {
                if(GetMaskIP(x.ip, int.Parse(cbMask.SelectedItem.ToString())) == GetMaskIP(cbNet.SelectedItem.ToString(), int.Parse(cbMask.SelectedItem.ToString())))
                {
                    txtAns.Text += x.GetMessage() + Environment.NewLine;
                } 
            });
        }
    }
}
