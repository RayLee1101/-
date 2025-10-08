using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace 兩線相交
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                List<Point> data = new List<Point>();
                for (int i = 0; i < 4; i++)
                {
                    Console.Write($"請輸入點{i + 1}的x y:");
                    int[] dat = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
                    data.Add(new Point(dat[0], dat[1]));
                }
                double A1 = data[1].Y - data[0].Y;
                double B1 = data[0].X - data[1].X;
                double C1 = A1 * data[0].X + B1 * data[0].Y;

                double A2 = data[3].Y - data[2].Y;
                double B2 = data[2].X - data[3].X;
                double C2 = A2 * data[2].X + B2 * data[2].Y;

                double num = A1 * B2 - A2 * B1;
                if (num == 0) Console.WriteLine("線無交叉");
                else
                {
                    double x = (B2 * C1 - B1 * C2) / num;
                    double y = (A1 * C2 - A2 * C1) / num;
                    if (x > data.Max(item => item.X) || x < data.Min(item => item.X) || y > data.Max(item => item.Y) || y < data.Min(item => item.Y))
                        Console.WriteLine("線無交叉");
                    else
                        Console.WriteLine("線有交叉，點位於(" + x.ToString() + "," + y.ToString() + ")");
                }
            }
        }
    }
}
