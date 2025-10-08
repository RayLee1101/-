using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _93_2
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] data = Console.ReadLine().Split(' ');
            double W = double.Parse(data[0]);
            double R = double.Parse(data[1]);
            double C = double.Parse(data[2].Replace("p", ""));
            double T = 0;
            if(W == 0)
            {
                T = (350 + R) * (0.2 + C);
            }
            else
            {
                T = (350 + ((double)R / 2)) * ((C / 2) + W * 0.04) + 350 + ((350 / W) + ((double)R / 2)) * ((C / 2) + 0.2);
            }
            Console.WriteLine(T.ToString() + "ps");
            Console.ReadKey();
        }
    }
}
