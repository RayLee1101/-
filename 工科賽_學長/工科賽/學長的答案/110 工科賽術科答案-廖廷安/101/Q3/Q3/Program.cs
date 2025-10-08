using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q3
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.Write("請輸入逕向距離(r) = ");
            double r = Convert.ToDouble(Console.ReadLine());
            Console.Write("請輸入逕向多項式次數(n) = ");
            int n = Convert.ToInt32(Console.ReadLine());
            for (int m = 0; m <= n; m++)
            {
                if ((n - Math.Abs(m)) % 2 != 0)
                {
                    continue;
                }
                Console.WriteLine($"計算逕向多項式(radial polynomials)..., r = {r}, n = {n}, m = {m}");
                double result = 0d;
                for (int s = 0; s <= (n - Math.Abs(m)) / 2; s++)
                {
                    result += Math.Pow(-1, s) * (AAA(n - s) / (AAA(s) * AAA(((n + Math.Abs(m)) / 2) - s) * AAA(((n - Math.Abs(m)) / 2) - s))) * Math.Pow(r, n - 2 * s);
                }
                Console.WriteLine($"所求知逕向多項式 = {result}");
            }
            Console.WriteLine("計算完畢!");
            Console.ReadLine();
        }

        static int AAA(int input)
        {
            if (input <= 1)
            {
                return 1;
            }
            return input * AAA(input - 1);
        }
    }
}
