using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var in1Stream = new StreamReader("in1.txt");
            var in2Stream = new StreamReader("in2.txt");
            var outputStream = new StreamWriter("out.txt");
            var streamArray = new List<StreamReader> { in1Stream, in2Stream };
            streamArray.ForEach(x =>
            {
                var count = int.Parse(x.ReadLine());
                for (int i = 0; i < count; i++)
                {
                    var numList = x.ReadLine().Split(' ').Select(z => z.toInt()).ToList();
                    var result = GetMax(numList.ToArray()).ToString();
                    outputStream.WriteLine(result);
                    Console.WriteLine(result);
                }

                Console.WriteLine();
                outputStream.WriteLine();
                x.Close();
            });

            outputStream.Close();
            Console.ReadKey();
        }


        public static int GetMax(int[] array)
        {
            int max = array[0], sum;
            for (int start = 0; start < array.Length; start++)
                for (int end = 0; end < array.Length; end++)
                {
                    sum = 0;
                    for (int i = start; i <= end; i++)
                        sum += array[i];

                    if(start <= end)
                    {
                        max = Math.Max(max, sum);
                    }
                }
            return max;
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
