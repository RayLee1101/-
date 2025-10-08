using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _95_6
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                string data = Console.ReadLine();
                Dictionary<string, int> ans = new Dictionary<string, int>();
                for (int i = 0; i < data.Length; i++)
                {
                    if (!ans.ContainsKey(data[i].ToString()))
                        ans.Add(data[i].ToString(), 1);
                    else
                        ans[data[i].ToString()] += 1;
                }
                ans = ans.OrderByDescending(x => x.Value).ToDictionary(keyvalue => keyvalue.Key, keyvalue => keyvalue.Value);
                Console.Write("輸出：");
                foreach(KeyValuePair<string, int> k in ans)
                {
                    Console.Write("\"" + k.Key + "\"=" + k.Value + ";");
                }
                Console.WriteLine();
            }
        }
    }
}
