using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _102_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int n = -1;
        private void txtquantity_TextChanged(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            n = -1;
            if(int.TryParse(txtquantity.Text, out n))
            {
                lblTip.Text = "請輸入m1~m" + n.ToString() + "的矩陣大小<維度>：";
                for (int i = 1;i<=n;i++)
                {
                    Label l = new Label();
                    l.Text = "m" + i.ToString() + "的矩陣大小：";
                    l.Location = new Point(0, 24 * (i));
                    TextBox tb = new TextBox();
                    tb.Name = "m" + i.ToString() + "_width";
                    tb.Size = new Size(50, 22);
                    tb.Location = new Point(240, 24 * (i));
                    TextBox tb2 = new TextBox();
                    tb2.Name = "m" + i.ToString() + "_height";
                    tb2.Size = new Size(50, 22);
                    tb2.Location = new Point(300, 24 * (i));
                    panel1.Controls.Add(l); panel1.Controls.Add(tb); panel1.Controls.Add(tb2);
                }
            }
        }
        List<int> p = new List<int>();
        private void button1_Click(object sender, EventArgs e)
        {
            if(n >= 1)
            {
                int[,] m = new int[n + 1, n + 1];
                p = new List<int>();
                p.Add(Convert.ToInt32(panel1.Controls["m1_width"].Text));
                for(int i = 1;i<=n;i++)
                {
                    p.Add(Convert.ToInt32(panel1.Controls["m" + i.ToString() +"_height"].Text));
                }
                str = new List<string>();
                int min = Find_min(1, n);
                str.Reverse();
                List<string> elements = new List<string>();
                while(str.Count != 1)
                {
                    if(elements.FindIndex(x => x == str[1]) == -1)
                    {
                        elements.Add(str[0]);
                        elements.Add(str[1]);
                        str[0] = "<" + str[0] + " " + str[1] + ">";
                    }
                    
                    str.RemoveAt(1);
                }
                lblorder.Text = "矩陣相乘的次序為：" + str.First() + Environment.NewLine + Environment.NewLine + "最少的乘法運算次數：" + min.ToString();
                
            }
        }
        List<string> str = new List<string>();
        int Find_min(int i, int j)
        {
            if (i == j)
                return 0;
            str.Add("m" + j.ToString());
            str.Add("m" + i.ToString());
            if (i == j - 1)
                return p[i - 1] * p[i] * p[i + 1];
            int min = p[i - 1] * p[i] * p[j];
            List<string> list = new List<string>(str);
            for(int k = i;k < j;k ++)
            {
                str = new List<string>(list);
                int tmp = Find_min(i, k) + Find_min(k + 1, j) + p[i - 1] * p[k] * p[j];
                if (tmp < min)
                {
                    min = tmp;
                }  
            }
            return min;
        }
    }
}
