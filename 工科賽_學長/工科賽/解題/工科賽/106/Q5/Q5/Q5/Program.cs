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
            var n = 10;
            while(true)
            {
                Console.WriteLine("日期系列:");
                var dayList = Console.ReadLine().Split(' ').Select(x=>x.toInt()).ToList();

                Console.WriteLine("價格系列:");
                var priceList = Console.ReadLine().Split(' ').Select(x => x.toDouble()).ToList();

                var predictPriceList = new List<double>();
                var bList = new List<double>();
                predictPriceList.Add(0);
                for (int i = 0; i < 9; i++)
                {
                    predictPriceList.Add(0);
                    bList.Add(0);
                }

                for (int i = n - 1; i < dayList.Count(); i++)
                {
                    var list1 = dayList.Skip(i - 9).Take(n).ToList();
                    var list2 = priceList.Skip(i - 9).Take(n).ToList();
                    double d1 = list2.Select((x, index) => (list1[index] - list1.Average()) * (x - list2.Average())).Sum();
                    double d2 = list1.Select(x => Math.Pow(x - list1.Average(), 2)).Sum();
                    double b = d1 / d2;
                    double a = list2.Average() - b * list1.Average();
                    bList.Add(b);
                    predictPriceList.Add(a + b * (dayList[i] + 1));
                }

                Console.WriteLine("直線斜率b:");
                Console.WriteLine(string.Join(" ", bList.Select(x=>string.Format("{0:0.0}", x)).ToList()));

                Console.WriteLine("價格預測:");
                Console.WriteLine(string.Join(" ", predictPriceList.Take(bList.Count()).Select(x => string.Format("{0:0.0}", x)).ToList()));
            }
        }
    }

    static class Extension
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }

        public static double toDouble(this string str)
        {
            return Convert.ToDouble(str);
        }
    }
}
