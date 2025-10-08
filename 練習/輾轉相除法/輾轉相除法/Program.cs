using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 輾轉相除法
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 1917, y = 1633;
            int num = 0;
            while(x != 0 && y != 0)
            {
                num = Math.Min(x, y);
                if(x > y)
                    x %= y;
                else
                    y %= x;
            }
            Console.Write(num);
            Console.ReadKey();
        }
    }
}
