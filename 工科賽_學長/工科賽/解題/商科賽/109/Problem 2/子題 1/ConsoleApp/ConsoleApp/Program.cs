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
                    var dateList = new List<DateTime>();
                    for (int j = 0; j < 2; j++)
                    {
                        var dateStr = x.ReadLine();
                        dateList.Add(DateTime.ParseExact(dateStr,"dd/MM/yyyy", null));
                    }

                    var age = dateList[0].Year - dateList[1].Year;
                    if (dateList[1].Month > dateList[0].Month)
                    {
                        age--;
                    } else if (dateList[1].Month == dateList[0].Month && dateList[1].Day > dateList[0].Day) {
                        age--;
                    }

                    Console.WriteLine(age);
                    outputStream.WriteLine(age);
                }

                x.Close();
                outputStream.WriteLine();
                Console.WriteLine();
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
