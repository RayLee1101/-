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
                    var num = x.ReadLine().toInt();
                    var result = new StringBuilder();

                    if(num == 1)
                    {
                        outputStream.WriteLine("1");
                        Console.WriteLine("1");
                        continue;
                    }

                    for (int j = 9; j >= 2; j--)
                    {
                        if(num % j == 0)
                        {
                            num /= j;

                            if(j == 2)
                            {
                                if(num == 1)
                                {
                                    result.Append(j);
                                }
                            }
                            else
                            {
                                result.Append(j);
                            }   
                        }
                    }

                    if (String.IsNullOrEmpty(result.ToString()))
                    {
                        outputStream.WriteLine("-1");
                        Console.WriteLine("-1");
                    }
                    else
                    {
                        var value = new String(result.ToString().Reverse().ToArray());
                        outputStream.WriteLine(value);
                        Console.WriteLine(value);
                    }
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
