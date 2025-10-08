using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q5
{
    class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                string input = Console.ReadLine();
                var split = input.Split(' ').Select(x => Convert.ToInt32(x)).ToList();
                double priceSum = 0d;
                int levelSum = split.Select((x, index) => GetLevel(x, index)).Sum();
                split = split.Select(x => x * 5).ToList();
                switch(levelSum)
                {
                    case 2:
                        priceSum = split.Average() * 0.6d;
                        break;
                    case 3:
                        priceSum = split.Average() * 0.8d;
                        break;
                    case 6:
                        priceSum = split.Average() * 1.4d;
                        break;
                    case 5:
                        priceSum = split.Average() * 1.2d;
                        break;
                    default:
                        priceSum = split.Average();
                        break;
                }
                Console.WriteLine(priceSum);
            }
        }

        static int GetLevel(int input, int type)
        {
            int level = 0;
            if (type == 0) //water
            {
                if (input < 50)
                {
                    level = 1;
                } else if (input <= 100)
                {
                    level = 2;
                } else
                {
                    level = 3;
                }
            } else // ele
            {
                if (input < 100)
                {
                    level = 1;
                } else if (input <= 200)
                {
                    level = 2;
                } else
                {
                    level = 3;
                }
            }
            return level;
        }
    }
}
