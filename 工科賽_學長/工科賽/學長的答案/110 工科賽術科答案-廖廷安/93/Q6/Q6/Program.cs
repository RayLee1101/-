using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q6
{
    class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                Console.Write("1.基數：");
                int baseNum = Convert.ToInt16(Console.ReadLine());
                Console.Write("2.數值：");
                string input = Console.ReadLine();
                string first = input;
                string last = "";
                if (input.IndexOf(".") != -1)
                {
                    first = input.Split('.').First();
                    last = input.Split('.').Last();
                }

                double num = 0;
                try
                {
                    num = Convert.ToInt32(first, baseNum);
                }
                catch (Exception)
                {
                    Console.WriteLine("數值輸入錯誤");
                    continue;
                }

                if (last != "")
                {
                    double lastNum = 0;
                    for (int i = 0; i < last.Length; i++)
                    {
                        if (last.Substring(i, 1) == "1")
                        {
                            lastNum += Math.Pow(2, i - 1);
                        }
                    }
                    num += lastNum;
                }
                Console.WriteLine(num);
            }
        }
    }
}
