using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _104_3_1
{
    class Program
    {
        static void Main(string[] args)
        {
            StreamWriter sw = new StreamWriter("out.txt");
            for (int i = 1; i < 3; i++)
            {
                StreamReader sr = new StreamReader("in" + i.ToString() + ".txt");
                int n = int.Parse(sr.ReadLine());
                for (int j = 0; j < n; j++)
                {
                    sw.WriteLine(Convert.ToString(int.Parse(sr.ReadLine()), 2).Count(x => x == '1'));
                }
                sw.WriteLine();
            }
            sw.Close();
        }
    }
}
