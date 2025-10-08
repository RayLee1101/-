using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 正弦法
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 2, b = 1;
            double d = 60;
            Console.WriteLine("正弦法：" + (Math.Sin(d / 180 * Math.PI) * a * b) / 2);
            Console.ReadKey();
        }
    }
}
