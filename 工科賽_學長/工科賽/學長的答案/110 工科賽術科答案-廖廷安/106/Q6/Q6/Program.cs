using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace Q6
{
    class Program
    {
        static List<int> l;

        static void Main(string[] args)
        {
            l = new List<int>();
            for (int i = 1; i <= 100; i++)
            {
                int a = 0;
                for (int j = 2; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        a += 1;
                    }
                }
                if (a == 0)
                {
                    l.Add(i);
                }
            }

            while(true)
            {
                int input = Convert.ToInt32(Console.ReadLine());
                List<int> childrens = new List<int>();
                for (int i = 2; i <= input; i++)
                {
                    childrens.AddRange(GetChildrens(i));
                }
                int totalCount = childrens.Count;
                System.Numerics.BigInteger all = 1;
                childrens.ForEach(x =>
                {
                    all *= x;
                });
                Console.WriteLine(all);
                all = all.ToString().ToCharArray().Select(x => Convert.ToInt32(x.ToString())).Sum();
                Console.WriteLine(all);
                Console.WriteLine(totalCount);
                Console.WriteLine();
            }
        }

        static List<int> GetChildrens(int input)
        {
            if (l.Any(x => x == input))
            {
                return new List<int>() { input };
            }
            List<int> result = new List<int>();
            int i = 2;
            while(i <= input && result.Count == 0)
            {
                if (input % i == 0)
                {
                    result.AddRange(GetChildrens(i));
                    result.AddRange(GetChildrens(input / i));
                }
                i += 1;
            }
            result = result.Where(x => x != 1).ToList();
            return result;
        }
    }
}
