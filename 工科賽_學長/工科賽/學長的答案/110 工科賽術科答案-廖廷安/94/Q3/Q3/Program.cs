using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Q3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("馬目前位置與一些障礙物：");
            string input = Console.ReadLine();
            var split = input.Split(' ').Select(x => Convert.ToInt32(x)).ToList();
            Point curr = new Point();
            List<Point> canot = new List<Point>();
            for (int i = 0; i < split.Count; i += 2)
            {
                if (i == 0)
                {
                    curr = new Point(split[i + 1], split[i]);
                    continue;
                }
                canot.Add(new Point(split[i + 1], split[i]));
            }
            string next = "";
            Console.Write("輸入移動數字鍵：");
            next = Console.ReadLine();
            while (next != "9")
            {
                (int x, int y) = GetXY(next);
                if (OverFlow(curr, x, y))
                {
                    Console.WriteLine($"馬移動新位置：{curr.Y} {curr.X} (因超出棋盤而保持原座標)"); 
                    Console.Write("輸入移動數字鍵：");
                    next = Console.ReadLine();
                    continue;
                }
                
                if (AAA(curr, new Point(curr.X + x, curr.Y + y), canot))
                {
                    Console.WriteLine($"馬移動新位置：{curr.Y} {curr.X} (因馬腳困住而保持原座標)");
                    Console.Write("輸入移動數字鍵：");
                    next = Console.ReadLine();
                    continue;
                }
                curr = new Point(curr.X + x, curr.Y + y);
                Console.WriteLine($"馬移動新位置：{curr.Y} {curr.X}");

                Console.Write("輸入移動數字鍵：");
                next = Console.ReadLine();
            }
        }

        static (int, int) GetXY(string input)
        {
            int x = 0, y = 0;
            switch(input)
            {
                case "0":
                    x = 2;
                    y = 1;
                    break;
                case "1":
                    x = 2;
                    y = -1;
                    break;
                case "2":
                    x = 1;
                    y = -2;
                    break;
                case "3":
                    x = -1;
                    y = -2;
                    break;
                case "4":
                    x = -2;
                    y = -1;
                    break;
                case "5":
                    x = -2;
                    y = 1;
                    break;
                case "6":
                    x = -1;
                    y = 2;
                    break;
                case "7":
                    x = 1;
                    y = 2;
                    break;
            }
            return (x, y);
        }

        static bool OverFlow(Point curr, int dx, int dy)
        {
            int x = curr.X + dx;
            int y = curr.Y + dy;
            return x < 1 || x > 8 || y < 1 || y > 8;
        }

        static bool AAA(Point curr, Point next, List<Point> canot)
        {
            int x = Convert.ToInt32(Math.Min(curr.X, next.Y));
            int y = Convert.ToInt32(Math.Min(curr.Y, next.Y));
            int width = Convert.ToInt32(Math.Abs(curr.X - next.X));
            int height = Convert.ToInt32(Math.Abs(curr.Y - next.Y));
            Rectangle rectangle = new Rectangle(x, y, width, height);
            return canot.Any(c =>
            {
                Rectangle rectangle1 = new Rectangle(c.X, c.Y, 1, 1);
                return rectangle.IntersectsWith(rectangle1);
            });
        }
    }
}
