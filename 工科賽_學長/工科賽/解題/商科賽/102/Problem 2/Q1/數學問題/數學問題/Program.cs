using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 數學問題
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
                    var dataList = new List<List<int>>();
                    x.ReadLine().Replace("},{", "|").Split('|').ToList().ForEach(str =>
                    {
                        dataList.Add(str.Replace("{", "").Replace("}", "").Split(',').ToList().Select(z => z.toInt()).ToList());
                    });

                    var union = dataList[0].Union(dataList[1]).OrderBy(n=>n).ToList().format();
                    var intersection = dataList[0].Intersect(dataList[1]).OrderBy(z => z).ToList().format();
                    var setDifference = dataList[0].Except(dataList[1]).OrderBy(z => z).ToList().format();
                    var symmetricDifference = dataList[0].Union(dataList[1]).Except(dataList[0].Intersect(dataList[1])).OrderBy(z => z).ToList().format();

                    var result = $"{union},{intersection},{setDifference},{symmetricDifference}";

                    outputStream.WriteLine(result);
                    Console.WriteLine(result);
                }

                outputStream.WriteLine();
                Console.WriteLine();
                x.Close();
            });

            Console.ReadKey();
            outputStream.Close();
        }
    }

    static class Extensions
    {
        public static int toInt(this object obj)
        {
            return Convert.ToInt32(obj);
        }

        public static string format(this List<int> numList)
        {
            if(numList.Count == 0)
            {
                return "N";
            }
            return "{" + string.Join(",", numList) + "}";
        }
    }
}
