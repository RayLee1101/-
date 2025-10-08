using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入10位元的key：");
            string input = Console.ReadLine();
            string print = "\n輸入 key：";
            foreach (char i in input)
            {
                print = print + " " + i;
            }
            Console.WriteLine(print + " = 0x" + string.Format("{0:x}", Convert.ToInt32(input, 2)));
            char[] step1 = new char[] { input[2], input[4], input[1], input[6], input[3], input[9], input[0], input[8], input[7], input[5] };
            print = "重排列10：";
            foreach (char i in step1)
            {
                print = print + " " + i;
            }
            Console.WriteLine(print + " = 0x" + string.Format("{0:x}", Convert.ToInt32(new string(step1), 2)));
            char[] step2 = new char[] { step1[1], step1[2], step1[3], step1[4], step1[0], step1[6], step1[7], step1[8], step1[9], step1[5] };
            print = "左旋轉1 ：";
            foreach (char i in step2)
            {
                print = print + " " + i;
            }
            Console.WriteLine(print + " = 0x" + string.Format("{0:x}", Convert.ToInt32(new string(step2), 2)));
            char[] key1 = new char[] { step2[5], step2[2], step2[6], step2[3], step2[7], step2[4], step2[9], step2[8] };
            print = "Key1輸出：";
            foreach (char i in key1)
            {
                print = print + " " + i;
            }
            Console.WriteLine(print + "    " + " = 0x" + string.Format("{0:x}", Convert.ToInt32(new string(key1), 2)));
            char[] step3 = new char[] { step2[2], step2[3], step2[4], step2[0], step2[1], step2[7], step2[8], step2[9], step2[5], step2[6] };
            print = "左旋轉2 ：";
            foreach (char i in step3)
            {
                print = print + " " + i;
            }
            Console.WriteLine(print + " = 0x" + string.Format("{0:x}", Convert.ToInt32(new string(step3), 2)));
            char[] key2 = new char[] { step3[5], step3[2], step3[6], step3[3], step3[7], step3[4], step3[9], step3[8] };
            print = "Key2輸出：";
            foreach (char i in key2)
            {
                print = print + " " + i;
            }
            Console.WriteLine(print + "    " + " = 0x"  +  string.Format("{0:x}", Convert.ToInt32(new string(key2), 2)));
            Console.Read();
        }
    }
}
