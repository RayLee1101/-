using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            while(input != null)
            {
                int n = Convert.ToInt32(input);
                List<List<int>> data = new List<List<int>>();
                data.Add(new List<int>() { 1 });
                for (int i = 1; i < n; i++)
                {
                    int[] ints = new int[i + 1];
                    ints[0] = 1;
                    ints[i] = 1;
                    for (int j = 1; j < i; j++)
                    {
                        ints[j] = data[i - 1][j] + data[i - 1][j - 1];
                    }
                    data.Add(ints.ToList());
                }
                string[] ans = new string[data.Count];
                for (int i = 0; i < data.Count; i++)
                {
                    ans[i] = "[" + string.Join(",", data[i]) + "]";
                }
                Console.WriteLine("[" + string.Join(",", ans) + "]");
                input = Console.ReadLine();
            }
        }
    }
}
