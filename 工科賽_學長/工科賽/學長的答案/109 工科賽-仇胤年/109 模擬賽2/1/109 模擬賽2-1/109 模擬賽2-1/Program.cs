using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _109_模擬賽2_1
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("請輸入目標樓層：");
                string input = Console.ReadLine();
                if (input == "exit")
                {
                    break;
                }
                Console.WriteLine();
                int f = Convert.ToInt32(input);
                List<int> ans = new List<int>();
                ans.Add(f);
                while (true)
                {
                    int s = ans.Count();
                    int z = 0;
                    for (int i=0;i<s;i++)
                    {
                        int a = ans[i];
                        if (a > 0)
                        {
                            ans[i]--;
                            if (a >= 2)
                            {
                                ans.Add(a-2);
                            }
                        }
                        else
                        {
                            z++;
                        }
                    }
                    if (z == ans.Count())
                    {
                        break;
                    }
                }
                Console.WriteLine("\n共有 "+ans.Count()+" 種方式\n\n");
            }
        }
    }
}
