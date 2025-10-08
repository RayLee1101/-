using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = Convert.ToInt32(Console.ReadLine());
            int[] ints = new int[num];
            string[] str = Console.ReadLine().Split(' ');
            for(int i = 0; i < num; i++)
            {
                ints[i] = Convert.ToInt32(str[i]);
            }
            int max = 0;
            int[] result = new int[2];
            for(int i = 0; i < num; i++)
            {
                for(int j = i; j < num; j++)
                {
                    int n = 0;
                    for(int k = i; k <= j; k++)
                    {
                        n += ints[k];
                    }
                    if(n > max)
                    {
                        max = n;
                        result[0] = i;
                        result[1] = j;
                    }
                }
            }
            Console.WriteLine(max);
            Console.WriteLine(result[0] + " " + result[1]);
            Console.ReadKey();
        }
    }
}
