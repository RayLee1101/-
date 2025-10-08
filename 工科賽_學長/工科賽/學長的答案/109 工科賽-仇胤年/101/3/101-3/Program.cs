using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _101_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入逕向距離(r)=");
            double r = Convert.ToDouble(Console.ReadLine());
            int n = 0;
            while (true)
            {
                Console.Write("請輸入逕向多項式的次數距離(n)=");
                double c = Convert.ToDouble(Console.ReadLine());
                if (c < 0 || c != Convert.ToInt32(c))
                {
                    Console.WriteLine("請輸入非負整數");
                }
                else
                {
                    n = Convert.ToInt32(c);
                    break;
                }
            }
            for (int m=0;m<=n;m++)
            {
                if ((n-Math.Abs(m))%2 == 0)
                {
                    double ans = con(r,n,m);
                    Console.WriteLine($"計算逕向多項式(radial polynomials) . . . , r = {r}, n = {n}, m = {m}");
                    Console.WriteLine("所求之逕向多項式為 = "+ans);
                }
            }
            Console.WriteLine("計算完畢！");
            Console.ReadKey();
            
        }

        public static double con(double r,int n,int m)
        {
            double sum = 0;
            for (int s = 0;s<=(n-Math.Abs(m))/2;s++)
            {
                sum += ((
                    Math.Pow(-1, s) * a(n-s) * Math.Pow(r, n - 2 * s))
                    /
                    (a(s) * a((n+Math.Abs(m))/2-s) * a((n-Math.Abs(m))/2-s))
                    ) ;
            }
            return sum;
        }

        public static int a(int n)
        {
            int o = 1;
            for (int i=2;i<=n;i++)
            {
                o = o * i;
            }
            return o;
        }
    }
}
