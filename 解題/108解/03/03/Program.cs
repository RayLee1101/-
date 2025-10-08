using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var input = Console.ReadLine().Split(' ').Select(x => Convert.ToInt32(x, 16)).ToList();
            int h0 = 0xabcd, h1 = 0xcdef, h2 = 0x2266, h3 = 0xceed, h4 = 0xaccd;
            var hArr = new int[] { h0, h1, h2, h3, h4};
            input = input.Select((x, i) => x - hArr[i]).ToList();
            hArr.Reverse();
            int[] word = new int[5];
            for(int i = 0; i < 5; i++)
            {
                int temp = input[0];
                input[0] = input[1];
                input[1] = input[2];
                input[2] = input[3];
                input[3] = input[4];
                input[4] = hArr[i];
                int f = input[1] + input[2];
                int k = 0x5a82;
                word[i] = Convert.ToInt32((char)(temp - 4 * input[0] - input[4] - f - k) + ' ');
            }
            word = word.Reverse().ToArray();
            Console.WriteLine(word.Aggregate("",(x,y) => x + ((char)y).ToString() ));
            Console.ReadLine();
        }
    }
}
