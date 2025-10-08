using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string data = "";
        string style = "<style>.m{background-color:yellow;}</style>";
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog opf = new OpenFileDialog();
            opf.Filter = "Image File(*.jpg;*.gif)|*.jpg;*.gif";
            opf.ShowDialog();
            data = System.IO.File.ReadAllText(opf.FileName);
            string a = WebUtility.HtmlEncode(data).Replace("\r\n", "<br>");
            webBrowser1.DocumentText = style+$"<div style='max-width=500px'><pre'>{a}</pre></div>";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string k = textBox1.Text;
            int i = data.IndexOf(k);
            List<int> o = new List<int>();
            while (i != -1)
            {
                o.Add(i);
                i = data.IndexOf(k,i+1);
            }
            string a = WebUtility.HtmlEncode(data).Replace("\r\n", "<br>");
            a = a.Replace(k,"<span class='m'>"+k+"</span>");
            count.Text = o.Count() + "";
            webBrowser1.DocumentText = style + $"<div style='max-width=500px'><pre'>{a}</pre></div>";

        }
    }
}
