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
            var outputStream = new StreamWriter("out.txt");
            var streamArray = new List<StreamReader> { in1Stream, in2Stream };
            streamArray.ForEach(x =>
            {
                var count = int.Parse(x.ReadLine());
                for (int i = 0; i < count; i++)
                {
                    var dataList = x.ReadLine().Split(' ').Select(z => z.toInt()).ToList();
                    var max = dataList.Max();
                    dataList.RemoveAll(z=>z == max);
                    var max2 = max;
                    if (dataList.Count() != 0)
                    {
                        max2 = dataList.Max();
                    }
                    
                    var result = $"{max} {max2}";
                    outputStream.WriteLine(result);
                    Console.WriteLine(result);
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
    }
}
