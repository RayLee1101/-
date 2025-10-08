using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("請輸入連續數字：");
                string line = Console.ReadLine();
                string[] a = line.Split(',');
                List<int> data = new List<int>();
                foreach (string b in a)
                {
                    data.Add(Convert.ToInt32(b));
                }
                List<int> sum = new List<int>();
                for (int k = 0; k <= data.Count - 1; k++)
                {
                    for (int i = 1; i <= data.Count - k; i++)
                    {
                        int s = 0;
                        for (int j = k; j <= k + i-1; j++)
                        {
                            s += data[j];
                        }
                        sum.Add(s);
                    }
                }
                Console.WriteLine("最大連續子集合加總為 " + sum.Max()+"\n");
            }
            
        }

    }
}
