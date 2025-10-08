
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Write
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true) {
                string input = Console.ReadLine();
                if (input == "") break;
                StreamWriter sw = new StreamWriter("value.txt", false);
                sw.WriteLine(input);
                sw.Close();
            }
        }
    }
}
