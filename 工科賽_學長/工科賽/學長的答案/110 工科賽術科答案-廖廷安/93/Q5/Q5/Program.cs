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
                var split = Console.ReadLine().Split(' ').Select(x => Convert.ToInt16(x)).ToList();
                Console.WriteLine(GetPrice(split[0], split[1]));
            }
        }

        static double GetPrice(int type, int min)
        {
            int[] prices = { 600, -200, -66 };
            double[] phone = { 5d, 0.15 * 60d, 0.2 * 60d };
            double price = prices[type - 1];
            switch(type)
            {
                case 1:
                    price += min * phone[type - 1];
                    break;
                case 2:
                    price += min * phone[type - 1];
                    break;
                case 3:
                    price += (min - 5) * phone[type - 1];
                    break;
            }
            price = Math.Max(Math.Abs(prices[type - 1]), price);
            return price;
        }
    }
}
