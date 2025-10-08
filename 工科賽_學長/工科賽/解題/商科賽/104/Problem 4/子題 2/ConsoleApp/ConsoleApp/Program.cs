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
                    var result = new List<Side>();
                    var dataList = new List<Side>();
                    var alphaCount = new List<String>();
                    var test = x.ReadLine();
                    test.Split(' ').ToList().ForEach(side =>
                    {
                        var dataArray = side.Split(',');
                        var data = new Side();
                        data.from = dataArray[0];
                        data.to= dataArray[1];
                        alphaCount.Add(data.from);
                        alphaCount.Add(data.to);
                        data.value = dataArray[2].toInt();
                        dataList.Add(data);
                    });

                    dataList = dataList.OrderBy(v => v.value).ToList();
                    dataList.ForEach(t =>
                    {
                        if((result.Any(z => z.from == t.from) && result.Any(z => z.from == t.to))
                        || (result.Any(z => z.to == t.from) && result.Any(z => z.to == t.to)))
                        {
                            return;
                        } else
                        {
                            result.Add(t);
                        }
                    });

                     var sum = result.Take(alphaCount.Distinct().Count() - 1).Sum(v => v.value);
                    Console.WriteLine(sum);
                    outputStream.WriteLine(sum);
                }

                Console.WriteLine();
                outputStream.WriteLine();
                x.Close();
            });

            outputStream.Close();
            Console.ReadKey();
        }
    }

    class Side
    {
        public String from;
        public String to;
        public int value;
    }

    static class Extensions
    {
        public static int toInt(this object obj)
        {
            return Convert.ToInt32(obj);
        }
    }
}
