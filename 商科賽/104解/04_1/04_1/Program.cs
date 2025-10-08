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
            int number = Convert.ToInt32(Console.ReadLine());
            List<string> result = new List<string>();
            for(int i = 0; i < number; i++)
            {
                int num = Convert.ToInt32(Console.ReadLine());
                int[] val = Console.ReadLine().Split(',').Select(x => int.Parse(x)).ToArray();
                Tree tree = new Tree(val[0]);
                for(int j = 1; j < num; j++)
                    tree.Add_Item(val[j]);
                result.Add(string.Join(",",tree.search()));
            }
            foreach (string item in result) Console.WriteLine(item);
            Console.ReadKey();
        }
    }
}
