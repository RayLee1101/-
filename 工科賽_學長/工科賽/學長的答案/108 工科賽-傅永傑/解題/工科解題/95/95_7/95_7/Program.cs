using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace _95_7
{
    class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                double[] data = Console.ReadLine().Split(' ').Select(x => double.Parse(x)).ToArray();
                Complex c = new Complex(1, 2 * Math.PI * data[2] * data[0] * data[1]);
                double z = 20 * Math.Log10(Math.Abs(1 / c.Magnitude));
                Console.WriteLine("Z=" + Math.Round(z, 3).ToString("0.000") + "dB θ=" + Math.Round(-c.Phase * 180 / Math.PI, 3).ToString("0.000"));
            }
        }
    }
}
