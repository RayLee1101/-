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
            while (true)
            {
                List<Point> points = new List<Point>();
                string[] arr = { "A", "B", "C", "D" };
                for (int i = 0; i < 4; i++)
                {
                    Console.Write($"{arr[i]}(X{i + 1},Y{i + 1})=");
                    var split = Console.ReadLine().Split(' ').Select(z => Convert.ToInt32(z)).ToList();
                    points.Add(new Point(split[0], split[1]));
                }

                double dy1 = points[1].Y - points[0].Y;
                double dx1 = points[0].X - points[1].X;
                double d1 = dy1 * points[0].X + dx1 * points[0].Y;

                double dy2 = points[3].Y - points[2].Y;
                double dx2 = points[2].X - points[3].X;
                double d2 = dy2 * points[2].X + dx2 * points[2].Y;

                double numitor = dy1 * dx2 - dy2 * dx1;
                if (numitor == 0) Console.WriteLine("線無交叉");
                else
                {
                    double x = (dx2 * d1 - dx1 * d2) / numitor;
                    double y = (dy1 * d2 - dy2 * d1) / numitor;
                    if (x > points.Max(z => z.X) || x < points.Min(z => z.X) || y > points.Max(z => z.Y) || y < points.Min(z => z.Y))
                        Console.WriteLine("線無交叉");
                    else
                        Console.WriteLine("線有交叉");
                }
            }
        }
    }
}
