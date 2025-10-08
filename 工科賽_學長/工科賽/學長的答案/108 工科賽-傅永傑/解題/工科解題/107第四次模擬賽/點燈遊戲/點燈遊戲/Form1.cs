using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 點燈遊戲
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            label = new Label[] { lbl1, lbl2, lbl3, lbl4, lbl5,lbl6, lbl7, lbl8, lbl9 };
        }
        Label[] label = new Label[] { };
        int[][] direct = new int[][]
        {
            new int[] { 0, 1, 3 },
            new int[] { 0, 1,2,4 },
            new int[] { 1,2,5 },
            new int[] { 0,3,4,6 },
            new int[] { 1,3,4,5,7 },
            new int[] { 2,4,5,8 },
            new int[] { 3,6,7 },
            new int[] { 4,6,7,8 },
            new int[] { 5,7,8 },
        };
        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < label.Length; i++)
            {
                label[i].BackColor = Color.Black;
            }
        }

        private void lbl9_Click(object sender, EventArgs e)
        {
            Label lbl = (Label)sender;
            int count = 0;
            for (int i = 0; i < direct[Array.IndexOf(label, lbl)].Length; i++)
            {
                label[direct[Array.IndexOf(label, lbl)][i]].BackColor = label[direct[Array.IndexOf(label, lbl)][i]].BackColor == Color.Yellow ? Color.Black : Color.Yellow;
            }
            for (int i = 0; i < label.Length; i++)
            {
                if (label[i].BackColor == Color.Yellow)
                    count++;
            }
            if (count == 9)
                MessageBox.Show("遊戲完成");
        }
    }
}
