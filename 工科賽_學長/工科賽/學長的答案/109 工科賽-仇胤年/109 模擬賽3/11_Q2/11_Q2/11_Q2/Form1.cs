using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _11_Q2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dlist.Add(new int[] { 0, 1, 2 });
            dlist.Add(new int[] { 3, 4, 5 });
            dlist.Add(new int[] { 6, 7, 8 });
            dlist.Add(new int[] { 0, 3, 6 });
            dlist.Add(new int[] { 1, 4, 7 });
            dlist.Add(new int[] { 2, 5, 8 });
            dlist.Add(new int[] { 0, 4, 8 });
            dlist.Add(new int[] { 2,4,6 });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
            textBox8.Text = "";
            textBox9.Text = "";
            textBox10.Text = "";
            textBox1.ForeColor = Color.Black;
            textBox2.ForeColor = Color.Black;
            textBox3.ForeColor = Color.Black;
            textBox4.ForeColor = Color.Black;
            textBox5.ForeColor = Color.Black;
            textBox6.ForeColor = Color.Black;
            textBox7.ForeColor = Color.Black;
            textBox8.ForeColor = Color.Black;
            textBox9.ForeColor = Color.Black;
            textBox10.ForeColor = Color.Black;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sum = Convert.ToInt32(textBox10.Text);
            int[] data = new int[9];
            data[0] = d(textBox1);
            data[1] = d(textBox2);
            data[2] = d(textBox3);
            data[3] = d(textBox4);
            data[4] = d(textBox5);
            data[5] = d(textBox6);
            data[6] = d(textBox7);
            data[7] = d(textBox8);
            data[8] = d(textBox9);
            int[] use = new int[sum];
            foreach (int a in data)
            {
                if (a != -1)
                {
                    use[a] = 1;
                }
            }
            if (s(use, data, sum,0))
            {
                textBox1.Text = data[0] + "";
                textBox2.Text = data[1] + "";
                textBox3.Text = data[2] + "";
                textBox4.Text = data[3] + "";
                textBox5.Text = data[4] + "";
                textBox6.Text = data[5] + "";
                textBox7.Text = data[6] + "";
                textBox8.Text = data[7] + "";
                textBox9.Text = data[8] + "";
            }
            else
            {
                MessageBox.Show("找不到答案");
            }


        }

        public bool s(int[] use,int[] data,int sum,int i)
        {
            if (i == 9 && check(data, sum))
            {
                return true;
            }
            if (i == 9)
            {
                return false;
            }

            if(data[i] != -1){
                return s(use,data,sum,i+1);
            }

            for (int j=1;j<=use.Length-1;j++) {
                if (use[j] == 1)
                {
                    continue;
                }
                data[i] = j;
                use[j] = 1;
                if(s(use,data,sum,i+1)){
                    return true;
                }
                data[i] = -1;
                use[j] = 0;
            }
            
            return false;
        }

        List<int[]> dlist = new List<int[]>();
        public bool check(int[] data,int sum) {
            foreach (int[] d in dlist) 
            {
                int s = 0;
                foreach (int i in d)
                {
                    if (data[i] == -1)
                    {
                        return false;
                    }
                    s += data[i];
                }
                if (s != sum) {
                    return false;
                }
            }
            return true;
        }

        public int d(TextBox a)
        {
            if(a.Text == ""){
                a.ForeColor = Color.Red;
                return -1;
            }
            a.ForeColor = Color.Black;
            int b = Convert.ToInt32(a.Text);
            return b;
        }
    }
}
