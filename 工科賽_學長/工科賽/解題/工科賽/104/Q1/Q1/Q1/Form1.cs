using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Q1
{
    public partial class Form1 : Form
    {
        private List<MyTextView> txtList = new List<MyTextView>();
        private Point currentSelect = new Point(0, 0);

        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            txtList.Where(x => x.txt.Text.isEmpty()).ToList().ForEach(txt =>
             {
                 var axis = txtList
                  .Where(x => !x.txt.Text.isEmpty() && (x.point.X % 4 == txt.point.X % 4 || x.point.Y % 4 == txt.point.Y % 4))
                  .Select(x => x.txt.Text)
                  .ToList();

                 var origin = new List<string> { "1", "2", "3", "4" };
                 txt.txt.Text = String.Join(",", origin.Except(axis));
             });
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox && control.Tag != null)
                {

                    var position = control.Tag.ToString().Split(',').Select(x => x.toInt()).ToList();
                    txtList.Add(new MyTextView()
                    {
                        txt = (TextBox)control,
                        point = new Point(position.First(), position.Last())
                    });
                }
            }

            txtList.ForEach(x =>
            {
                x.txt.Click += txtClick;
            });
        }

        private void txtClick(object sender, EventArgs e)
        {
            var position = ((Control)sender).Tag.ToString().Split(',').Select(x => x.toInt()).ToList();
            currentSelect = new Point(position.First(), position.Last());
        }

        #region
        private void btn1_Click(object sender, EventArgs e)
        {
            txtList.FirstOrDefault(x => x.point.X == currentSelect.X && x.point.Y == currentSelect.Y).txt.Text = "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtList.FirstOrDefault(x => x.point.X == currentSelect.X && x.point.Y == currentSelect.Y).txt.Text = "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtList.FirstOrDefault(x => x.point.X == currentSelect.X && x.point.Y == currentSelect.Y).txt.Text = "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtList.FirstOrDefault(x => x.point.X == currentSelect.X && x.point.Y == currentSelect.Y).txt.Text = "4";
        }
        #endregion

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if(txtList.Any(x=>x.txt.Text.isEmpty()) || txtList.Any(x=>x.txt.Text.Length != 1)) {
                lblCorrect.Text = "錯誤";
                return;
            }

            for (int i = 0; i < 4; i++)
            {
                if(txtList.Where(x => x.point.X == i).Sum(x=>x.txt.Text.toInt()) != 10)
                {
                    lblCorrect.Text = "錯誤";
                    return;
                }

                if (txtList.Where(x => x.point.Y == i).Sum(x => x.txt.Text.toInt()) != 10)
                {
                    lblCorrect.Text = "錯誤";
                    return;
                }
            }

            lblCorrect.Text = "正確";
        }
    }

    static class Extensions
    {
        public static int toInt(this object obj)
        {
            return Convert.ToInt32(obj);
        }

        public static bool isEmpty(this string str)
        {
            return String.IsNullOrEmpty(str);
        }
    }

    class MyTextView
    {
        public TextBox txt { get; set; }
        public Point point { get; set; }
    }
}
