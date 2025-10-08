using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 生命遊戲
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int[][] data = new int[][]
        {
            new int[] { 0 }
        };
        private void button1_Click(object sender, EventArgs e)
        {
            
        }
        Point[] move = new Point[]
        {
            new Point(1, 0),
            new Point(-1, 0),
            new Point(0, -1),
            new Point(0, 1),
            new Point(1, 1),
            new Point(-1, 1),
            new Point(-1, -1),
            new Point(1, -1),
        };
        private int[][] GameOfLife(int[][] grid)
        {
            int[][] new_grid = new int[grid.Length][];
            for (int i = 0; i < grid.Length; i++)
            {
                new_grid[i] = new int[grid[i].Length];
                for (int j = 0; j < grid[i].Length; j++)
                {
                    new_grid[i][j] = grid[i][j];
                }
            }
            for (int i = 0; i < grid.Length; i++)
            {
                for (int j = 0; j < grid[i].Length; j++)
                {
                    int n = GetNeighbors(new_grid, i, j);
                    if (new_grid[i][j] == 1 && (n < 2 || n > 3))
                        grid[i][j] = 0;
                    if (new_grid[i][j] == 0 && n == 3)
                        grid[i][j] = 1;
                }
            }
            return grid;
        }
        private int GetNeighbors(int[][] grid, int y, int x)
        {
            int count = 0;
            foreach (var item in move)
            {
                int new_x = item.X + x;
                int new_y = item.Y + y;
                if (new_x >= 0 && new_x <= grid[0].Length - 1 && new_y >= 0 && new_y <= grid.Length - 1)
                    if (grid[new_y][new_x] == 1)
                        count++;
            }
            return count;
        }
    }
}
