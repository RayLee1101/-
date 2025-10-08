using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Q5
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 10;
            Console.ReadLine();
            string line1 = Console.ReadLine();
            int[] dates = Regex.Replace(line1.Trim(), "[\\s]+", " ").Split(' ').Select(x => Convert.ToInt32(x)).ToArray();

            Console.ReadLine();
            string line2 = Console.ReadLine();
            double[] prices = Regex.Replace(line2.Trim(), "[\\s]+", " ").Split(' ').Select(x => Convert.ToDouble(x)).ToArray();

            List<double> result = new List<double>() { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            List<double> result2 = new List<double>() { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0};
            for (int i = n - 1; i < prices.Length; i++)
            {
                var list = dates.Skip(i - 9).Take(n).ToList();
                var list2 = prices.Skip(i - 9).Take(n).ToList();
                double p1 = list2.Select((x, index) => (list[index] - list.Average()) * (x - list2.Average())).Sum();
                double p2 = list.Select(x => Math.Pow(x - list.Average(), 2)).Sum();
                double b = p1 / p2;
                double a = list2.Average() - b * list.Average();
                result.Add(b);
                result2.Add(a + b * (dates[i] + 1));
            }
            Console.WriteLine("直線斜率b:");
            Console.WriteLine(String.Join(" ", result.Take(15).Select(x => (Math.Round(x * 10) / 10).ToString().PadLeft(4, ' '))));
            Console.WriteLine("價格預測:");
            Console.WriteLine(String.Join(" ", result2.Take(15).Select(x => (Math.Round(x * 10) / 10).ToString().PadLeft(4, ' '))));
            Console.ReadLine();
        }
    }
}
