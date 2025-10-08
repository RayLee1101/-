using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Q3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入密碼：");
            string password = Console.ReadLine();
            Console.WriteLine();
            Console.WriteLine($"密碼長度：{password.Length}");
            List<int> match = new List<int>();
            match.Add(password.Length > 0 && password.Length <= 128 ? 1 : 0);
            match.Add(Regex.Matches(password, "[A-Z]").Count);
            match.Add(Regex.Matches(password, "[a-z]").Count);
            match.Add(Regex.Matches(password, "[0-9]").Count);
            match.Add(Regex.Matches(password, "[!@#$%^&*()-=_+]").Count);
            Console.WriteLine($"大寫英文字母長度：{Regex.Matches(password, "[A-Z]").Count}");
            Console.WriteLine($"小寫英文字母長度：{Regex.Matches(password, "[a-z]").Count}");
            Console.WriteLine($"數字長度：{Regex.Matches(password, "[0-9]").Count}");
            Console.WriteLine($"符號長度：{Regex.Matches(password, "[!@#$%^&*()\\-=_+]").Count}");
            Console.WriteLine(match.Any(x => x == 0) ? "不符密碼規則" : "符合密碼規則");
            Console.ReadLine();
        }
    }
}
