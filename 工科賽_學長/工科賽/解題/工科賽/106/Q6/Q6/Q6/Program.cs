using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q6
{
    class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                var num = Console.ReadLine().toInt();
                // A
                Console.WriteLine(getResult(num));

                // B
                var result = 0;
                getResult(num).ToString().ToList().ForEach(x=>
                {
                    result += x.ToString().toInt();
                });
                Console.WriteLine(result);

                // C
                Console.WriteLine(getCount(getResult(num)));
            }

        }

        public static int getCount(int target)
        {
            var count = 0;
            var divider = 2;
            while(target > 0)
            {
                if (target % divider == 0)
                {
                    count += 1;
                    target /= divider;
                    divider = 2;
                    continue;
                }

                divider += 1;
            }
            return count - 1;
        }

        public static int getResult(int target)
        {
            var result = 1;
            while (target > 0)
            {
                result *= target;
                target--;
            }

            return result;
        }
    }

    static class Extension
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }
    }
}