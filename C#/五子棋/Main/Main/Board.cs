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
        bool result = false;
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
        public bool Result()
        {
            for(int i = 0; i <= 8; i++)
            {
                for(int j = 0 ; j <= 8; j++)
                {
                    if(strings[i, j] != null)
                    {
                        string win = strings[i, j];
                        //橫向掃描
                        if(j <= 4)
                        {
                            for(int k = 0; k <= 4; k++)
                            {
                                if (strings[i,j+k] != win)
                                {
                                    win = null;
                                }
                            }
                        }
                        else
                        {
                            win = null;
                        }
                        //直像掃描
                        if (win == null)
                        {
                            win = strings[i, j];
                            if (i <= 4)
                            {
                                for (int k = 0; k <= 4; k++)
                                {
                                    if (strings[i + k, j] != win)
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
                        //右斜線判斷
                        if (win == null)
                        {
                            win = strings[i, j];
                            if (i <= 4 && j <= 4)
                            {
                                for (int k = 0; k <= 4; k++)
                                {
                                    if (strings[i + k, j + k] != win)
                                    {
                                        win = null;
                                    }
                                }
                            }
                        } 
                        else
                        {
                            win = null;
                        }
                    //左斜線判斷
                        if (win == null)
                        {
                            win = strings[i, j];
                            if (i <= 4 && j >= 4)
                            {
                                for (int k = 0; k <= 4; k++)
                                {
                                    if (strings[i + k, j - k] != win)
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
                        if (win != null)
                        {
                            MessageBox.Show(win + " Win!");
                            result = true;
                        }
                    }
                }
            }
            if (result)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
