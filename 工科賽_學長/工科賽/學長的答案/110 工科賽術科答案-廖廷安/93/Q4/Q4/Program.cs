using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q4
{
    class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                int input = Convert.ToInt32(Console.ReadLine());
                List<List<double>> results = new List<List<double>>();
                for (double i = 1; i <= Math.Sqrt(input); i++)
                {
                    for (double j = 1; j <= Math.Sqrt(input); j++)
                    {
                        if (Math.Pow(i, 2) + Math.Pow(j, 2) == input)
                        {
                            results.Add(new List<double>() { i, j });
                        }
                    }
                }

                Console.WriteLine("count  X  Y");
                int index = 1;
                results.ForEach(x =>
                {
                    Console.WriteLine(index.ToString().PadLeft(5, ' ') + " " + x[0].ToString().PadLeft(2, ' ') + " " + x[1].ToString().PadLeft(2, ' '));
                    index += 1;
                });
                if (results.Count == 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("Sonny, No answer found.");
                } else
                {
                    Console.WriteLine($"There are {results.Count} possible answers.");
                }
            }
        }
    }
}
