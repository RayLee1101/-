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
                var dataList = x.ReadToEnd().Split('\n').ToList();
                dataList.ForEach(z =>
                {
                    var numList = z.Split(' ').Select(f => f.toInt()).ToList();
                    var n = numList[0];
                    var t = numList[1];
                    numList.Remove(n);
                    numList.Remove(t);


                    var result = getMax(n, numList);
                    Console.WriteLine(result);
                    outputStream.WriteLine(result);
                });

                x.Close();
                Console.WriteLine();
                outputStream.WriteLine();
            });

            Console.ReadKey();
            outputStream.Close();
        }

        public static int getMax(int target, List<int> numList)
        {
            var sum = 0;
            var dif = target - sum;
            for (int i = 0; i < numList.Count(); i++)
            {
                var num1 = numList[i];
                for (int j = 0; j < numList.Count(); j++)
                {
                    var num2 = numList[j];
                    if (num2 == num1)
                    {
                        continue;
                    }

                    var result = num1 + num2;
                    if (target - result < dif && target - result >= 0)
                    {
                        dif = target - result;
                        sum = result;
                    }
                }
            }

            return sum;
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
