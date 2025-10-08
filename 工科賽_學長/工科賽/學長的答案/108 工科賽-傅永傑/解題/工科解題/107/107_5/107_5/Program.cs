using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _107_5
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            string num = Console.ReadLine();
            int[] numar = num.Split(' ').Select(x => Convert.ToInt32(x)).ToArray();
            int max = 0;
            int start = 0;
            int end = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 1; j <= (n - i); j++)
                {
                    int sum = numar.Skip(i).Take(j).Sum();
                    if(sum > max)
                    {
                        max = sum;
                        start = i;
                        end = j + i - 1;
                    }
                }
            }
            Console.WriteLine(max);
            Console.WriteLine(start + " " + end);
            Console.ReadKey();
        }
    }
}
