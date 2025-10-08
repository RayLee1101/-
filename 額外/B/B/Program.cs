using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input1 = Console.ReadLine();
            string input2 = Console.ReadLine();
            string input3 = Console.ReadLine();
            while (input1 != null && input2 != null && input3 != null )
            {
                bool state = true;
                List<char> queue1 = new List<char>();
                List<char> queue2 = new List<char>();
                foreach(char c in input1 )
                    queue1.Add(c);
                foreach (char c in input2)
                    queue2.Add(c);
                foreach(char c in input3)
                {
                    if (queue2.Count > 0 && queue1[0] == c)
                        queue2.RemoveAt(0);
                    else if (queue1.Count > 0 && queue2[0] == c)
                        queue1.RemoveAt(0);
                    else
                        state = false;
                }
                Console.WriteLine((state)? "true": "false");
                input1 = Console.ReadLine();
                input2 = Console.ReadLine();
                input3 = Console.ReadLine();
            }
        }
    }
}
