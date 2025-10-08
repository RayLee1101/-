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
                    var line = x.ReadLine();
                    line = new string(line.Reverse().ToArray());
                    var strA = new StringBuilder();
                    var strB = new StringBuilder();
                    foreach(var item in line)
                    {
                        if(item == '4')
                        {
                            strB.Append("1");
                            strA.Append("3");
                        } else
                        {
                            strB.Append("0");
                            strA.Append(item);
                        }
                    }

                    var result = $"{new string(strA.ToString().Reverse().ToArray()).toInt()} {new string(strB.ToString().Reverse().ToArray()).toInt()}";
                    Console.WriteLine(result);
                    outputStream.WriteLine(result);
                }

                Console.WriteLine();
                outputStream.WriteLine();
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
