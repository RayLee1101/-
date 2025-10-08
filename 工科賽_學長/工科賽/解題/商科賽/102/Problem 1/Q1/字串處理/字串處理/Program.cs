using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 字串處理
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
                var count = Convert.ToInt32(stream.ReadLine());
                for (int i = 0; i < count; i++)
                {
                    var dataLine = stream.ReadLine();
                    var numStr = "0123456789";
                    var resultList = new List<int>();
                    dataLine.ToList().ForEach(x =>
                    {
                        if (numStr.Contains(x))
                        {
                            resultList.Add(Convert.ToInt32(x.ToString()));
                        }
                    });

                    var result = string.Join("", resultList.Distinct().OrderBy(x => x));
                    if(string.IsNullOrEmpty(result))
                    {
                        result = "N";
                    }
                    outputStream.WriteLine(result);
                    Console.WriteLine(result);
                }

                Console.WriteLine();
                stream.Close();
            });

            Console.ReadKey();
            outputStream.Close();
        }
    }
}
