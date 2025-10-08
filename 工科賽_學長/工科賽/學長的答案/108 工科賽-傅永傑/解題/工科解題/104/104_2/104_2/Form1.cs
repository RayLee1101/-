using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _104_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            string[] data = txtName.Text.Split(new string[] { "\r\n" }, StringSplitOptions.None);
            txtSoundex.Text = "";
            int last = 0;
            for (int i = 0; i < data.Length; i++)
            {
                string ans = "";
                ans += data[i][0].ToString();
                last = Get_Soundex(data[i][0].ToString());
                for (int j = 1; j < data[i].Length; j++)
                {
                    if ("AEIOUYWH".IndexOf(data[i][j].ToString()) != -1)
                    {
                        last = 0;
                        continue;
                    }
                    int soundex = Get_Soundex(data[i][j].ToString());
                    if (soundex != last)
                        ans += soundex.ToString();
                    last = soundex;
                }
                ans = ans.PadRight(4, '0');
                ans = ans.Substring(0, 4);
                txtSoundex.Text += ans + Environment.NewLine;
            }
        }

        int Get_Soundex(string word)
        {
            if ("BPFV".IndexOf(word) != -1)
                return 1;
            else if ("CSKGJQXZ".IndexOf(word) != -1)
                return 2;
            else if ("DT".IndexOf(word) != -1)
                return 3;
            else if ("L".IndexOf(word) != -1)
                return 4;
            else if ("MN".IndexOf(word) != -1)
                return 5;
            else if ("R".IndexOf(word) != -1)
                return 6;
            return 0;
        }
    }
}
