using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace O
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            for(int i = 0; i < number; i++)
            {
                int[] size = Console.ReadLine().Split(',').Select(x => int.Parse(x)).ToArray();
                List<List<int>> data = new List<List<int>>();
                int last_int = 0;
                int sum = 0;
                for(int j = 0; j < size[0]; j++)
                {
                    string input = Console.ReadLine();
                    int num = input.Count(c => c == '1');
                    if (num > 0)
                    {
                        sum += last_int * num;
                        last_int = num;
                    }
                }
                Console.WriteLine(sum.ToString());
            }
            Console.ReadKey();
        }
    }
}
