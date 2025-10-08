using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using System.Diagnostics.Eventing.Reader;

namespace _03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            long[] nums = new long[92];
            nums[0] = 1;
            nums[1] = 1;
            for(int i = 2; i < 92; i++)
            {
                nums[i] = nums[i - 1] + nums[i - 2];
            }
            for(int i = 1; i <= 92; i++)
            {
                Console.WriteLine(i + " " + nums[i - 1]);
            }
            BigInteger result = 0;
            Console.Write("請從費式數列(Fibonacci Sequence)中選擇第1個數:");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("您選擇第 " + num1 + " 費式數列(Fibonacci Sequence):      "  + nums[num1-1]);
            result += nums[num1 - 1];
            Console.Write("請從費式數列(Fibonacci Sequence)中選擇第2個數:");
            int num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("您選擇第 " + num2 + " 費式數列(Fibonacci Sequence):      " + nums[num2 - 1]);
            result += nums[num2 - 1];
            Console.WriteLine("兩個費式數列(Fibonacci Sequence)相加結果為:     " + result);
            Console.Read();
        }
    }
}
