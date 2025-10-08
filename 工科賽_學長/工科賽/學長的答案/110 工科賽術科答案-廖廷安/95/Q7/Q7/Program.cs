using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace Q7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("輸入電阻值R，單位為歐姆 =");
            double r = Convert.ToDouble(Console.ReadLine());
            Console.Write("輸入電容值C，單位為法拉=");
            double c = Convert.ToDouble(Console.ReadLine());
            Console.Write("輸入頻率值f，單位為赫茲 =");
            double f = Convert.ToDouble(Console.ReadLine());

            Complex complex = new Complex(1, 2d * Math.PI * f * r * c);
            double z = 20d * Math.Log10(Math.Abs(1d / complex.Magnitude));
            Console.WriteLine($"濾波器大小Z = {Math.Round(z, 3)}dB");
            Console.WriteLine($"濾波器的相位θ = {Math.Round(complex.Phase * 180d / Math.PI, 3) * -1d}");
            Console.ReadLine();
        }
    }
}
