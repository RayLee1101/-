using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q5
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                int count = Convert.ToInt32(Console.ReadLine());
                var arr = Console.ReadLine().Split(' ').Select(x => Convert.ToInt32(x)).ToList();
                int max = 0;
                int curr = 0;
                int pre = 0;
                int aIndex = 0, bIndex = 0;
                for (int i = 0; i < arr.Count; i++)
                {
                    curr += arr[i];
                    if (curr < 0)
                    {
                        curr = 0;
                        aIndex -= 1;
                    }
                    else if (max < curr)
                    {
                        aIndex += 1;
                        bIndex = i;
                        max = curr;
                    }
                    pre = curr;
                }
                Console.WriteLine(max);
                Console.WriteLine($"{aIndex} {bIndex}");
            }
        }
    }
}
