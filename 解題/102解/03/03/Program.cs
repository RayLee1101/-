using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Permissions;

namespace _03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("輸入檔案名稱：");
            string path = Console.ReadLine();
            string[] content = File.ReadAllLines(path);
            foreach (string s in content)
            {
                Console.Write(s);
            }
            Console.ReadKey();
        }
    }
}
