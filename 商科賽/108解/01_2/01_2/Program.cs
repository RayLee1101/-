using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace _01_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            List<int> result = new List<int>();
            for(int i = 0; i < n; i++)
            {
                string data = Console.ReadLine();
                int sum = 0;
                int last = 0;
                int two_last = 0;
                bool down = false;
                for (int j = data.Length - 1; j > 0; j--)
                {

                    int add = 0;
                    string s = Convert.ToString(data[j]);
                    if (s == "/")
                    {
                        add = 10 + Math.Min(10, last);
                    }
                    else if (s == "X")
                        add = 10 + Math.Min(10, last + two_last);
                    else
                        add = Convert.ToInt32(s);
                    two_last = last;
                    last = add;
                    if (down)
                        sum += add;
                    if (s == "/")
                        down = false;
                    else
                        down = true;
                }
                result.Add(sum);
            }
            foreach(int i in result)
                Console.WriteLine(i);
            Console.ReadLine();
        }
    }
}
