using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<bool> result = new List<bool>();
            for (int i = 0; i < 4; i++)
            {
                string[] str = Console.ReadLine().Split(new[] { "==" }, StringSplitOptions.None);
                DataTable dt = new DataTable();
                int n1 = (int)dt.Compute(str[0], "");
                int n2 = (int)dt.Compute(str[1], "");
                result.Add(n1 == n2);
            }
            foreach (bool b in result)
            {
                Console.WriteLine((b) ? "TRUE" : "FALSE");
            }
            Console.ReadKey();
        }
    }
}
