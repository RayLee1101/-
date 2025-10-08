using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q2
{
    public partial class Form1 : Form
    {
        TextBox[] textBoxes;
        int startIndex = 0, endIndex = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBoxes = new TextBox[6];
            for (int i = 0; i < textBoxes.Length; i++)
            {
                TextBox textBox = new TextBox()
                {
                    Multiline = true,
                    Height = 30,
                    Width = 30,
                    Margin = new Padding(0),
                    TextAlign = HorizontalAlignment.Center
                };
                flowLayoutPanel1.Controls.Add(textBox);
                textBoxes[i] = textBox;
            }

            Random random = new Random(Guid.NewGuid().GetHashCode());
            startIndex = random.Next(0, textBoxes.Length);
            endIndex = (startIndex + 1) % textBoxes.Length;
            textBoxes[startIndex].Text = random.Next(1, 1000).ToString();
            textBoxes[endIndex].Text = random.Next(1, 1000).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBoxes.All(x => x.Text != ""))
            {
                Bigger();
            }
            int add = new Random(Guid.NewGuid().GetHashCode()).Next(1, 1000);
            endIndex = (endIndex + 1) % textBoxes.Length;
            textBoxes[endIndex].Text = add.ToString();
            textBox1.Text = $"Added {add}";
        }

        private void Bigger()
        {
            var copyTextboxes = textBoxes.ToArray();
            textBoxes = new TextBox[textBoxes.Length * 2];
            int newStartIndex = startIndex;
            int newEndIndex = endIndex;
            if (startIndex > endIndex)
            {
                newEndIndex += copyTextboxes.Length;
            }
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Size = new Size(flowLayoutPanel1.Size.Width * 2, flowLayoutPanel1.Size.Height);
            for (int i = 0; i < textBoxes.Length; i++)
            {
                TextBox textBox;
                if (i >= newStartIndex && i <= newEndIndex)
                {
                    textBox = copyTextboxes[i % copyTextboxes.Length];
                } else
                {
                    textBox = new TextBox()
                    {
                        Multiline = true,
                        Height = 30,
                        Width = 30,
                        Margin = new Padding(0),
                        TextAlign = HorizontalAlignment.Center
                    };
                }
                textBoxes[i] = textBox;
                flowLayoutPanel1.Controls.Add(textBox);
            }
            startIndex = newStartIndex;
            endIndex = newEndIndex;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBoxes.All(x => x.Text == ""))
            {
                textBox1.Text = "Queue is empty";
                return;
            }

            string remove = textBoxes[startIndex].Text;
            textBoxes[startIndex].Text = "";
            textBox1.Text = $"Removed {remove}";
            startIndex = (startIndex + textBoxes.Length + 1) % textBoxes.Length;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
