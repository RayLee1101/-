using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 李承叡_Q5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                List<int> list = new List<int>();
                list.Add(1);
                list.Add(1);
                for(int i = 1; i <= 45; i++)
                    list.Add(list[i] + list[i - 1]);
                Console.WriteLine("Input：");
                int num = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Output：");
                Console.WriteLine(list[num].ToString());
            }
        }
    }
}
