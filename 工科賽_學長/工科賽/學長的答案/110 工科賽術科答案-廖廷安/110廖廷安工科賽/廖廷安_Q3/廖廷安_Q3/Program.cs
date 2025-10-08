using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace 廖廷安_Q3
{
    class Program
    {
        static List<BigInteger> fs;
        static BigInteger[] c;

        static void Main(string[] args)
        {
            fs = new List<BigInteger>();
            c = new BigInteger[93];
            c[1] = 1;
            c[2] = 1;
            for (int i = 1; i <= 92; i++)
            {
                BigInteger f = GetF(i);
                c[i] = f;
                fs.Add(f);
            }
            int index = 1;
            fs.ForEach(x =>
            {
                Console.WriteLine($"{index.ToString().PadLeft(2, ' ')} {x}");
                index += 1;
            });
            int len = "請從費式數列(Fibonacci Sequence)中選擇第1個數:".Length;
            Console.Write("請從費式數列(Fibonacci Sequence)中選擇第1個數:");
            int index1 = Convert.ToInt32(Console.ReadLine()) - 1;
            Console.WriteLine($"您選擇第 {index1 + 1} 費式數列(Fibonacci Sequence):".PadRight(len, ' ') + fs[index1].ToString());
            Console.Write("請從費式數列(Fibonacci Sequence)中選擇第2個數:");
            int index2 = Convert.ToInt32(Console.ReadLine()) - 1;
            Console.WriteLine($"您選擇第 {index2 + 1} 費式數列(Fibonacci Sequence):".PadRight(len, ' ') + fs[index2].ToString());
            Console.WriteLine($"兩個費式數列(Fibonacci Sequence) 相加結果為:".PadRight(len - 1, ' ') + (fs[index1] + fs[index2]).ToString());
            Console.ReadLine();
        }

        static BigInteger GetF(int input)
        {
            if (c[input] != 0)
            {
                return c[input];
            }
            return GetF(input - 1) + GetF(input - 2);
        }
    }
}
