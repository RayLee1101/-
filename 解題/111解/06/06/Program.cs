using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _06
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string[] input = Console.ReadLine().Split(' ');
            List<string> output = new List<string>();
            foreach (string line in input)
            {
                List<string> list = new List<string>();
                int num = Convert.ToInt32(line);
                for(int i = 2; i <= num; i++)
                {
                    int n = 0;
                    while(num % i == 0)
                    {
                        n++;
                        num = num / i;
                    }
                    if (n == 1)
                    {
                        list.Add("" + i);
                    }
                    if(n > 1)
                    {
                        list.Add(i + "^" + n);
                    }
                }
                output.Add(string.Join("*", list));
            }
            int val1 = Convert.ToInt32(input[0]);
            int val2 = Convert.ToInt32(input[1]);
            int max = 1;
            for (int i = 1; i <= val1; i++)
            {
                if(val1 % i == 0 && val2 % i == 0)
                {
                    max = i;
                }
            }
            output.Add("" + max);
            bool state = true;
            for(int i = 2; i < max; i++)
            {
                if(max % 2 == 0)
                {
                    state = false;
                }
            }
            if (state)
            {
                output.Add("Y");
            }
            else
            {
                output.Add("N");
            }
            Console.Write(string.Join(",", output));
            Console.Read();
        }
    }
}
