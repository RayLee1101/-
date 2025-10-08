using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] a = new int[2, 2] { { 1, 1 }, { 1, 0 } };
            int[,] b = new int[2, 2] { { 1, 1 }, { 1, 0 } };
            int[,] c = new int[2, 2] { { 1, 1 }, { 1, 0 } };
            string input = Console.ReadLine();
            int num = Convert.ToInt32(input);
            for (int l = 1; l < num; l++)
            {
                for (int i = 0; i < 2; i++)
                {
                    for (int j = 0; j < 2; j++)
                    {
                        c[i, j] = 0;
                        for (int k = 0; k < 2; k++)
                        {
                            c[i, j] += a[i, k] * b[k, j];
                        }
                    }
                }
                for (int i = 0; i < 2; i++)
                {
                    for (int j = 0; j < 2; j++)
                    {
                        a[i, j] = c[i, j];
                    }
                }
            }
            for (int i = 0; i < 2; i++)
            {
                string result = "";
                for (int j = 0; j < 2; j++)
                {
                    result = result + c[i, j] + " ";
                }
                Console.WriteLine(result);
            }
            Console.Read();
        }
    }
}
