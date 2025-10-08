using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _98_2
{
    class Program
    {
        static void Main(string[] args)
        {
            int count = 0;
            string last = "";
            string[] data = new string[11];
            data[0] = "1";
            for(int i = 1;i<= 10;i++)
            {
                for(int j = 0;j<data[i - 1].Length;j ++)
                {
                    if(last == "")
                    {
                        last = data[i - 1][j].ToString();
                        count = 1;
                    }
                    else
                    {
                        if(data[i - 1][j].ToString() == last)
                        {
                            count += 1;
                        }
                        else
                        {
                            data[i] += count.ToString() + last;
                            last = data[i - 1][j].ToString();
                            count = 1;
                        }
                    }
                }
                data[i] += count.ToString() + last;
                last = "";
            }

            while(true)
            {
                int a = Convert.ToInt32(Console.ReadLine());
                for(int i = 0;i <= a;i++)
                {
                    Console.WriteLine(data[i]);
                }
            }
        }
    }
}
