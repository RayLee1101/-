using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace CRC產生器
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int G = int.Parse(txtG.Text);
            string hex = "";
            for (int i = 0; i < txtData.Text.Length; i++)
            {
                int num = txtData.Text[i];
                hex += Convert.ToString(num, 16);
            }
            int ans = 0;
            for (int i = 0; i < G; i++)
            {
                if (Convert.ToInt64(hex + Convert.ToString(i, 16).PadLeft(4, '0'), 16) % G == 0)
                {
                    ans = i;
                    break;
                }
            }
            txtCRC.Text = Convert.ToString(ans, 16).ToUpper();
            StringBuilder sb = new StringBuilder(txtCRC.Text);
            sb.Insert(2, " ");
            txtCRC.Text = sb.ToString();
        }
    }
}
