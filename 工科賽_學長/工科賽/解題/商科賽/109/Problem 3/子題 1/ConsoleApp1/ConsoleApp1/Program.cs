using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ConsoleApp1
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
                    var data = x.ReadLine();
                    if (data.reverse() == data)
                    {
                        outputStream.WriteLine(data);
                        Console.WriteLine(data);
                    }
                    else
                    {
                        var result = data;
                        while (result.reverse() != result)
                        {
                            result = (result.toInt() + result.reverse().toInt()).ToString();
                        }

                        outputStream.WriteLine(result);
                        Console.WriteLine(result);
                    }
                }

                outputStream.WriteLine();
                Console.WriteLine();
                x.Close();
            });

            outputStream.Close();
            Console.ReadKey();
        }
    }

    static class Extensions
    {
        public static int toInt(this object obj)
        {
            return Convert.ToInt32(obj);
        }

        public static String reverse(this String str)
        {
            return new string(str.Reverse().ToArray());
        }
    }
}
