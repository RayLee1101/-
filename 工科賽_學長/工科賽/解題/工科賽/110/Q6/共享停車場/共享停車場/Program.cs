using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 共享停車場
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Input: ");
                var carList = new List<Car>();

                while(true)
                {
                    var text = Console.ReadLine();
                    if(string.IsNullOrEmpty(text))
                    {
                        break;
                    }
                    var input = text.Split(' ').Select(x => x.toInt()).ToList();
                    carList.Add(new Car
                    {
                        inTime = input[0],
                        outTime = input[1]
                    });
                }

                Console.WriteLine("Output: ");
                Console.WriteLine(getResult(carList));
                Console.WriteLine();
            }
        }

        private static int getResult(List<Car> dataList)
        {
            var inStopCarList = new List<Car>();
            dataList.ForEach(x =>
            {
                if(!inStopCarList.Any(z=>z.outTime < x.outTime && z.outTime > x.inTime))
                {
                    inStopCarList.Add(x);
                }
            });

            return inStopCarList.Count();
        }
    }

    class Car
    {
        public int inTime;
        public int outTime;
    }

    static class Extension
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }
    }
}
