using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 海龍公式
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 3, b = 4, c = 5;
            int s = (a + b + c) / 2;
            Console.WriteLine("海龍公式：" + Math.Sqrt(s * (s - a) * (s - b) * (s - c)));
            Console.ReadKey();
        }
    }
}
