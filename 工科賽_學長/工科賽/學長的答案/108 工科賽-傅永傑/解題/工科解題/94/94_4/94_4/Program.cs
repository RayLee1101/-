using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _94_4
{
    class Program
    {
        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader("test1.txt");
            StreamWriter sw = new StreamWriter("out.txt");
            string row = "";
            while((row = sr.ReadLine()) != null)
            {
                string[] data = row.Split(' ');
                double sample = double.Parse(data[1].Split('/')[0]) / double.Parse(data[1].Split('/')[1]);
                double ans = Math.Round(double.Parse(data[0]) * sample / double.Parse(data[2]));
                sw.WriteLine(ans);
            }
            sw.WriteLine();
            sw.Close();
        }
    }
}
