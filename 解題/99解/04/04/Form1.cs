using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public bool direction = false;
        public bool air = false;
        private void button1_Click(object sender, EventArgs e)
        {
            direction = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            direction = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            air = !air;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            res.Text = "";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int num = (Convert.ToInt32(textBox1.Text) - 1) / 2;
            List<List<string>> result = new List<List<string>>();
            for(int i = 0; i <= num; i++)
            {
                List<string> list = new List<string>();
                for(int j = 0; j < num * 2 + 1; j++)
                    list.Add("　");
                result.Add(list);
            }
            for(int i = 0; i < result.Count; i++)
            {
                if (air & i < result.Count - 1)
                {

                    result[i][num + i] = "＊";
                    result[i][num - i] = "＊";
                }
                else
                {
                    for(int j = num - i; j <= num + i; j++)
                        result[i][j] = "＊";
                }
            }
            if (direction)
                result.Reverse();
            res.Text = string.Join("\n", result.Select(x => string.Join("", x)));
        }
    }
}
