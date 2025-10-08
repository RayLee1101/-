using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace C
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> input = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToList();
            input.Add(0);
            int sum = 0;
            for(int i = 0; i < 2; i++)
            {
                int n = i;
                int num = 0;
                while(n < input.Count())
                {
                    if (input[n + 1] > input[n + 2])
                    {
                        sum += input[n];
                        n += 1;
                    }
                    else
                    {
                        sum += input[n];
                        n += 2;
                    }
                }
                if(num > sum)
                {
                    sum = num;
                }
            }
        }
    }
}
