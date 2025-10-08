using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Drawing;

namespace Q3
{
    class Program
    {
        static Point[] points;
        static string[,] map;
        
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("請選擇操作項目：");
                Console.WriteLine("    <1>輸入二點座標<x1,y1>, <x2, y2>繪一線");
                Console.WriteLine("    <2>輸入三個頂點座標<x1,y1>, <x2,y2>, <x3, y3>繪三角形");
                Console.WriteLine("    <3>上題三角形水平翻轉：");
                Console.Write("請選擇：");
                int type = Convert.ToInt32(Console.ReadLine());
                switch (type)
                {
                    case 1:
                        Console.Write("x1,y1, x2,y2:");
                        string input = Console.ReadLine();
                        var data = Regex.Replace(input, "[\\s]+", " ").Split(' ').Select(x => Convert.ToInt32(x)).ToList();
                        points = new Point[data.Count / 2];
                        for (int i = 0; i < data.Count; i += 2)
                        {
                            points[i / 2] = new Point(data[i], data[i + 1]);
                        }
                        map = new string[points.Max(x => Math.Max(x.Y, x.X)) + 1, points.Max(x => Math.Max(x.Y, x.X)) + 1];
                        DrawLine(points[0], points[1]);
                        break;
                    case 2:
                        Console.Write("x1,y1, x2,y2, x3, y3:");
                        input = Console.ReadLine();
                        data = Regex.Replace(input, "[\\s]+", " ").Split(' ').Select(x => Convert.ToInt32(x)).ToList();
                        points = new Point[data.Count / 2];
                        for (int i = 0; i < data.Count; i += 2)
                        {
                            points[i / 2] = new Point(data[i], data[i + 1]);
                        }
                        map = new string[points.Max(x => Math.Max(x.Y, x.X)) + 1, points.Max(x => Math.Max(x.Y, x.X)) + 1];
                        DrawLine(points[0], points[1]);
                        DrawLine(points[0], points[2]);
                        DrawLine(points[1], points[2]);
                        break;
                    case 3:
                        Reverse();
                        break;
                }
                Show();
            }
        }

        static void DrawLine(Point p1, Point p2)
        {
            double dx = p2.X - p1.X;
            double dy = p2.Y - p1.Y;
            double max = Math.Max(Math.Abs(dx), Math.Abs(dy));
            for (int i = 0; i <= max; i++)
            {
                int x = p1.X + (int)(Math.Ceiling((double)dx / max * i));
                int y = p1.Y + (int)(Math.Floor((double)dy / max * i));
                map[x, y] = "*";
            }
        }

        static void Show()
        {
            int len = Convert.ToInt32(Math.Sqrt(map.Length));
            for (int i = len - 1; i >= 0; i--)
            {
                for (int j = 0; j < len; j++)
                {
                    Console.Write((map[j, i] == "*" ? "*" : " ") + " ");
                }
                Console.WriteLine("|");
            }
        }

        static void Reverse()
        {
            int len = (int)Math.Sqrt(map.Length);
            int min = map.Length;
            for (int i = len - 1; i >= 0; i--)
            {
                for (int j = 0; j < len; j++)
                {
                    if (map[i, j] == "*")
                    {
                        min = Math.Min(min, i);
                    }
                }
            }
            for (int i = 0; i < len; i++)
            {
                string[] c = new string[(int)Math.Sqrt(map.Length)];
                for (int j = len - 1; j >= min; j--)
                {
                    c[len - j - 1 + min] = map[j, i];
                }
                for (int j = min; j < len; j++)
                {
                    map[j, i] = c[j];
                }
            }
        }
    }
}
