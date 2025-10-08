using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input1 = Console.ReadLine();
            string input2 = Console.ReadLine();
            while(input1 != null && input2 != null)
            {
                Stack<char> queue1 = new Stack<char>();
                Stack<char> queue2 = new Stack<char>();
                foreach (char c in input1)
                {
                    if (c == '#')
                        queue1.Pop();
                    else
                        queue1.Push(c);
                }
                foreach (char c in input2)
                {
                    if (c == '#')
                        queue2.Pop();
                    else
                        queue2.Push(c);
                }
                string str1 = string.Join("", queue1.ToArray());
                string str2 = string.Join("", queue2.ToArray());
                Console.WriteLine((str1 == str2) ? "true" : "false");
                input1 = Console.ReadLine();
                input2 = Console.ReadLine();
            }
        }
    }
}
