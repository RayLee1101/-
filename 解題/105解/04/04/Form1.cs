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

namespace _04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog1.FileName;
                string fileContent = File.ReadAllText(filePath, Encoding.UTF8);
                MessageBox.Show(fileContent);
                textBox1.Text = fileContent;
                string[] str = fileContent.Split(':');
                for(int i = 0; i < str.Length - 1; i+=2)
                {
                    textBox2.Text += str[i] + ":" + str[i + 1] + "\r\n";
                    
                }
            }
        }
    }
}
