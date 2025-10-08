using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 兩線相交
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double x1 = -22, y1 = -12, x2 = 15, y2 = 18;
            double x3 = -10, y3 = -5, x4 = 18, y4 = 15;

            double a = (y2 - y1) / (x2 - x1);
            double b = y1 - a * x1;
            double c = a * x1 + b * y1;
            double d = (y4 - y3) / (x4 - x3);
            double e = y3 - d * x3;
            double f = d * x3 + e * y3;

            double N = (c * e - b * f) / (a * e - b * d);
            double O = (c * d - a * f) / (b * d - a * e);

            Console.WriteLine($"{N}, {O}");
            Console.ReadLine();
        }
    }
}
