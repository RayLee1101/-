using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("N = ");
            int n = Convert.ToInt32(Console.ReadLine());
            var range = Enumerable.Range(1, n).ToList();
            List<int> result = new List<int>();
            int m = 5;
            int index = 0;
            while (result.Count <= n)
            {
                if (result.Count == n && result.Last() == 13)
                {
                    break;
                } else if (result.Count == n)
                {
                    range = Enumerable.Range(1, n).ToList();
                    result = new List<int>();
                    m += 1;
                }
                int i = (index) % (range.Count);
                int r = range[i];
                result.Add(r);
                index += m;
                if (index > range.Count)
                {
                    index = index % range.Count;
                    range = range.Except(result).ToList();
                }
            }
            Console.WriteLine($"停電順序：{string.Join(" ", result)}");
            Console.WriteLine($"M為：{m}");
            Console.ReadLine();
        }
    }
}
