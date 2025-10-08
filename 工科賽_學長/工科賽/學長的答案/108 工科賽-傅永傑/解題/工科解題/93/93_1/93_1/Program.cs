using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _93_1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] data = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
            List<int> ans = new List<int>();
            ans.Add(data[0]);
            while(ans.Last() != 0)
            {
                ans.Add(ans.Last() / 2 - data[1] / 5 < 0 ? 0 : ans.Last() / 2 - data[1] / 5);
            }
            Console.WriteLine(String.Join(" ", ans) + " " + (ans.Count - 2).ToString());
            Console.ReadKey();
        }
    }
}
