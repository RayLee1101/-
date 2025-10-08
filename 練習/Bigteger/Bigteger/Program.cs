using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace Bigteger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BigInteger n1 = 1234567890;
            BigInteger n2 = 9876543210;

            Console.WriteLine(n1 + n2);
            Console.WriteLine(n1 - n2);
            Console.WriteLine(n1 * n2);
            Console.WriteLine(n1 / n2);
            Console.WriteLine(n1 % n2);
            Console.WriteLine(BigInteger.ModPow(n1, 1, n2));
            Console.WriteLine(BigInteger.GreatestCommonDivisor(n1, n2));

            Console.ReadKey();
        }
    }
}
