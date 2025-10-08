using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace _93_4
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                int data = int.Parse(Console.ReadLine());
                List<Point> ans = new List<Point>();
                for (int i = 1; i < Math.Sqrt(data); i++)
                {
                    for (int j = 1; j < Math.Sqrt(data); j++)
                    {
                        if (Math.Pow(j, 2) + Math.Pow(i, 2) == data)
                            ans.Add(new Point(i, j));
                    }
                }
                Console.WriteLine("count  X  Y");
                for (int i = 0; i < ans.Count; i++)
                {
                    Console.WriteLine((i + 1).ToString().PadLeft(5, ' ') + " " + ans[i].X.ToString().PadLeft(2, ' ') + " " + ans[i].Y.ToString().PadLeft(2, ' '));
                }
                if (ans.Count == 0)
                    Console.WriteLine("Sorry, No answer found.");
                else
                    Console.WriteLine($"There are {ans.Count} possible answers.");
            }
        }
    }
}
