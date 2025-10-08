
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace A
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input_val = Console.ReadLine();
            while (input_val != null)
            {
                try
                {
                    int[] input = input_val.Replace("[", "").Replace("]", "").Split(',').Select(x => int.Parse(x)).ToArray();
                    bool ans = true;
                    string state = "";
                    for (int i = 0; i < input.Length - 1; i++)
                    {
                        if (input[i] > input[i + 1])
                        {
                            if (state == "" || state == "down")
                                state = "down";
                            else
                                ans = false;
                        }
                        if (input[i] < input[i + 1])
                        {
                            if (state == "" || state == "up")
                                state = "up";
                            else
                                ans = false;
                        }
                    }
                    Console.WriteLine((ans) ? "true" : "false");
                    input_val = Console.ReadLine();
                }
                catch (Exception ex)
                {
                    break;
                }
            }
        }
    }
}
