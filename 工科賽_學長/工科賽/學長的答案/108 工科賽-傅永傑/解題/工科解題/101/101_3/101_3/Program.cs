using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入逕向距離(r) = ");
            double r = Convert.ToDouble(Console.ReadLine());
            double n = -1;
            while(true)
            {
                Console.Write("請輸入一個逕向多項式的次數(n) = ");
                n = Convert.ToDouble(Console.ReadLine());
                if (n >= 0 && (int)n == n)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("請輸入一個非負整數");
                }
            }
            int m = 0;
            while (Math.Abs(m) <= n)
            {
                if ((n - Math.Abs(m)) % 2 == 0)
                {
                    Console.WriteLine("計算逕向多項式(radial polynomials) ..., r = " + r.ToString() + ", n = " + n.ToString() + ", m = " + m.ToString());
                    Console.WriteLine("所求之逕向多項式為 = " + AnsFactor(r,n,m).ToString());
                }
                m += 1;
            }
            Console.WriteLine("計算完畢!");
            while (Console.ReadKey().Key != ConsoleKey.Enter)
            {
            }
        }
        static double factoria(double n)
        {
            double sum = 1;
            for (int i = 1; i <= n; i++)
            {
                sum *= i;
            }
            return sum;
        }
        static double AnsFactor(double r, double n, double m)
        {
            double sum = 0;
            for(int s = 0;s <= (n - Math.Abs(m)) / 2;s++)
            {
                sum += (Math.Pow(-1, s) * factoria(n - s) * Math.Pow(r, n - 2 * s) / 
                    (
                        factoria(s) *
                        factoria((n + Math.Abs(m)) / 2 - s) *
                        factoria((n - Math.Abs(m)) / 2 - s)
                    ));
            }
            return sum;
        }
    }
}
