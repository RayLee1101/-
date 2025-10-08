using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base32編碼程式
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入：");
            string data = Console.ReadLine();
            string text = "";
            for (int i = 0; i < data.Length; i++)
            {
                text += Convert.ToString(data[i], 2).PadLeft(8, '0');
            }
            int length = text.Length + (5 - (text.Length % 5 == 0 ? 5 : text.Length % 5));
            text = text.PadRight(length, '0');
            string need = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
            string ans = "";
            for (int i = 0; i < length / 5; i++)
            {
                ans += need[Convert.ToInt32(text.Substring(i * 5, 5), 2)].ToString();
            }
            Console.WriteLine(ans);
            Console.ReadKey();
        }
    }
}
