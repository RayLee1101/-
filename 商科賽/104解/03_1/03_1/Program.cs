using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            List<int> result = new List<int>();
            for(int i = 0; i < number; i++)
            {
                int num = Convert.ToInt32(Console.ReadLine());
                string str = Convert.ToString(num,2);
                result.Add(str.Count(c => c == '1'));
            }
            foreach(int i in result)Console.WriteLine(i);
            Console.ReadKey();
        }
    }
}
