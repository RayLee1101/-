using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace _02_2_改
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            List<int> result = new List<int>();
            for(int i = 0; i< number; i++)
            {
                int[] input = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
                result.Add((int)BigInteger.ModPow(input[0], input[1], input[2]));
            }
            foreach(int n in result) 
                Console.WriteLine(n);
            Console.ReadKey();
        }
    }
}
