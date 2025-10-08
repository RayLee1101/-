using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var in1Stream = new StreamReader("in1.txt");
            var in2Stream = new StreamReader("in2.txt");
            var outStream = new StreamWriter("out.txt");
            var streamList = new List<StreamReader> { in1Stream, in2Stream };
            streamList.ForEach(x =>
            {
                var count = x.ReadLine().toInt();
                for (int i = 0; i < count; i++)
                {
                    var num = x.ReadLine().ToString().toInt();
                    outStream.WriteLine(To2Digit(num).Count(z => z == '1'));
                }
                outStream.WriteLine();
                x.Close();
            });

            outStream.WriteLine();
            outStream.Close();

            Console.WriteLine("Done");
            Console.ReadKey();
        }

        private static string To2Digit(int num)
        {
            var result = new StringBuilder();
            while(num > 1)
            {
                var digit = num % 2 == 0 ? 0 : 1;
                result.Append(digit.ToString());
                num -= digit;
                num /= 2;
            }
            result.Append(num);

            return result.ToString();
        }
    }

    static class Extensions
    {
        public static int toInt(this object obj)
        {
            return Convert.ToInt32(obj);
        }
    }
}
