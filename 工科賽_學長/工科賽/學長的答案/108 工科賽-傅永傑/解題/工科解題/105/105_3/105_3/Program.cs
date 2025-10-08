using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace _105_3
{
    class Program
    {
        static string[,] map;
        static void Main(string[] args)
        {
            Regex r = new Regex("\\s+");
            
            do
            {
                Console.WriteLine("請選擇操作項目：");
                Console.WriteLine("     <1>輸入二點座標<x1,y1>, <x2,y2>繪一線：");
                Console.WriteLine("     <2>輸入三個頂點座標<x1,y1>, <x2,y2>, <x3,y3>繪三角形：");
                Console.WriteLine("     <3>上題三角形水平翻轉：");
                Console.Write("請選擇：");
                int option = Convert.ToInt32(Console.ReadLine());
                switch(option)
                {
                    case 1:
                        Console.Write("x1,y1, x2,y2:");
                        int[] ab1 = r.Replace( Console.ReadLine()," ").Split(' ').Select(x => Convert.ToInt32(x)).ToArray();
                        map = new string[ab1.Max() + 1, ab1.Max() + 1];
                        DrawLine(new int[2] { ab1[0], ab1[1] }, new int[2] { ab1[2], ab1[3] });
                        ShowMap();
                        break;
                    case 2:
                        Console.Write("x1,y1, x2,y2, x3,y3:");
                        int[] ab2 = r.Replace(Console.ReadLine(), " ").Split(' ').Select(x => Convert.ToInt32(x)).ToArray();
                        map = new string[ab2.Max() + 1, ab2.Max() + 1];
                        DrawLine(new int[2] { ab2[0], ab2[1] }, new int[2] { ab2[2], ab2[3] });
                        DrawLine(new int[2] { ab2[0], ab2[1] }, new int[2] { ab2[4], ab2[5] });
                        DrawLine(new int[2] { ab2[2], ab2[3] }, new int[2] { ab2[4], ab2[5] });
                        ShowMap();
                        break;
                    case 3:
                        if (map != null)
                        {
                            reverseMap();
                        }
                        break;
                }
                Console.Write("繼續：請按1，結束：請按0：");
                if (Console.ReadKey().KeyChar == '1')
                {
                    Console.WriteLine();
                    continue;
                }
                else
                {
                    break;
                }

            }while(true);
        }
        static void reverseMap()
        {
            int length = (int)Math.Sqrt(map.Length) - 1;
            int newlength = length;
            for (int j = length - 1; j >= 0; j--)
            {
                for (int i = 1; i < length; i++)
                {
                    if (map[i, j] == "*")
                    {
                        if (i < newlength)
                        {
                            newlength = i;
                            break;
                        }
                    }
                }
            }

            for (int j = length; j >= 1; j--)
            {
                Console.Write(new string(' ', newlength));
                for (int i = length; i >= newlength; i--)
                {
                    Console.Write(map[j,i]);
                }
                Console.WriteLine();
            }
        }
        static void DrawLine(int[] a, int[] b)
        {
            int x = 0;
            int y = 0;
            int xd = b[0] - a[0];
            int yd = b[1] - a[1];
            int max = Math.Max(Math.Abs(xd),Math.Abs(yd));
            for (int i = 0; i <= max; i++)
            {
                x = a[0] + (int)Math.Ceiling((double)xd / max * i);
                y = a[1] + (int)Math.Floor((double)yd / max * i);
                map[y,x] = "*";
            }
        }
        static void ShowMap()
        {
            int length = (int)Math.Sqrt(map.Length) - 1;
            for (int i = length; i >= 1; i--)
            {
                for (int j = 1; j <= length; j++)
                {
                    map[i, j] = map[i, j] == null ? " " : map[i, j];
                    Console.Write(map[i,j]);
                }
                Console.WriteLine();
            }
        }
    }
}
