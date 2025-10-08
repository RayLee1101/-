using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Main
{
    class Board
    {
        public String[,] strings = new String[9,9];
        public bool FindPoint(int x, int y)
        {
            int _x = (x - 25) / 75;
            int _y = (y - 25) / 75;

            if (strings[_y,_x] == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public Point Find(int x,int y)
        {
            int _x = (x - 25) / 75;
            int _y = (y - 25) / 75;
            return new Point((_x + 1) * 75, (_y + 1) * 75);
        }
        public void Result()
        {
            for (int i = 0; i < 9; i++)
            {
                for(int j = 0; j < 9; j++)
                {
                    string win = strings[i,j];
                    if(win != null)
                    {
                        if(i < 5)
                        {
                            for(int k = 0; k < 5; k++)
                            {
                                string str = strings[i + k, j];
                                if (str != win)
                                {
                                 
                                    win = null;
                                }
                            }
                           
                        }
                        else
                        {
                            win = null;
                        }

                        if (win == null)
                        {
                            if (j < 5)
                            {
                                for (int k = 0; k < 5; k++)
                                {
                                    if (strings[i, j + k] != win)
                                    {
                                        win = null;
                                    }
                                }
                            }
                            else
                            {
                                win = null;
                            }
                        }
                       

                        if (win == null)
                        {
                            if(j < 5&& i < 5)
                            {
                                for (int k = 0; k < 5; k++)
                                {
                                    if (strings[i + k, j + k] != win)
                                    {
                                        win = null;
                                    }
                                }
                            }
                            else
                            {
                                win = null;
                            }
                            
                        }
                        if (win == null && j < 5 && i > 3)
                        {
                            if(j < 5 && i > 3)
                            {
                                for (int k = 0; k < 5; k++)
                                {
                                    if (strings[i - k, j + k] != win)
                                    {
                                        win = null;
                                    }
                                }
                            }
                            else
                            {
                                win = null;
                            }
                        }
                    }
                }
            }
        }
    }
}
