using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 矩形重叠偵測
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private List<Block> blockList = new List<Block>();

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var random = new Random(Guid.NewGuid().GetHashCode());
            var count = random.Next(5, 16);
            
            var graphics = picBox.CreateGraphics();
            var pen = new Pen(Color.Black, 1);
            graphics.Clear(Color.White);
            for (int i = 0; i < count; i++)
            {
                var point = new Point(random.Next(0, picBox.Width - 200), random.Next(0, picBox.Height - 200));
                var width = random.Next(40,200);
                var height = random.Next(40, 200);
                blockList.Add(new Block
                {
                    point = point,
                    width = width,
                    height = height
                });

                graphics.DrawRectangle(pen, Rectangle.FromLTRB(point.X, point.Y, point.X + width, point.Y + height));
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var rectangleList = blockList.Select(x => Rectangle.FromLTRB(x.point.X, x.point.Y, x.point.X + x.width, x.point.Y + x.height)).ToList();
            var graphics = picBox.CreateGraphics();
            for (int i = 0; i < rectangleList.Count; i++)
            {
                var current = rectangleList[i];
                foreach(var another in rectangleList)
                {
                    if(current.IntersectsWith(another) && current != another)
                    {
                        var left = current.Left < another.Left ? another.Left : current.Left;
                        var right = current.Right < another.Right ? current.Right : another.Right;
                        var top = current.Height < another.Top ? another.Top : current.Top;
                        var bottom = current.Bottom < another.Bottom ? current.Bottom : another.Bottom;
                        graphics.FillRectangle(Brushes.DarkBlue, Rectangle.FromLTRB(left, top, right,bottom));
                    }
                }
            }
        }
    }

    class Block
    {
        public Point point;
        public int width;
        public int height;
    }
}
