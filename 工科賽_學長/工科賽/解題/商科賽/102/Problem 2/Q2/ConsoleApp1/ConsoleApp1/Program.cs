using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
                var count = int.Parse(x.ReadLine()).toInt();
                for (int i = 0; i < count; i++)
                {
                    var dataList = x.ReadLine().Split(',').Select(c=>c.toInt()).ToList();
                    var allData = allItem(dataList[0].ToString());
                    var result = getGDC(allData[dataList[1] - 1], allData[dataList[2] - 1]);
                    outputStream.WriteLine(result);
                    Console.WriteLine(result);
                }

                outputStream.WriteLine();
                Console.WriteLine();
            });

            outputStream.Close();
            Console.ReadKey();
        }

        private static int getGDC(int num1, int num2)
        { 
            var result = 1;
            var max = Math.Max(num1, num2);
            for (int i = 2; i < max; i++)
            {
                if(num1 % i == 0 && num2 % i == 0)
                {
                    result = i;
                }
            }

            return result;
        }

        private static List<int> allItem(string str)
        {
            if (str.Length == 1) return new List<int>() { str.toInt() };

            var result = new List<String>();
            str.ToList().ForEach(c =>
            {
                result.AddRange(allItem(new string(str.Where(x => x != c).ToArray())).Select(x=>
                {
                    return $"{c}{x}";
                }));
            });
            return result.Select(x => x.toInt()).OrderBy(x => x).ToList();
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
 