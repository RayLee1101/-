using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 俄羅斯方塊
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            form = this;
            time = timer;
            this.KeyPreview = true;
        }
        public static Form form;
        public static Timer time;
        class Game
        {
            public int score = 0;
            public int[][] cubes = new int[][]
            {
                new int[] { 0,0,1,0,2,0,3,0 },
                new int[] { 0,0,1,0,2,0,2,1 },
                new int[] { 0,0,1,0,2,0,0,1 },
                new int[] { 0,0,1,0,0,1,1,1 },
                new int[] { 0,1,1,0,1,1,2,0 },
                new int[] { 0,0,1,0,2,0,1,1 },
                new int[] { 0,0,1,0,1,1,2,1 },
            };
            public List<Tetris> tetris_list = new List<Tetris>();
            public int[][] map = new int[][]
            {
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
                new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0 },
            };
            public int[] nextobj = new int[8];

            public Tetris tetris = new Tetris();

            public void Start()
            {
                RandomColor();
                CreateObj();
                TimeStart();
            }

            void TimeStart()
            {
                time.Start();
            }
            void Show()
            {
                Graphics g = form.Controls["pbArea"].CreateGraphics();
                g.Clear(Color.Black);
                for (int i = 0; i < 4; i++)
                {
                    g.FillRectangle(tetris.brush, (tetris.shape[i * 2] + tetris.x) * 30, (tetris.shape[i * 2 + 1] + tetris.y) * 30, 30, 30);
                    g.DrawRectangle(Pens.Black, (tetris.shape[i * 2] + tetris.x) * 30, (tetris.shape[i * 2 + 1] + tetris.y) * 30, 30, 30);
                }
                tetris_list.ForEach(x =>
                {
                    for (int i = 0; i < 4; i++)
                    {
                        g.FillRectangle(x.brush, (x.shape[i * 2] + x.x) * 30, (x.shape[i * 2 + 1] + x.y) * 30, 30, 30);
                        g.DrawRectangle(Pens.Black, (x.shape[i * 2] + x.x) * 30, (x.shape[i * 2 + 1] + x.y) * 30, 30, 30);
                    }
                });
                
            }
            void CreateObj()
            {
                tetris = new Tetris();
                tetris.shape = nextobj;
                RandomColor();
                Graphics g1 = form.Controls["pbNext"].CreateGraphics();
                g1.Clear(form.Controls["pbNext"].BackColor);
                Graphics g2 = form.Controls["pbNow"].CreateGraphics();
                g2.Clear(form.Controls["pbNow"].BackColor);
                Brush brush = (new Brush[] { Brushes.Aqua, Brushes.Blue, Brushes.Orange, Brushes.Yellow, Brushes.Lime, Brushes.Purple, Brushes.Red }[Array.IndexOf(cubes, nextobj)]);
                tetris.brush = (new Brush[] { Brushes.Aqua, Brushes.Blue, Brushes.Orange, Brushes.Yellow, Brushes.Lime, Brushes.Purple, Brushes.Red }[Array.IndexOf(cubes, tetris.shape)]);
                for (int i = 0; i < 4; i++)
                {
                    g1.FillRectangle(brush, nextobj[i * 2] * 30, nextobj[i * 2 + 1] * 30, 30, 30);
                    g1.DrawRectangle(Pens.Black, nextobj[i * 2] * 30, nextobj[i * 2 + 1] * 30, 30, 30);
                }
               
                for (int i = 0; i < 4; i++)
                {
                    g2.FillRectangle(tetris.brush, tetris.shape[i * 2] * 30, tetris.shape[i * 2 + 1] * 30, 30, 30);
                    g2.DrawRectangle(Pens.Black, tetris.shape[i * 2] * 30, tetris.shape[i * 2 + 1] * 30, 30, 30);
                }
            }
            void RefreshMap()
            {
                for (int i = 0; i < map.Length; i++)
                {
                    for (int j = 0; j < map[i].Length; j++)
                    {
                        map[i][j] = 0;
                    }
                }
                tetris_list.ForEach(x =>
                {
                    for (int i = 0; i < 4; i++)
                    {
                        map[x.shape[i * 2 + 1] + x.y][x.shape[i * 2] + x.x] = 1;
                    }
                });
            }
            bool CheckHit(int[] shape, int x, int y)
            {
                RefreshMap();
                bool overflow = false;
                int[] most = new int[] { 0, 20, 0, 10 };
                for (int i = 0; i < 4; i++)
                {
                    most[0] = Math.Max(most[0], shape[i * 2 + 1]);
                    most[1] = Math.Min(most[1], shape[i * 2 + 1]);
                    most[2] = Math.Max(most[2], shape[i * 2]);
                    most[3] = Math.Min(most[3], shape[i * 2]);
                    int px = shape[i * 2] + x;
                    int py = shape[i * 2 + 1] + y;
                    if (py > 0 && px > 0 && px < 10 && py < 20 && map[py][px] == 1) overflow = true;
                }
                if (most[0] + y > 19 || most[1] + y < 0 || most[2] + x > 9 || most[3] + x < 0 || overflow) return false;
                return true;
            }
            void RandomColor()
            {
                Random ra = new Random(Guid.NewGuid().GetHashCode());
                nextobj = cubes[ra.Next(0, 7)];
            }
            public void Up()
            {
                if(this.tetris.brush != Brushes.Yellow)
                {
                    int[] shape = this.tetris.shape;
                    int[] new_shape = new int[8];
                    for (int i = 0; i < 4; i++)
                    {
                        new_shape[i * 2] = 1 - shape[i * 2 + 1];
                        new_shape[i * 2 + 1] = shape[i * 2] - 1;
                    }
                    if (!this.CheckHit(new_shape, this.tetris.x, this.tetris.y)) return;
                    this.tetris.shape = new_shape;
                    this.Show();
                }
            }
            public void Move(int x, int y)
            {
                if(this.tetris != null && this.CheckHit(this.tetris.shape, this.tetris.x + x, this.tetris.y + y))
                {
                    this.tetris.x += x;
                    this.tetris.y += y;
                    this.Show();
                }
                else
                {
                    if (y == 0) return;
                    if (this.tetris != null)
                        tetris_list.Add(tetris);
                    if (y == 0) return;
                    this.CreateObj();
                    this.Show();
                }
            }
        }
        class Tetris
        {
            public int x = 4;
            public int y = 0;
            public Brush brush = Brushes.Black;
            public int[] shape = new int[8];
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
        Game game = new Game();
        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = pbGround.CreateGraphics();
            for (int i = 0; i < 21; i++)
            {
                g.FillRectangle(Brushes.Gray, 0, i * 30, 30, 30);
                g.DrawRectangle(Pens.Black, 0, i * 30, 30, 30);
            }
            for (int i = 0; i < 21; i++)
            {
                g.FillRectangle(Brushes.Gray, 330, i * 30, 30, 30);
                g.DrawRectangle(Pens.Black, 330, i * 30, 30, 30);
            }
            for (int i = 0; i < 11; i++)
            {
                g.FillRectangle(Brushes.Gray, i * 30, 600, 30, 30);
                g.DrawRectangle(Pens.Black, i * 30, 600, 30, 30);
            }
            game.Start();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            game.Move(0, 1);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Left:
                    game.Move(-1, 0);
                    break;
                case Keys.Up:
                    game.Up();
                    break;
                case Keys.Right:
                    game.Move(1, 0);
                    break;
                case Keys.Down:
                    game.Move(0, 1);
                    break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
