using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _106_5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("日期系列:");
            for (int i = 1; i < 16; i++)
            {
                Console.Write(i.ToString().PadLeft(4, ' ') + " ");
            }
            Console.WriteLine();
            Console.WriteLine("價格系列::");
            double[] data = Console.ReadLine().Split(' ').Select(x => double.Parse(x)).ToArray();
            List<double> bs = new List<double>() { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            List<double> predition = new List<double>() { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            for (int i = 10; i < 16; i++)
            {
                double[] now_data = data.Skip(i - 10).Take(10).ToArray();
                double x_avg = Enumerable.Range(i - 9, 10).Average();
                double b = now_data.Select((y, index) => ((index + 1 + (i - 10)) - x_avg) * (y - now_data.Average())).Sum() / now_data.Select((x, index) => Math.Pow((index + 1 + (i - 10)) - x_avg, 2)).Sum();
                double a = now_data.Average() - b * x_avg;
                bs.Add(b);
                predition.Add(a + b * (i + 1));
            }
            Console.WriteLine("直線斜率b:");
            for (int i = 0; i < bs.Count; i++)
            {
                Console.Write(bs[i].ToString("0.0").PadLeft(4, ' ') + " ");
            }
            Console.WriteLine();
            Console.WriteLine("價格預測:");
            for (int i = 0; i < 15; i++)
            {
                Console.Write(predition[i].ToString("0.0").PadLeft(4, ' ') + " ");
            }
            Console.WriteLine();
            Console.ReadKey();
        }
    }
}
