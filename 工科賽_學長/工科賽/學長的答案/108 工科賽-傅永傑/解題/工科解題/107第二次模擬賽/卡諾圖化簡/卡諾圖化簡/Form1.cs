using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 卡諾圖化簡
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[][] map = new string[4][];
            int count = 10;
            for (int i = 0; i < 4; i++)
            {
                map[i] = new string[4];
                for (int j = 0; j < 4; j++)
                {
                    map[i][j] = Controls["textBox" + count.ToString()].Text;
                    count++;
                }
            }

        }
    }
}
