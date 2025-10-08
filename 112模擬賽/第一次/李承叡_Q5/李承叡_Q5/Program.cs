using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 李承叡_Q5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input：");
            int num = Convert.ToInt32(Console.ReadLine());
            int[] ints = new int[] { 1000,900,500,400,100,90,50,40,10,9,5,4,1 };
            string[] strings = new string[] { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };
            List<string> result = new List<string>();
            for(int i = 0; i < 13; i++)
            {
                if(num / ints[i] != 0)
                {
                    int length = num / ints[i];
                    for(int j = 0; j < length; j++)
                    {
                        result.Add(strings[i]);
                    }
                    num %= ints[i];
                }
            }
            Console.WriteLine("Output：");
            foreach(string s in result) Console.Write(s);
            Console.ReadKey();
        }
    }
}
