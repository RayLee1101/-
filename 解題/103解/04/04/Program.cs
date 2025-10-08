using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("請選擇操作項目：");
                Console.WriteLine("         <1>批次輸入：");
                Console.WriteLine("         <2>選手查詢：");
                Console.WriteLine("         <3>刪除：");
                Console.WriteLine("         <4>逐筆輸入：");
                Console.WriteLine("         <5>顯示所有資料：");
                Console.Write("請選擇：");
                int mode = Convert.ToInt32(Console.Read());

            }
        }
    }
}
