using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            HashSet<String> t = new HashSet<string>();
            Random r = new Random();
            while(t.Count() < 4)
            {
                t.Add(""+((char)r.Next(97,123)));
            }
            textBox1.Text = t.ToList()[0];
            textBox2.Text = t.ToList()[1];
            textBox3.Text = t.ToList()[2];
            textBox4.Text = t.ToList()[3];
            textBox5.Text = r.Next(1,999)+"";
            textBox6.Text = r.Next(1,999)+"";
            textBox7.Text = r.Next(1,999)+"";
            textBox8.Text = r.Next(1,999)+"";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<o> s = new List<o>();
            s.Add(new o(textBox1.Text,Convert.ToInt32(textBox5.Text)));
            s.Add(new o(textBox2.Text,Convert.ToInt32(textBox6.Text)));
            s.Add(new o(textBox3.Text,Convert.ToInt32(textBox7.Text)));
            s.Add(new o(textBox4.Text,Convert.ToInt32(textBox8.Text)));
            List<o> ss = new List<o>(s);
            while (true)
            {
                s = new List<o>(s.OrderBy((a) =>
                {
                    return a.count;
                }).ToArray());
                o m1 = s[0];
                o m2 = s[1];
                o n = new o("",m1.count+m2.count);
                m1.p = n;
                m2.p = n;
                n.c.Add(m1);
                n.c.Add(m2);
                s.Remove(m1);
                s.Remove(m2);
                s.Add(n);
                if (s.Count() == 1)
                {
                    break;
                }
            }

            double nc = 0;
            double cc = 0;
            foreach(o oo in ss)
            {
                nc += oo.count * 2;
                cc += oo.l() * oo.count;
            }
            textBox9.Text = nc + "";
            textBox10.Text = cc + "";

            textBox11.Text = (((double)nc)/cc)+"";

        }
    }

    class o
    {
        public int count = 0;
        public o p = null;
        public List<o> c = new List<o>();
        public string s;

        public o(string s,int count)
        {
            this.s = s;
            this.count = count;
        }

        public int l()
        {
            if (p != null)
            {
                return p.l()+1;
            }
            else
            {
                return 0;
            }
        }
    }
}
