using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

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
            streamList.ForEach(stream =>
            {
                var count = int.Parse(stream.ReadLine());
                for (int i = 0; i < count; i++)
                {
                    // 0: target, 1: index1, 2: index2
                    var dataList = stream.ReadLine().ToString().Split(',');
                    var combinList = GetPermutations(dataList.First()).ToList();
                    var firstData = combinList[dataList[1].toInt() - 1];
                    var secondData = combinList[dataList[2].toInt() - 1];
                    var result = (firstData + secondData).ToString();
                    outStream.WriteLine(result);
                }
                outStream.WriteLine();

                stream.Close();
            });

            outStream.Close();
            Console.WriteLine("Done");
            Console.ReadKey();
        }

        private static IEnumerable<int> GetPermutations(string cTemp)
        {
            if (cTemp.Length == 1) { return new List<int> { int.Parse(cTemp) }; }

            //如果文字長度不是1就再度遞迴
            var result = new List<string>();
            cTemp.ToList().ForEach(cChar =>
            {
                result.AddRange(GetPermutations(new string(cTemp.Where(x => x != cChar).ToArray()))
                    .Select(cString =>
                    {
                        return $"{cChar}{cString}";
                    }));
            });
            return result.Select(x => int.Parse(x)).OrderBy(x => x);
        }
    } 
}
