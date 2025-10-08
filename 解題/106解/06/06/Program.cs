using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace _06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BigInteger biging = 1;
            int num = Convert.ToInt32(Console.ReadLine());
            for(int i = 2; i <= num; i++)
            {
                biging *= i;
            }
            Console.WriteLine(biging);
            BigInteger big = biging;
            BigInteger n = 0;
            while(biging > 0)
            {
                n += biging % 10;
                biging /= 10;
            }
            Console.WriteLine(n);
            int add = 0;
            for(int i = 2; i <= big; ++i)
            {
                while(big % i == 0)
                {
                    big /= i;
                    add++;
                }
            }
            Console.WriteLine(add);
            Console.ReadKey();
        }
    }
}
