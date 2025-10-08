using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("N：");
            int N = Convert.ToInt32(Console.ReadLine());
            List<int> lists = new List<int>();
            for (int i = 1; i <= N; i++)
                lists.Add(i);
            for(int i = 1; i <= N; i++)
            {
                int last = 0;
                int n = 0;
                while(lists.Count > 0)
                {
                    last = lists[n];
                    lists.RemoveAt(n);
                    if(lists.Count > 0)
                        n = (n + i - 1) % lists.Count;
                }
                if(last == 13)
                    Console.WriteLine("M = " + i);
                else
                    for (int j = 1; j <= N; j++)
                        lists.Add(j);
            }
            Console.ReadKey();
        }
    }
}
