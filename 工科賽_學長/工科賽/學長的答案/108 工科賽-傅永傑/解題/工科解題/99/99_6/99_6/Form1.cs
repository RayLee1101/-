using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _99_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<string> main = new List<string>();
        List<string> salad = new List<string>();
        List<string> soup = new List<string>();
        List<string> dessert = new List<string>();
        Dictionary<string, int> menu = new Dictionary<string, int>()
        {
            { "番茄雞肉義大利麵", 75 },
            { "羅勒海鮮義大利麵", 70 },
            { "奶油燻雞義大利麵", 65 },
            { "白酒蛤蠣義大利麵", 80 },
            { "水果優格沙拉", 45 },
            { "生春捲沙拉", 40 },
            { "筊白筍青蔬沙拉", 50 },
            { "牛番茄沙拉", 40 },
            { "大蒜蛤蜊湯", 45 },
            { "番茄海鮮湯", 40 },
            { "吟釀味噌湯", 40 },
            { "元氣牛肉湯", 50 },
            { "原燒冰淇淋", 40 },
            { "桂花紅豆湯", 45 },
            { "白玉紫米", 40 },
            { "黑糖奶酪", 35 }
        };
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        void UpdateScreen()
        {
            if (main.Count < 2 && salad.Count < 2 && soup.Count < 2 && dessert.Count < 2)
                groupBox2.Visible = false;
            else
                groupBox2.Visible = true;
            for (int i = 0; i < main.Count; i++)
            {
                Controls["groupBox" + (i + 1).ToString()].Controls["lblmain" + (i + 1).ToString()].Text = main[i] + $"({menu[main[i]]})";
                ((PictureBox)(Controls["groupBox" + (i + 1).ToString()].Controls["pbmain" + (i + 1).ToString()])).Image = new Bitmap("food/" + main[i] + ".jpg");
            }
            for (int i = 0; i < salad.Count; i++)
            {
                Controls["groupBox" + (i + 1).ToString()].Controls["lblsalad" + (i + 1).ToString()].Text = salad[i] + $"({menu[salad[i]]})";
                ((PictureBox)(Controls["groupBox" + (i + 1).ToString()].Controls["pbsalad" + (i + 1).ToString()])).Image = new Bitmap("food/" + salad[i] + ".jpg");
            }
            for (int i = 0; i < soup.Count; i++)
            {
                Controls["groupBox" + (i + 1).ToString()].Controls["lblsoup" + (i + 1).ToString()].Text = soup[i] + $"({menu[soup[i]]})";
                ((PictureBox)(Controls["groupBox" + (i + 1).ToString()].Controls["pbsoup" + (i + 1).ToString()])).Image = new Bitmap("food/" + soup[i] + ".jpg");
            }
            for (int i = 0; i < dessert.Count; i++)
            {
                Controls["groupBox" + (i + 1).ToString()].Controls["lbldessert" + (i + 1).ToString()].Text = dessert[i] + $"({menu[dessert[i]]})";
                ((PictureBox)(Controls["groupBox" + (i + 1).ToString()].Controls["pbdessert" + (i + 1).ToString()])).Image = new Bitmap("food/" + dessert[i] + ".jpg");
            }
        }

        private void 主餐ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (main.Count != 2)
                main.Add(((ToolStripItem)sender).Text);
            UpdateScreen();
        }

        private void 水果優格沙拉ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (salad.Count != 2)
                salad.Add(((ToolStripItem)sender).Text);
            UpdateScreen();
        }

        private void 濃湯ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (soup.Count != 2)
                soup.Add(((ToolStripItem)sender).Text);
            UpdateScreen();
        }

        private void 原燒冰淇淋ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dessert.Count != 2)
                dessert.Add(((ToolStripItem)sender).Text);
            UpdateScreen();
        }
    }
}
