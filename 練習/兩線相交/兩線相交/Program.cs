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
            double x1 = -12, y1 = 12, x2 = 14, y2 = -14;
            double x3 = 12, y3 = -12, x4 = 18, y4 = 15;

            double a = y2 - y1;
            double b = x1 - x2;
            double c = x2 * y1 - y2 * x1;
            double d = y4 - y3;
            double e = x3 - x4;
            double f = x4 * y3 - y4 * x3;

            double den = a * e - b * d;

            if(den != 0)
            {
                double N = (c * e - b * f) / den;
                double O = (a * f - c * d) / den;
                Console.WriteLine(N + "," + O);
            }
            else
               Console.WriteLine("null");
            Console.ReadKey();
        }
    }
}
