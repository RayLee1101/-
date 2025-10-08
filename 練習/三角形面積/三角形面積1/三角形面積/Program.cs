using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 三角形面積
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[][] points = new int[3][]
            {
                new int[2], new int[2], new int[2]
            };
            int minX = 10000000, minY = 10000000, maxX = 0, maxY = 0;
            for (int i = 0; i < 3; i++)
            {
                points[i] = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
                if (points[i][0] < minX) minX = points[i][0];
                if (points[i][0] > maxX) maxX = points[i][0];
                if (points[i][1] < minY) minY = points[i][1];
                if (points[i][1] > maxY) maxY = points[i][1];
            }
            int num = (maxX - minX) * (maxY - minY);
            for(int i = 0; i < 3; i++)
            {
                num -= Math.Abs(points[i][0] - points[(i + 1) % 3][0]) * Math.Abs(points[i][1] - points[(i + 1) % 3][1]) / 2;
            }
            Console.Write(num.ToString());
            Console.Read();
        }
    }
}
