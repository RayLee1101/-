using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace _94_3
{
    class Point
    {
        public int x { get; set; }
        public int y { get; set; }
        public Point(int x, int y) 
        {
            this.x = x;
            this.y = y;
        }
        public void SetPoint(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }
    class Program
    {
        static Point horse;
        static List<Point> obj = new List<Point>();
        static void Main(string[] args)
        {
            Console.Write("馬目前位置與一些障礙物：");
            string[] site = Regex.Replace(Console.ReadLine(),"\\s+"," ").Split(' ').ToArray();
            for (int i = 0; i < site.Length / 2; i++)
            {
                if (i == 0)
                {
                    horse = new Point(Convert.ToInt32(site[i * 2]), Convert.ToInt32(site[i * 2 + 1]));
                }
                else
                {
                    obj.Add(new Point(Convert.ToInt32(site[i * 2]), Convert.ToInt32(site[i * 2 + 1])));
                }
            }
            do
            {
                Console.Write("輸入移動數字鍵：");
                int action = Convert.ToInt32(Console.ReadLine());
                if (action > 7)
                {
                    break;
                }
                DoAction(action);
                ViewMap();
            } while (true);
        }
        static void ViewMap()
        {
            for (int i = 1; i <= 8; i++)
            {
                for (int j = 1; j <= 8; j++)
                {
                    if (i == horse.x && j == horse.y)
                    {
                        Console.Write("H");
                    }
                    else if (obj.Where(x => x.x == i && x.y == j).Count() != 0)
                    {
                        Console.Write("*");
                    }
                    else
                    {
                        Console.Write("-");
                    }
                }
                Console.WriteLine();
            }
        }
        static bool Check(Point newhorse)
        {
            if (newhorse.x < 1 || newhorse.x > 8 || newhorse.y < 1 || newhorse.y > 8)
            {
                Console.WriteLine(horse.x.ToString() + " " + horse.y.ToString() + "(因超出棋盤外而保持原座標)");
                return true;
            }
            return false;
        }
        static bool CheckI(Point newhorse)
        {
            bool a = false;
            obj.ForEach(x =>
            {
                if (x.x == newhorse.x && x.y == newhorse.y)
                {
                    a = true;
                    
                }
            });
            if (a)
            {
                Console.WriteLine(horse.x.ToString() + " " + horse.y.ToString() + "(因馬腳捆住而保持原座標)");
            }
            return a;
        }
        static void DoAction(int action)
        {
            Point newhorse = new Point(horse.x,horse.y);
            Console.Write("馬移動到新位置：");
            // First Move
            if (action == 0 || action == 1)
            {
                newhorse.y += 1;
            }
            else if (action == 2 || action == 3)
            {
                newhorse.x -= 1;
            }
            else if (action == 4 || action == 5)
            {
                newhorse.y -= 1;
            }
            else if (action == 6 || action == 7)
            {
                newhorse.x += 1;
            }
            if (Check(newhorse) || CheckI(newhorse))
            {
                return;
            }
            // Second Move
            if (action == 0 || action == 1)
            {
                newhorse.y += 1;
            }
            else if (action == 2 || action == 3)
            {
                newhorse.x -= 1;
            }
            else if (action == 4 || action == 5)
            {
                newhorse.y -= 1;
            }
            else if (action == 6 || action == 7)
            {
                newhorse.x += 1;
            }
            if (Check(newhorse) || CheckI(newhorse))
            {
                return;
            }
            // Third Move
            if (action == 2 || action == 7)
            {
                newhorse.y += 1;
            }
            else if (action == 1 || action == 4)
            {
                newhorse.x -= 1;
            }
            else if (action == 3 || action == 6)
            {
                newhorse.y -= 1;
            }
            else if (action == 0 || action == 5)
            {
                newhorse.x += 1;
            }
            if (Check(newhorse))
            {
                return;
            }
            horse = newhorse;
            obj.Remove(new Point(horse.x, horse.y));
            Console.WriteLine(horse.x.ToString() + " " + horse.y.ToString());
        }
    }
}
