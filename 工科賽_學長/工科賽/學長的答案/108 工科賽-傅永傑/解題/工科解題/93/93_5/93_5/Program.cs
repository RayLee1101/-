using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _93_5
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                int[] data = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
                if (data[0] == 1)
                {
                    Console.WriteLine(data[1] * 5 + 600);
                }
                else if (data[0] == 2)
                {
                    int ans = (int)(data[1] * 60 * 0.15 - 200);
                    Console.WriteLine(ans < 200 ? 200 : ans);
                }
                else if (data[0] == 3)
                {
                    int ans = (int)((data[1] * 60 - 300) * 0.2 - 66);
                    Console.WriteLine(ans < 66 ? 66 : ans);
                }
            }
        }
    }
}
