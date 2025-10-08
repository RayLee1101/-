using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace _107_3
{
    class Program
    {
        static int[] r = new int[4];
        static void Main(string[] args)
        {
            Console.Write("請輸入密碼：");
            string password = Console.ReadLine();
            Console.WriteLine("密碼長度：" + password.Length);
            r[0] = Regex.Matches(password, "[a-z]").Count;
            r[1] = Regex.Matches(password, "[A-Z]").Count;
            r[2] = Regex.Matches(password, "[0-9]").Count;
            r[3] = Regex.Matches(password, "[!@#$%^&*()-_=]").Count;
            Console.WriteLine("大寫英文字母長度：" + r[0]);
            Console.WriteLine("小寫英文字母長度：" + r[1]);
            Console.WriteLine("數字長度：" + r[2]);
            Console.WriteLine("符號長度：" + r[3]);
            if (password.Length >= 8 && password.Length <= 128 && r.Count(x => x > 0) >= 3)
            {
                Console.WriteLine("符合密碼規則");
            }else
            {
                Console.WriteLine("不符密碼規則");
            }
            Console.ReadKey();
        }
    }
}
