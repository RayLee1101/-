using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            List<string> result = new List<string>();
            for(int i = 0; i < number; i++)
            {
                string str = "";
                string input = Console.ReadLine();
                foreach(char c in input)
                {
                    int v = Convert.ToInt32(Convert.ToString(c), 16);
                    str += Convert.ToString(v, 2).PadLeft(4, '0');
                }
                    
                int m = str.Length;
                int r = 1;
                while (Math.Pow(2, r) < m + r + 1)
                    r++;
                int n = m + r;
                
                List<string> list = new List<string>();
                int num = 0;

                for(int j = 1; j <= n; j++)
                {
                    if (!IsPowerOfTwo(j))
                    {
                        if (str[num] == '1')
                        {
                            list.Add(Convert.ToString(j, 2).PadLeft(r, '0'));
                        }
                        num++;
                    }
                }
                int output = Convert.ToInt32(list[0], 2);
                for(int j = 1; j < list.Count; j++)
                {
                    output ^= Convert.ToInt32(list[j], 2);
                }
                char[] output2 = Convert.ToString(output, 2).PadLeft(r, '0').ToCharArray();
                result.Add(string.Join("", output2.Reverse()));
            }
            foreach(string str in result)
            {
                Console.WriteLine(str);
            }
            Console.ReadKey();
        }
        public static bool IsPowerOfTwo(int n)
        {
            if (n <= 0) return false;
            double logValue = Math.Log(n, 2);
            return logValue % 1 == 0;
        }
    }
}
