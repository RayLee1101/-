using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace 呂玉帆_Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        TextBox[] t;
        int hj = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
            t = new TextBox[20];
            t[0] = textBox1;
            for (int i = 1; i < 20; i++)
            {
                t[i] = new TextBox();
                t[i].Multiline = true;
                t[i].Size = textBox1.Size;
                t[i].Location = new Point(textBox1.Location.X, textBox1.Location.Y + 31 * i);
                this.Controls.Add(t[i]);
                t[i].Visible = false;
            }
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            hj++;
            if (hj == 19) { button2.Enabled = false; }
            t[hj].Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g=pictureBox1.CreateGraphics();
            g.Clear(this.BackColor);
            Pen p=new Pen(Color.Black,2);
            g.DrawLine(p,250,0,250,500);
            g.DrawLine(p, 0,250, 500,250);
            g = pictureBox1.CreateGraphics();
            Pen p1 = new Pen(Color.Gray, 2);
            for (int j = 0; j <= 20;j+=5)
            {
                     g.DrawLine(p1, j * 25, 0, j * 25, 500);
                    g.DrawLine(p1, 0, j *25, 500, j * 25);
                
            }
            p1 = new Pen(Color.Gray,1);
            for (int j = 0; j <=20; j++)
            {
                    g.DrawLine(p1, j * 25, 0, j * 25, 500);
                    g.DrawLine(p1, 0, j * 25, 500, j * 25);

            }
            g.DrawLine(p, 250, 0, 250, 500);
            g.DrawLine(p, 0, 250, 500, 250);
            g.TranslateTransform(250,250);
            for (int i = -10; i <=10; i+=5)
            {
                if (i == 10) { g.DrawString((i).ToString(), new Font("新細明體體", 8), p.Brush, i * 25 - 15, 8); }
                else
                {
                    g.DrawString((i).ToString(), new Font("新細明體體", 8), p.Brush, i * 25, 8);
                }
                
            }
            for (int i = -10; i <= 10; i += 5)
            {
                if (i == -10) { g.DrawString((i).ToString(), new Font("新細明體體", 8), p.Brush, -20, i*25*-1-20); }
                else if (i!=0)
                {
                    g.DrawString((i).ToString(), new Font("新細明體體", 8), p.Brush,-15, i*25*-1);
                }

            }
            for (int i = 0; i <= hj; i++)
            {
                string[] imdd;
                imdd = ch(t[i].Text);
                if (imdd.Length == 1 && imdd[0].ToString() == "errow") { continue; }
                bool ll = t[i].Text.Substring(0, 1).ToLower().ToString() == "y";
                Random o=new Random();
                int r1=o.Next(0,256);
                int g1=o.Next(0,256);
                int b1=o.Next(0,256);
                b1 = r1 + g1 > 400 ? 400-255 : r1 + g1;
                b1 = b1 > 255 ? 255 : b1;
                Pen ppp=new Pen(Color.FromArgb(r1,g1,b1),1);
                float d=(float) 0.001;
                for (float j = -10; j <= 10; j += d)
                {
                    if (ll)
                    {
                        g.FillEllipse(ppp.Brush, j * 25, ma(imdd, j) * 25 * -1,2,2);
                    }
                    else
                    {
                        g.FillEllipse(ppp.Brush,  ma(imdd, j) * 25 ,j * 25*-1, 2, 2);
                    }
                }
            }
        }
        public float ma(string[] a, float inp)
        {
            a = a.Select(v => v == "x" ? inp.ToString() : v).ToArray();
            string[] k = new string[] { "sin", "cos", "^", "*", "/", "-", "+" };
            for (int i = 0; i < k.Length; i++)
            {
                int idx;
                while ((idx = Array.IndexOf(a, k[i])) != -1)
                {
                    if (i == 0)
                    {
                        a = a.Take(idx).Concat(new string[] { Math.Sin(double.Parse(a[idx + 1])).ToString() }).Concat(a.Skip(idx + 2)).ToArray();
                    }
                    else if (i == 1)
                    {
                        a = a.Take(idx).Concat(new string[] { Math.Cos(double.Parse(a[idx + 1])).ToString() }).Concat(a.Skip(idx + 2)).ToArray();
                    }
                    else if (i == 2)
                    {
                        a = a.Take(idx - 1).Concat(new string[] { Math.Pow(double.Parse(a[idx - 1]), double.Parse(a[idx + 1])).ToString() }).Concat(a.Skip(idx + 2)).ToArray();
                    }
                    else if (i == 3)
                    {
                        a = a.Take(idx - 1).Concat(new string[] { (double.Parse(a[idx - 1])*double.Parse(a[idx + 1])).ToString() }).Concat(a.Skip(idx + 2)).ToArray();
                    }
                    else if (i == 4)
                    {
                        a = a.Take(idx - 1).Concat(new string[] { (double.Parse(a[idx - 1]) / double.Parse(a[idx + 1])).ToString() }).Concat(a.Skip(idx + 2)).ToArray();
                    }
                    else if (i == 5)
                    {
                        a = a.Take(idx - 1).Concat(new string[] { (double.Parse(a[idx - 1]) + double.Parse(a[idx + 1])).ToString() }).Concat(a.Skip(idx + 2)).ToArray();
                    }
                    else if (i == 6)
                    {
                        a = a.Take(idx - 1).Concat(new string[] { (double.Parse(a[idx - 1]) - double.Parse(a[idx + 1])).ToString() }).Concat(a.Skip(idx + 2)).ToArray();
                    }
                }
            }
            return float.Parse(a[0].ToString());
        }
    
        public string [] ch(string a)
        {
            string []k=new string[]{"sin","cos","^","*","/","-","+","x"};
            a = a.ToLower().ToString();
            a=string.Join("",a.ToCharArray().Skip(2).Select(v=>v=='y'?'x':v).ToArray());
            List<string> li=new List<string>();
            while(a.Length!=0)
            {
                bool ch = false;
                double oo2;
                for (int i=0;i<k.Length;i++)
                {
                    if (a.Length>=k[i].Length && a.Substring(0,k[i].Length)==k[i])
                    {
                        li.Add(k[i]);
                        a=a.Substring(k[i].Length);
                        ch=true;
                    }
                    else if (a.Length>=1 && double.TryParse(a.Substring(0,1),out oo2))
                    {
                        int []to=k.Select(v=>a.IndexOf(v,0)).Where(p=>p!=-1).ToArray();
                        if (to.Length != 0)
                        {
                            int min = to.Min();
                            li.Add(a.Substring(0, min));
                            a = a.Substring(min);
                        }
                        else
                        {
                            li.Add(a.Substring(0, a.Length));
                            a = a.Substring(0, 0);
                        }
                        ch=true;
                    }
                }
                if (!ch && a!="")
                {
                    return new string[]{"errow"};
                }
            }
            List<string> ou = new List<string>();
            ou = li.ToList();
            int t = 0;
            int idx = 0;
            double oo = -1;
            while ((idx = ou.IndexOf("x", t)) != -1)
            {
                  if (idx!=0 && double.TryParse(ou[idx-1],out oo))
                  {
                      ou = ou.Take(idx).Concat(new string[] { "*" }).Concat(ou.Skip(idx)).ToList();
                  }
                  t++;
            }
            return ou.ToArray();
           
        }
    }
}
