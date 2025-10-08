using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace _01_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入n：");
            int n = Convert.ToInt32(Console.ReadLine());
            List<int> result = new List<int>();
            for(int i = 0; i < n; i++)
            {
                string input = Console.ReadLine();
                int sum = 0;
                int num = 0;
                foreach(char c in input)
                {
                    if(c == 'O')
                    {
                        num++;
                    }
                    else
                    {
                        for (int j = num; j > 0; j--)
                            sum += j;
                        num = 0;
                    }
                }
                for (int j = num; j > 0; j--)
                    sum += j;
                result.Add(sum);
            }
            foreach(int i in result)
            {
                Console.WriteLine(i);
            }
            Console.ReadKey();
        }
    }
}
