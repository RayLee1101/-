using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            List<int> result = new List<int>();
            for(int i = 0; i < number; i++)
            {
                int[] num = Console.ReadLine().Split(',').Select(x => int.Parse(x)).ToArray();
                int res = 1;
                for(int j = 1; j <= num.Min(); j++)
                {
                    bool b = true;
                    for (int k = 0; k < num.Length; k++)
                        if (num[k] % j != 0)
                            b = false;
                    if (b) res = j;
                }
                result.Add(res);
            }
            foreach(int i in result)Console.WriteLine(i);
            Console.ReadKey();
        }
    }
}
