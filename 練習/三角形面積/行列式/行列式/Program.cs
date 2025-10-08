using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 行列式
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x1 = 0, y1 = 0, x2 = 2, y2 = 2, x3 = 3, y3 = 1;
            int[][] ints = new int[3][]
            {
                new int[]{ x1, y1, 1 },
                new int[]{ x2, y2, 1 },
                new int[]{ x3, y3, 1 }
            };
            //int res = x1 * y2 * 1 + x2 * y3 * 1 + x3 * y1 * 1 - (x1 * y3 * 1 + x2 * y1 * 1 + x3 * y2 * 1); 
            int res = 0;
            for(int i = 0; i < 3; i++)
            {
                res += ints[0][i] * ints[1][(i + 1) % 3] * ints[2][(i + 2) % 3];
                res -= ints[0][i] * ints[1][Math.Abs(i - 1) % 3] * ints[2][Math.Abs(i - 2) % 3];
            }
            Console.WriteLine(Math.Abs(res/2));
            Console.ReadLine();
        }
    }
}
