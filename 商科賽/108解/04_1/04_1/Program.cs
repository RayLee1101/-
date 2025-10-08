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
            List<bool> list = new List<bool>();
            for(int i = 0; i < number; i++)
            {
                bool res = true;
                int length = Convert.ToInt32(Console.ReadLine());
                int[] data = new int[length];
                int n = Convert.ToInt32(Console.ReadLine());
                for(int j = 0; j < n; j++)
                {
                    int[] d = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
                    if (data[d[0]] == 0 && data[d[1]] == 0)
                    {
                        data[d[0]] = 1;
                        data[d[1]] = 2;
                    }
                    else if (data[d[0]] == 0) data[d[0]] = (data[d[1]] == 2) ?1:2;
                    else if (data[d[1]] == 0) data[d[1]] = (data[d[0]] == 2) ?1:2;
                    else if (data[d[1]] == data[d[0]]) res = false;
                }
                list.Add(res);
            }
            foreach (bool b in list)
                Console.WriteLine((b)?"T":"F");
            Console.ReadLine();

        }
    }
}
