using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 樂透
{
    class Program
    {
        static void Main(string[] args)
        {
            var stream1 = new StreamReader("in1.txt");
            var stream2 = new StreamReader("in2.txt");
            var outputStream = new StreamWriter("out.txt");
            var streamList = new List<StreamReader>() { stream1, stream2 };

            streamList.ForEach(stream =>
            {
                var totalCount = stream.ReadLine().toInt();
                for (int z = 0; z < totalCount; z++)
                {
                    var count = stream.ReadLine().toInt();
                    var numList = new List<int>();
                    for (int i = 0; i < count; i++)
                    {
                        numList.AddRange(stream.ReadLine().Split(',').Select(x => x.toInt()).ToList());
                    }

                    var maxCount = numList.GroupBy(x => x).OrderByDescending(x => x.Count()).First().Count();
                    numList = numList.GroupBy(x => x).Where(x => x.Count() == maxCount).Select(x=>x.Key).OrderBy(x=>x).ToList();
                    var result = String.Join(",", numList);
                    outputStream.WriteLine(result);
                    Console.WriteLine(result);
                    stream.ReadLine();
                }

                stream.Close();
                outputStream.WriteLine();
                Console.WriteLine();
            });

            outputStream.Close();
            Console.ReadKey();
        }
    }

    public static class Extensions
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }
    }
}
