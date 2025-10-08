using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q1
{
    public partial class Form1 : Form
    {
        List<MyLabel> myLabels;
        string currTag;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            myLabels = new List<MyLabel>();
            foreach (Control control in this.Controls)
            {
                if (control is Label && control.Tag != null)
                {
                    string tag = control.Tag.ToString();
                    var split = tag.Split(',').Select(x => Convert.ToInt32(x)).ToList();
                    myLabels.Add(new MyLabel()
                    {
                        Label = ((Label)control),
                        Position = new Point(split[0], split[1])
                    });
                }
            }

            myLabels.ForEach(x =>
            {
                x.Label.Click += Label_Click;
            });
        }

        private void Label_Click(object sender, EventArgs e)
        {
            currTag = ((Control)sender).Tag.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var split = currTag.Split(',').Select(x => Convert.ToInt32(x)).ToList();
            myLabels.Single(x => x.Position.X == split[0] && x.Position.Y == split[1]).Label.Text = "1";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var split = currTag.Split(',').Select(x => Convert.ToInt32(x)).ToList();
            myLabels.Single(x => x.Position.X == split[0] && x.Position.Y == split[1]).Label.Text = "2";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var split = currTag.Split(',').Select(x => Convert.ToInt32(x)).ToList();
            myLabels.Single(x => x.Position.X == split[0] && x.Position.Y == split[1]).Label.Text = "3";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var split = currTag.Split(',').Select(x => Convert.ToInt32(x)).ToList();
            myLabels.Single(x => x.Position.X == split[0] && x.Position.Y == split[1]).Label.Text = "4";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            myLabels.Where(x => x.Label.Text == "").ToList().ForEach(x =>
            {
                var asix = myLabels
                .Where(y => y.Label.Text != "" && (y.Position.X % 4 == x.Position.X % 4 || y.Position.Y % 4 == x.Position.Y % 4))
                .Select(y => y.Label.Text)
                .ToList();

                List<string> origin = new List<string>() { "1", "2", "3", "4" };
                x.Label.Text = string.Join(",", origin.Except(asix));
            });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (myLabels.Any(x => x.Label.Text == ""))
            {
                label17.Text = "錯誤";
                return;
            }
            for (int i = 1; i <= 4; i++)
            {
                if (myLabels.Where(x => x.Position.X == i).Sum(x => Convert.ToInt32(x.Label.Text)) != 10)
                {
                    label17.Text = "錯誤";
                    return;
                }
                if (myLabels.Where(x => x.Position.Y == i).Sum(x => Convert.ToInt32(x.Label.Text)) != 10)
                {
                    label17.Text = "錯誤";
                    return;
                }
            }
            label17.Text = "正確";
        }
    }

    class MyLabel
    {
        public Label Label { get; set; }
        public Point Position { get; set; }
    }
}
