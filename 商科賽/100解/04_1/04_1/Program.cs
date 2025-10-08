using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> ints = new List<int>() { 50, 20, 10, 5, 1};
            int[] res = new int[ints.Count];
            int number = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < number; i++)
            {
                int num = 100 - Convert.ToInt32(Console.ReadLine());
                for(int j = 0; j < ints.Count; j++)
                {
                    res[j] += num / ints[j];
                    num %= ints[j];
                }
            }
            Console.WriteLine($"50,{res[0]} 20,{res[1]} 10,{res[2]} 5,{res[3]} 1,{res[4]}");
            Console.ReadKey();
        }
    }
}
