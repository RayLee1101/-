using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Open
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            StreamReader sr = new StreamReader(input);
            string output = sr.ReadToEnd();
            Console.WriteLine(output);  
                Console.ReadKey();
        }
    }
}
