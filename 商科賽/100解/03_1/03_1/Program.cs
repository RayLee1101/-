using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string value = "ABCDEFGHJKLMNPQRSTUVXYWZIO";
            int number = Convert.ToInt32(Console.ReadLine());
            List<string> result = new List<string>();
            for(int i = 0; i < number; i++)
            {
                List<string> list = new List<string>();
                string input = Console.ReadLine();
                int num = Convert.ToInt32(Convert.ToString(input[8]));
                for(int j = 7; j >= 0; j--)
                    num += Convert.ToInt32(Convert.ToString(input[j])) * (8 - j);
                for(int j = 10; j < 36; j++)
                {
                    int n = j / 10 + j % 10 * 9;
                    if ((n + num) % 10 == 0)
                        list.Add(Convert.ToString(value[j - 10]));
                }
                list.Sort();
                result.Add(string.Join("",list));
            }
            foreach(string res in result)
                Console.WriteLine(res);
            Console.ReadKey();
        }
    }
}
