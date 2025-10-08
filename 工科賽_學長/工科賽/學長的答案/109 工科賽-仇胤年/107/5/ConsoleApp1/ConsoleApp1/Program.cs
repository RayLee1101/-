using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            List<int> d = new List<int>();
            string[] l = Console.ReadLine().Split(' ');
            foreach(string a in l)
            {
                d.Add(Convert.ToInt32(a));
            }
            List<int[]> data = new List<int[]>();
            for(int i = 1; i <= n; i++)
            {
                for(int j = 0; j <= n - i; j++)
                {
                    int sum = 0;
                    for(int k = j; k < i+j; k++)
                    {
                        sum += d[k];
                    }
                    data.Add(new int[] { 
                        sum,j,i+j-1
                    });
                }
            }
            int[] o = data.OrderByDescending(a=>a[0]).ToArray()[0];
            Console.WriteLine(o[0]);
            if (data[0][1] == o[2])
            {
                Console.WriteLine(o[1]);
            }
            else
            {
                Console.WriteLine($"{o[1]} {o[2]}");
            }
            Console.ReadKey();
        }
    }
}
