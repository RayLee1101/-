using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 所有排列組合
{
    internal class Program
    {
        static void Main(string[] args)
        {
            foreach(string str in fun("1234"))
                Console.WriteLine(str);
            Console.ReadKey();
        }
        public static List<string> fun(string str)
        {
            List<string> result = new List<string>();
            if (str.Length == 1)
                result.Add(str);
            else
            {
                foreach (char c in str)
                {
                    string s = new string(str.Where(x => x != c).ToArray());
                    foreach (string s2 in fun(s))
                        result.Add($"{c}{s2}");
                }
            }
            return result;
        }
    }
}
