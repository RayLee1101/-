using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Main
{
    public partial class Form1 : Form
    {
        Board board = new Board();
        public Form1()
        {
            InitializeComponent();
        }
        int num = 0;
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            
            if(e.X >=50 && e.Y >= 50 && e.X <= 700 && e.Y <= 700)
            {
                bool state = board.FindPoint(e.X, e.Y);
                if(state) 
                {
                    Point point = board.Find(e.X, e.Y);
                    if (++num % 2 == 1)
                    {
                        this.Controls.Add(new BlackPiece(point.X, point.Y));
                        board.strings[point.Y / 75 - 1, point.X / 75 - 1] = "Black";
                    }
                    else
                    {
                        this.Controls.Add(new WhitePiece(point.X, point.Y));
                        board.strings[point.Y / 75 - 1, point.X / 75 - 1] = "White";
                    }
                }
                bool result = board.Result();
                if(result)
                {
                    this.Close();
                }
            }
        }
    }
}
