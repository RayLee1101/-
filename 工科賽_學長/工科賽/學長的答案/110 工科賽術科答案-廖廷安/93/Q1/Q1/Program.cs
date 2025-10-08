using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q1
{
    class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            var split = input.Split(' ').Select(x => Convert.ToInt32(x)).ToList();
            int h = split[0];
            int d = split[1];
            int times = 0;
            List<int> history = new List<int>() { h };
            while (h > 0)
            {
                h = h / 2 - d / 5;
                if (h < 0)
                {
                    h = 0;
                }
                times += 1;
                history.Add(h);
            }
            times -= 1;
            history.Add(times);
            Console.WriteLine(string.Join(" ", history));
            Console.ReadLine();
        }
    }
}
