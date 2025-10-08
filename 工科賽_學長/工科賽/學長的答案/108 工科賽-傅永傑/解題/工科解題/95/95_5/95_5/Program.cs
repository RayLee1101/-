using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _95_5
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                int[] data = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
                int[] level = new int[] { 0, 0 };
                if (data[0] < 50)
                    level[0] = 1;
                else if (data[0] >= 50 && data[0] <= 100)
                    level[0] = 2;
                else
                    level[0] = 3;
                if (data[1] < 100)
                    level[1] = 1;
                else if (data[1] >= 100 && data[1] <= 200)
                    level[1] = 2;
                else
                    level[1] = 3;
                double degree = 0;
                if (level[0] == 1 && level[1] == 1)
                {
                    degree = (data.Average() * 5) * 0.6;
                }
                else if (level.Min() == 1 && level.Max() == 2)
                {
                    degree = (data.Average() * 5) * 0.8;
                }
                else if (level.Min() == 2 && level.Max() == 3)
                {
                    degree = (data.Average() * 5) * 1.2;
                }
                else if (level[0] == 3 && level[1] == 3)
                {
                    degree = (data.Average() * 5) * 1.4;
                }
                else
                {
                    degree = (data.Average() * 5);
                }
                Console.WriteLine(degree.ToString());
            }
        }
    }
}
