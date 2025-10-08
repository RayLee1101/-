using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _109_模擬賽2_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        double r=0, g = 0, b = 0;
        double h = 0, s = 0, l = 0;
        int rgbc = 0;
        int hslc = 0;


        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (textBox3.Text.Length <= 0 || textBox3.Text.Length > 3)
            {
                return;
            }
            if (this.rgbc > 0)
            {
                this.rgbc--;
                return;
            }
            b = Convert.ToDouble(textBox3.Text);
            bgb.BackColor = Color.FromArgb(0, 0, (int)b);
            rgb();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {//h
            if (textBox6.Text.Length <= 0 || textBox6.Text.Length > 3)
            {
                return;
            }
            if (this.hslc > 0)
            {
                this.hslc--;
                return;
            }
            h = Convert.ToDouble(textBox6.Text);
            hsl();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {//s
            if (textBox5.Text.Length <= 0 || textBox5.Text.Length > 3)
            {
                return;
            }
            if (this.hslc > 0)
            {
                this.hslc--;
                return;
            }
            s = Convert.ToDouble(textBox5.Text);
            hsl();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {//l
            if (textBox4.Text.Length <= 0 || textBox4.Text.Length > 3)
            {
                return;
            }
            if (this.hslc > 0)
            {
                this.hslc--;
                return;
            }
            l = Convert.ToDouble(textBox4.Text);
            hsl();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (textBox2.Text.Length <= 0 || textBox2.Text.Length > 3)
            {
                return;
            }
            if (this.rgbc > 0)
            {
                this.rgbc--;
                return;
            }
            g = Convert.ToDouble(textBox2.Text);
            bgg.BackColor = Color.FromArgb(0, (int)g, 0);
            rgb();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length <=0 || textBox1.Text.Length >3)
            {
                return;
            }
            if (this.rgbc > 0)
            {
                this.rgbc--;
                return;
            }
            r = Convert.ToDouble(textBox1.Text);
            bgr.BackColor = Color.FromArgb((int)r,0,0);
            rgb();
        }

        public void rgb()
        {
            bg.BackColor = Color.FromArgb((int)this.r, (int)this.g, (int)this.b);
            double r = this.r/255;
            double g = this.g/255;
            double b = this.b/255;
            double max = Math.Max(r, Math.Max(b, g));
            double min = Math.Min(r, Math.Min(b, g));
            double d = max - min;
            if (d == 0)
            {
                this.h = 0;
            }else if(d == r)
            {
                this.h = 60 * (((g-b)/d) % 6);
            }else if(d == g)
            {
                this.h = 60 * (((b - r) / d) +2);
            }else if(d == b)
            {
                this.h = 60 * (((r - g) / d) + 4);
            }
            if (this.h < 0)
            {
                this.h = 360 + this.h;
            }
            this.l = (max + min) / 2;
            if(d == 0)
            {
                this.s = 0;
            }
            else
            {
                this.s = d / (1 - Math.Abs(2*this.l-1))*100;
            }
            this.l *= 100;
            this.hslc = 3;
            textBox6.Text = this.h + "";
            textBox5.Text = this.s + "";
            textBox4.Text = this.l + "";
        }

        public void hsl()
        {
            
            if (this.s == 0)
            {
                this.r = this.l / 100 * 255;
                this.g = this.l / 100 * 255;
                this.b = this.l / 100 * 255;
            }
            else
            {
                this.l /= 100;
                this.s /= 100;
                double c = (1 - Math.Abs(2*this.l -1))*this.s;
                double x = c * (1 - Math.Abs(this.h / 60 % 2 - 1));
                double m = this.l - c / 2;
                double r = 0, g = 0, b = 0;
                if (this.h < 60)
                {
                    r = c;
                    g = x;
                    b = 0;
                }else if(this.h < 120)
                {
                    r = x;
                    g = c;
                    b = 0;
                }else if(this.h < 180)
                {
                    r = 0;
                    g = c;
                    b = x;
                }else if(this.h < 240)
                {
                    r = 0;
                    g = x;
                    b = c;
                }else if(this.h < 300)
                {
                    r = x;
                    g = 0;
                    b = c;
                }else if(this.h < 360)
                {
                    r = c;
                    g = 0;
                    b = x;
                }
                this.r = (r + m) * 255;
                this.g = (g + m) * 255;
                this.b = (b + m) * 255;
                this.rgbc = 3;
                this.s *= 100;
                this.l *= 100;
            }
            textBox1.Text = this.r + "";
            textBox2.Text = this.g + "";
            textBox3.Text = this.b + "";
            bgr.BackColor = Color.FromArgb((int)r, 0, 0);
            bgg.BackColor = Color.FromArgb(0, (int)g, 0);
            bgb.BackColor = Color.FromArgb(0, 0, (int)b);

            bg.BackColor = Color.FromArgb((int)this.r, (int)this.g, (int)this.b);

        }


    }
}
