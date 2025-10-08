using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 李承叡_Q4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input：");
            int num = Convert.ToInt32(Console.ReadLine());
            List<string> list = new List<string>();
            int short_int = 10000000;
            for (int i = 0; i < num; i++)
            {
                string str = Console.ReadLine();
                if (str.Length < short_int)
                    short_int = str.Length;
                list.Add(str);
            }
            string result = "";
            for (int i = 0; i < short_int; i++)
            {
                char test = list[0][i];
                bool r = true;
                foreach (string str in list)
                {
                    if (str[i] != test)
                        r = false;
                }
                if (r)
                    result += test;
            }
            if(result=="")
                Console.WriteLine("沒有共同前綴");
            else
                Console.WriteLine(result);
            Console.ReadKey();
        }
    }
}
