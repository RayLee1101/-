using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                Console.Write("Num1: ");
                var num1 = Console.ReadLine().toDouble();
                Console.Write("Num2: ");
                var num2 = Console.ReadLine().toDouble();
                Console.WriteLine(Math.Pow(num1, num2));
            }
        }
    }
    
    static class Extension
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }

        public static double toDouble(this string str)
        {
            return Convert.ToDouble(str);
        }
    }
}
