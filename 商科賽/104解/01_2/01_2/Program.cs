using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            int[] value = Console.ReadLine().Split(',').Select(x => int.Parse(x)).ToArray();
            List<string> result = new List<string>();
            for (int i = 0; i < number; i++)
            {
                int[] res = new int[4];
                int[] num = Console.ReadLine().Split(',').Select(x => int.Parse(x)).ToArray();
                for(int j = 0; j < 6; j++)
                {
                    int n = 0;
                    for(int k = 0; k < 6; k++)
                    {
                        if (value.Contains(num[k]) && k != j)
                            n++;
                    }
                    if (n - 2 >= 0)
                        res[n - 2]++;
                }
                result.Add(string.Join(",", res));
            }
            foreach(string s in result) Console.WriteLine(s);
            Console.ReadKey();
        }
    }
}
