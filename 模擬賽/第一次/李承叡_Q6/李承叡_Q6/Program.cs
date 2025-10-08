using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 李承叡_Q6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input：");
            string color = Console.ReadLine();
            List<double> ints = new List<double>();
            foreach (string s in Console.ReadLine().Split(' '))
            {
                ints.Add(double.Parse(s));
            }
            if(color == "RGB")
            {
                double r = ints[0] / (ints[0] + ints[1] + ints[2]);
                double g = ints[1] / (ints[0] + ints[1] + ints[2]);
                double b = ints[2] / (ints[0] + ints[1] + ints[2]);
                double h = 0;
                if (b > g)
                    h = 2 * Math.PI - Math.Acos((0.5 * ((r - g) + (r - b))) / Math.Pow((Math.Pow((r - g), 2) + (r - b) * (g - b)), 0.5));
                else
                    h = Math.Acos((0.5 * ((r - g) + (r - b))) / Math.Pow(Math.Pow((r - g), 2) + (r - b) * (g - b), 0.5));

                double s = 1 - 3 * Math.Min(r, Math.Min(g, b));
                double i = (r + g + b) / (3 * 255);
                double H = h * (180 / Math.PI);
                double S = s * 255;
                double I = i * 255;
                Console.WriteLine($"Output\n{H} {s} {I.ToString("0.000")}");
            }
            else
            {
                double h = ints[0] * Math.PI / 180;
                double s = ints[1];
                double i = ints[2] / 255;
                double x = i * (1 - s);
                double y = i * (1 + ( s * Math.Cos(h) ) / Math.Cos(Math.PI/(3 - h)) );
                double z = 3 * i - (x + y);
                double r = 0, g = 0, b = 0;
                if(h < 2 * Math.PI)
                {
                    b = x; r = y; g = z;
                }
                else if ((2 * Math.PI) / 3 <= h && h < (4 * Math.PI) / 3)
                {
                    h = h - (2 * Math.PI) / 3;
                    r = x;g = y; b = z;
                }
                else if ((4 * Math.PI) / 3 <= h && h < (2 * Math.PI))
                {
                    h = h - (4 * Math.PI) / 3;
                    g = x;b = y;r = z;
                }
                Console.WriteLine($"Output\n{r} {g} {b}");
            }
            Console.ReadKey();
        }
    }
}
