using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 密碼規則檢查程式
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("請輸入密碼：");
                var input = Console.ReadLine();
                Console.WriteLine();

                Console.WriteLine($"密碼長度: {input.Length}");
                Console.WriteLine($"大寫英文字母長度: {input.ToList().Count(x => char.IsUpper(x))}");
                Console.WriteLine($"小寫英文字母長度: {input.ToList().Count(x => char.IsLower(x))}");
                Console.WriteLine($"數字長度: {input.ToList().Count(x => char.IsNumber(x))}");
                Console.WriteLine($"符號長度: {input.ToList().Count(x => char.IsSymbol(x))}");
                Console.WriteLine(isCorrect(input) ? "符合密碼規則" : "不符合密碼規則");
                Console.WriteLine();
            }
        }

        private static bool isCorrect(string input)
        {
            if(input.Length < 8 || input.Length > 128)
            {
                return false;
            }
            var countList = new List<int>();

            countList.Add(input.ToList().Count(x => char.IsUpper(x)));
            countList.Add(input.ToList().Count(x => char.IsLower(x)));
            countList.Add(input.ToList().Count(x => char.IsNumber(x)));
            countList.Add(input.ToList().Count(x => char.IsSymbol(x)));

            if(countList.Count(x=> x == 0) > 1)
            {
                return false;
            }

            return true;
            
        }
    }

    static class Extension
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }
    }
}
