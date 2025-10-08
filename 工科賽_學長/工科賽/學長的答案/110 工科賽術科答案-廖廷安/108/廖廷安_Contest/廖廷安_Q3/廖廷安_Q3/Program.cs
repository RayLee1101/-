using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 廖廷安_Q3
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Input: ");
                int h0 = 0xabcd,
                    h1 = 0xcdef,
                    h2 = 0x2266,
                    h3 = 0xceed,
                    h4 = 0xaccd;
                int[] word = new int[5];
                var inputArr = Console.ReadLine().Split(' ').Select(x => Convert.ToInt32(x, 16)).ToList();
                int[] hArr = { h0, h1, h2, h3, h4 };
                inputArr = inputArr.Select((x, i) => x - hArr[i]).ToList();
                hArr.Reverse();
                for (int i = 0; i < inputArr.Count; i++)
                {
                    int temp = inputArr[0]; //temp = a
                    inputArr[0] = inputArr[1]; //a = b
                    inputArr[1] = inputArr[2]; //b = c
                    inputArr[2] = inputArr[3]; //c = d
                    inputArr[3] = inputArr[4]; //d = e
                    inputArr[4] = hArr[i];
                    int f = inputArr[1] + inputArr[2];
                    int k = 0x5a82;
                    int w = temp - 4 * inputArr[0] - f - inputArr[4] - k;
                    word[i] = Convert.ToInt32((char)w + ' ');
                }
                word = word.Reverse().ToArray();
                string output = word.Aggregate("", (x, y) => x + ((char)y).ToString());
                Console.WriteLine(output);
            }
        }
    }
}
