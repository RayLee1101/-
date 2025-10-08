using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace _01_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string search = Console.ReadLine();
            List<string> content = new List<string>();
            do
            {
                string input = Console.ReadLine();
                if (input != "EOF")
                {
                    string[] a = input.Split(new char[] { ',', ' ', '.' });
                    foreach (string str in a)
                    {
                        if(str!="")
                            content.Add(str);
                    }
                }
                else
                    break;
            } while (true);
            int sum = 0;
            foreach (string str in content)
            {
                if (str == search)
                    sum++;
            }
            Console.WriteLine(sum + "," + content.Count());
            Console.ReadKey();
        }
    }
}
