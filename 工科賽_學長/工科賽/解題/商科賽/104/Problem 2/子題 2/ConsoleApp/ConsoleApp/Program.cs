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
            var in1Stream = new StreamReader("./in1.txt");
            var in2Stream = new StreamReader("./in2.txt");
            var outStream = new StreamWriter("./out.txt");
            var streamList = new List<StreamReader> { in1Stream, in2Stream };
            streamList.ForEach(x =>
            {
                var count = x.ReadLine().toInt();
                for (int i = 0; i < count; i++)
                {
                    var intList = x.ReadLine().Split(',').Select(z => z.ToString().toInt()).ToList();
                    var result = GCD(intList);
                    outStream.WriteLine(result);
                }

                outStream.WriteLine();
                x.Close();
            });

            outStream.Close();
            Console.WriteLine("Done");
            Console.ReadKey();
        }

        private static int GCD(List<int> numList)
        {
            var result = 1;
            for (int i = 2; i < numList.Max(); i++)
            {
                if(numList.All(x=>x % i == 0))
                {
                    result = i;
                }
            }
            return result;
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
