using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _93_6
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("請輸入基底跟數值(基底 數值):");
                string[] data = Console.ReadLine().Split(' ');
                Console.WriteLine(Convert.ToInt32(data[1], int.Parse(data[0])).ToString());
            }
        }
    }
}
