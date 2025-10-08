using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace _106_6
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("請輸入n:");
                int n = int.Parse(Console.ReadLine());
                Console.WriteLine();
                BigInteger ans = 1;
                for (int i = 2; i <= n; i++)
                {
                    ans *= i;
                }
                Console.WriteLine(ans);
                Console.WriteLine(ans.ToString().ToCharArray().Sum(x => int.Parse(x.ToString())));
                int count = 0;
                BigInteger dd = ans;
                for (BigInteger i = 2; i <= ans; i++)
                {
                    while (dd % i == 0)
                    {
                        dd = dd / i;
                        count += 1;
                    }
                    if (dd <= 1)
                        break;
                }
                Console.WriteLine(count.ToString());
                Console.WriteLine();
            }
        }
    }
}
