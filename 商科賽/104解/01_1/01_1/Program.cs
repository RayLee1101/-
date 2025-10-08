using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            List<int> result = new List<int>();
            for (int i = 0; i < number; i++)
            {
                int num = Convert.ToInt32(Console.ReadLine());
                int[] input = Console.ReadLine().Split(',').Select(x => int.Parse(x)).ToArray();
                int sum = 0;
                for(int j = 0; j < num - 1; j++)
                {
                    if (input[j] > input[j + 1])
                        sum += Math.Abs(input[j] - input[j + 1]) * 10;
                    else
                        sum += Math.Abs(input[j] - input[j + 1]) * 20;
                }
                result.Add(sum);
            }
            foreach (int i in result)
                Console.WriteLine(i);
            Console.ReadKey();
        }
    }
}
