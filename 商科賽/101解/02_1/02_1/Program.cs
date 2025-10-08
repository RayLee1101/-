using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numbers = Convert.ToInt32(Console.ReadLine());
            List<int> result = new List<int>();
            for (int i = 0; i < numbers; i++)
            {
                int number = Convert.ToInt32(Console.ReadLine());
                List<int> list = new List<int>();
                for(int j = 0; j < number; j++)
                    list.Add(0);
                for(int j = 0; j < number - 1; j++)
                {
                    int[] input = Console.ReadLine().Split(',').Select(x => int.Parse(x)).ToArray();
                    if(list[input[0]] + 1 > list[input[1]])
                        list[input[1]] = list[input[0]] + 1;
                    else
                        list[input[0]] = list[input[1]] - 1;
                }
                list.Sort();
                result.Add(list[list.Count - 1] - list[0] + 1);
                Console.ReadLine();
            }
            foreach(int i in result) Console.WriteLine(i);
            Console.ReadLine();
        }
    }
}
