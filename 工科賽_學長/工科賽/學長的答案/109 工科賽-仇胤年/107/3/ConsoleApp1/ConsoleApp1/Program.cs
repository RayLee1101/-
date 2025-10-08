using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入密碼：");
            string pw = Console.ReadLine();
            Console.WriteLine();
            Console.WriteLine();
            bool can = true;
            int l = pw.Length;
            if (l < 8 || l > 128)
            {
                can = false;
            }
            int up = 0;
            int low = 0;
            int n = 0;
            int f = 0;
            for (int i=0;i<=l-1;i++)
            {
                if (pw[i] >= 'A' && pw[i] <= 'Z')
                {
                    up++;
                }else if(pw[i] >= 'a' && pw[i] <= 'z')
                {
                    low++;
                }else if(pw[i] >='0' && pw[i] <= '9')
                {
                    n++;
                }else if (pw[i] == '!' || pw[i] == '@' || pw[i] == '#' || pw[i] == '$' || pw[i] == '%' || pw[i] == '^' || pw[i] == '&' || pw[i] == '*' || pw[i] == '(' || pw[i] == ')' || pw[i] == '-' || pw[i] == '+' || pw[i] == '_' || pw[i] == '=')
                {
                    f++;
                }
                else
                {
                    can = false;
                }
            }
            int type = 0;
            if (up != 0)
            {
                type++;
            }
            if (low != 0)
            {
                type++;
            }
            if(n != 0)
            {
                type++;
            }
            if (f != 0)
            {
                type++;
            }
            if (type < 3)
            {
                can = false;
            }

            Console.WriteLine($"密碼長度：{l}");
            Console.WriteLine($"大寫英文字母長度：{up}");
            Console.WriteLine($"小寫英文字母長度：{low}");
            Console.WriteLine($"數字長度：{n}");
            Console.WriteLine($"符號長度：{f}");
            if (can)
            {
                Console.WriteLine("符合密碼規則");
            }
            else
            {
                Console.WriteLine("不符密碼規則");
            }
            Console.Read();

        }
    }
}
