using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入密碼:");
            string password = Console.ReadLine();
            char[] chars = new char[] { '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '_', '+', '-', '=' };
            int[] ps_num = new int[4];
            foreach(char p in password)
            {
                int num = Convert.ToInt32(p);
                if(num >= 48 && num < 58)
                {
                    ps_num[0]++;
                }
                if(num >= 65 && num <= 90)
                {
                    ps_num[1]++;
                }
                if (num >= 97 && num <= 122)
                {
                    ps_num[2]++;
                }
                if(chars.Contains(p))
                {
                    ps_num[3]++;
                }
            }
            int n = 0;
            foreach(int i  in ps_num)
            {
                if(i != 0)
                {
                    n++;
                }
            }
            Console.WriteLine("\n密碼長度：" + password.Length);
            Console.WriteLine("大寫英文字母長度：" + ps_num[1]);
            Console.WriteLine("小寫英文字母長度：" + ps_num[2]);
            Console.WriteLine("數字長度：" + ps_num[0]);
            Console.WriteLine("符號長度：" + ps_num[3]);
            Console.WriteLine((n > 0)?"符合密碼規則": "不符密碼規則");
            Console.ReadKey();
        }
    }
}
