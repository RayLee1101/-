using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _109_模擬賽2_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Graphics g;
        Bitmap img;
        private void Form1_Load(object sender, EventArgs e)
        {
            img = new Bitmap(600, 600);
            pictureBox1.Image = img;
            g = Graphics.FromImage(img);
            
            Pen p = new Pen(Color.Black,5);
            g.FillRectangle(new SolidBrush(Color.White),0,0,600,600);
            g.DrawArc(p,25,25,550, 550, 0, 360);
            p = new Pen(Color.Black, 4);
            for (int i = 1; i <= 60; i++)
            {
                double r = Math.PI/180 * (360 - i * 6);
                double x = Math.Sin(r) * 275  + 300;
                double y = Math.Cos(r) * 275 + 300;
                int l = 260;
                if (i % 5 == 0)
                {
                    l = 250;
                    double r2 = Math.PI/180 * (360 - (i * 6+180));
                    string s = i / 5+"";
                    Font f = new Font(Font.FontFamily, 20);

                    g.DrawString(s,f,new SolidBrush(Color.Black), (float)(Math.Sin(r2) * 230 + 285), (float)(Math.Cos(r2) * 230 + 285));

                }
                double x2 = Math.Sin(r) * l + 300;
                double y2 = Math.Cos(r) * l + 300;

                g.DrawLine(p, (float)x, (float)y, (float)x2, (float)y2);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //return;
            g.FillRectangle(new SolidBrush(Color.White),0,0,600,600);
            Pen p = new Pen(Color.Black, 5);
            g.DrawArc(p, 25, 25, 550, 550, 0, 360);
            p = new Pen(Color.Black, 4);
            for (int i = 1; i <= 60; i++)
            {
                double r = Math.PI / 180 * (360- i * 6);
                double x = Math.Sin(r) * 275 + 300;
                double y = Math.Cos(r) * 275 + 300;
                int l = 260;
                if (i % 5 == 0)
                {
                    l = 250;
                    double r2 = Math.PI / 180 * (360 - (i * 6 + 180));
                    string ss = i / 5 + "";
                    Font f = new Font(Font.FontFamily, 20);

                    g.DrawString(ss, f, new SolidBrush(Color.Black), (float)(Math.Sin(r2) * 230 + 285), (float)(Math.Cos(r2) * 230 + 285));

                }
                double x2 = Math.Sin(r) * l + 300;
                double y2 = Math.Cos(r) * l + 300;

                g.DrawLine(p, (float)x, (float)y, (float)x2, (float)y2);
            }
            DateTime n = DateTime.Now;
            float lx = 0;
            float ly = 0;
            int h = n.Hour;
            int m = n.Minute;
            int s = n.Second;

            double hr = Math.PI / 180 * (360 - (h+m/60f+s/3600f) / 12 * 360) + Math.PI;
            lx = (float)(Math.Sin(hr) * 180 + 300);
            ly = (float)(Math.Cos(hr) * 180 + 300);
            g.DrawLine(new Pen(Color.Black,10),300,300,lx,ly);

            double mr = Math.PI / 180 * (360 - ((m+s/60f) / 60 * 360)) + Math.PI;
            lx = (float)(Math.Sin(mr) * 230 + 300);
            ly = (float)(Math.Cos(mr) * 230 + 300);
            g.DrawLine(new Pen(Color.Black, 4), 300, 300, lx, ly);

            double sr = Math.PI / 180 * (360 - (s / 60f * 360)) + Math.PI;
            lx = (float)(Math.Sin(sr) * 240 + 300);
            ly = (float)(Math.Cos(sr) * 240 + 300);
            g.DrawLine(new Pen(Color.Black, 2), 300, 300, lx, ly);

            pictureBox1.Image = img;

        }

    }
}