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
            while (true)
            {
                string input = Console.ReadLine();
                input = input.Replace("p", "");
                var split = input.Split(' ').Select(x => Convert.ToDouble(x)).ToList();
                double w = split[0];
                double r = split[1];
                double c = split[2];

                if (w < 0 || r < 200 || c < 0.4)
                {
                    Console.WriteLine("數值輸入錯誤，請重新輸入");
                    continue;
                }

                double Ro = 350, Cl = 0.2, Tb = 350, Rb = 350, Cb = 0.04;
                double Td = 0;
                if (w == 0)
                {
                    Td = (Ro + r) * (c + Cl);
                } else
                {
                    Td = (Ro + r / 2d) * (c / 2d + w * Cb) + Tb + (Rb / w + r / 2d) * (c / 2d + Cl);
                }
                Console.WriteLine(Td.ToString() + "ps");
            }
        }
    }
}
