using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> dic = new Dictionary<string, int>();
            while (true)
            {
                string input = Console.ReadLine();
                if (input == "EOF")
                    break;
                if (input != "")
                {
                    foreach (string str in (input).ToLower().Split(' '))
                    {
                        if (dic.ContainsKey(str))
                            dic[str] += 1;
                        else
                            dic.Add(str, 1);
                    }
                }
            }
            List<int> list = new List<int>();
            foreach (var item in dic)
                list.Add(item.Value);
            list.Sort();
            Console.WriteLine(list[list.Count - 1] + "," + list[list.Count - 2] + "," + list[list.Count - 3]);
            Console.ReadKey();
        }
    }
}
