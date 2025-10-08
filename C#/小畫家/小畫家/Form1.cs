using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 小畫家
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            initialzeGraphics();
        }
        enum PaintMode
        {
            NONE,
            SELECT,
            PEN
        }
        Point lastPoint;
        Pen pen;
        PaintMode paintMode;
        Graphics graphics;
        int[] selectBox = new int[4];
        bool isDrawing;
        private void initialzeGraphics()
        {
            this.isDrawing = false;
            this.graphics = pictureBox1.CreateGraphics();
            this.isDrawing = false;
            this.pen = new Pen(Color.Orange, 3);
            this.pen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
            this.pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            this.pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            this.paintMode = PaintMode.NONE;
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            this.isDrawing = true;
            this.lastPoint = new Point(e.X, e.Y);
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (this.isDrawing)
            {
                if(this.paintMode == PaintMode.PEN)
                {
                    graphics.DrawLine(this.pen, this.lastPoint.X, this.lastPoint.Y, e.X, e.Y);
                    this.lastPoint = new Point(e.X, e.Y);
                }
            }
        }
        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (this.isDrawing)
            {
                if (this.paintMode == PaintMode.PEN)
                {
                    this.isDrawing = false;
                }
                else
                {
                    selectBox[0] = lastPoint.X;
                    selectBox[1] = lastPoint.Y;
                    selectBox[2] = e.X;
                    selectBox[3] = e.Y;
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
           if (e.KeyCode == Keys.Delete){
                SolidBrush brush = new SolidBrush(Color.White);
                graphics.FillRectangle(brush, selectBox[0], selectBox[1], selectBox[2] - selectBox[0], selectBox[3] - selectBox[1]);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.paintMode = PaintMode.SELECT;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.paintMode = PaintMode.PEN;
        }
    }
}
