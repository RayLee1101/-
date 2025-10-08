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

namespace Q6
{
    public partial class Form1 : Form
    {
        List<Mess> messes;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var range = Enumerable.Range(0, 33).Select(x => (object)x).ToArray();
            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(range);
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;

            messes = new List<Mess>();
            FileStream fileStream = new FileStream(Application.StartupPath + "\\test.txt", FileMode.Open);
            StreamReader reader = new StreamReader(fileStream, Encoding.Default);
            string line = reader.ReadLine();
            while (line != null)
            {
                var split = line.Split(',').ToList();
                string ip = split[1];
                string front = string.Join(".", ip.Split('.').ToList().Take(3));
                messes.Add(new Mess()
                {
                    Type = split[0],
                    IP = split[1],
                    Front = front,
                    Message = split[2]
                });
                line = reader.ReadLine();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int mask = (int)comboBox2.SelectedItem;
            string binaryMask = "";
            for (int i = 0; i < mask; i++)
            {
                binaryMask += "1";
            }
            binaryMask = binaryMask.PadRight(32, '0');

            string net = comboBox1.Text;
            var split = net.Split('.').Select(x => Convert.ToInt32(x)).ToList();
            string binaryNet = "";
            for (int i = 0; i < 4; i++)
            {
                binaryNet += Convert.ToString(split[i], 2).PadLeft(8, '0');
            }
            string afterNet = "";
            for (int i = 0; i < 32; i++)
            {
                int result = Convert.ToInt32(binaryMask.Substring(i, 1)) & Convert.ToInt32(binaryNet.Substring(i, 1));
                afterNet += result.ToString();
            }
            string strNet = "";
            string strMask = "";
            for (int i = 0; i < 4; i++)
            {
                string s = binaryMask.Substring(i * 8, 8);
                strMask += Convert.ToInt32(s, 2).ToString() + ".";
                s = afterNet.Substring(i * 8, 8);
                strNet += Convert.ToInt32(s, 2).ToString() + "."; ;
            }
            strMask = strMask.Trim('.');
            strNet = strNet.Trim('.');

            textBox1.Text = "";
            textBox1.Text += $"Net：{strNet}\r\n";
            textBox1.Text += $"Mask：{strMask}";
            textBox1.Text += "--------------------------------------------------------------\r\n";
            string front = string.Join(".", strNet.Split('.').Take(3));
            var list = messes.Where(x => x.Front == front).ToList();
            textBox1.Text += string.Join("\r\n", list.Select(x => $"IP：{x.IP}, Message：{x.Message}"));
        }
    }
    public class Mess
    {
        public string Type { get; set; }
        public string Front { get; set; }
        public string IP { get; set; }
        public string Message { get; set; }
    }
}
