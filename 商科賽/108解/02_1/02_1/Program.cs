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
            int number = Convert.ToInt32(Console.ReadLine());
            List<int> result = new List<int>();
            for(int i = 0; i < number; i++)
            {
                int sum = 0;
                int[] data = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
                for(int j = data[0]; j <= data[1]; j++)
                {
                    if (Convert.ToString(j).IndexOf(Convert.ToString(data[2])) != -1)
                        sum++;
                }
                result.Add(sum);
            }
            foreach(int i in result)
            {
                Console.WriteLine(i);
            }
            Console.ReadLine();
        }
    }
}
