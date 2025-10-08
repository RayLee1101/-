using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace D
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());   
            for(int k = 0; k < number; k++)
            {
                int n = Convert.ToInt32(Console.ReadLine());
                int[] dp = new int[n + 1];
                dp[1] = 1;

                for (int i = 2; i <= n; i++)
                {
                    for (int j = 1; j <= i / 2; j++)
                    {
                        dp[i] = Math.Max(dp[i], Math.Max(j, dp[j]) * Math.Max(i - j, dp[i - j]));
                    }
                }
                Console.WriteLine(dp[n]);

            }
            Console.ReadLine();
        }
    }
}
