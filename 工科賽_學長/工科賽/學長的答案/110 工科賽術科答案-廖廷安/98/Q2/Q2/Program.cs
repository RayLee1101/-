using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("N = ");
            int n = Convert.ToInt32(Console.ReadLine());
            string output = "1";
            Console.WriteLine(output);
            for (int i = 0; i < n; i++)
            {
                var split = output.ToCharArray().Select(x => x.ToString()).ToList();
                output = "";
                int counter = 0;
                for (int j = 0; j < split.Count; j+=0)
                {
                    string curr = split[j];
                    int k = 0;
                    while(k < split.Count && split[k] == curr)
                    {
                        k += 1;
                        counter += 1;
                    }
                    j += counter;
                    output += counter + curr;
                }
                Console.WriteLine(output);
            }
            Console.ReadLine();
        }
    }
}
