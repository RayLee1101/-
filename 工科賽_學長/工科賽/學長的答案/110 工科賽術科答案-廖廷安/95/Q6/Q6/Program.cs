using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("輸入：");
            string input = Console.ReadLine();
            var group = input.ToCharArray()
                .Select(x => x.ToString())
                .GroupBy(x => x)
                .ToList();
            group = group.OrderByDescending(x => x.Count()).ToList();
            Console.WriteLine(string.Join(";", group.Select(x => $"\"{x.Key}\"={x.Count()}")));
            Console.ReadKey();
        }
    }
}
