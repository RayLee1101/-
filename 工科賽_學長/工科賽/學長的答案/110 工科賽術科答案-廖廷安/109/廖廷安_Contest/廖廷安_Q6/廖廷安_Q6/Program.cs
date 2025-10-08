using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace 廖廷安_Q6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter org filename:");
            string orgFilename = Console.ReadLine();
            Console.Write("Enter pattern filename:");
            string patternFilename = Console.ReadLine();
            Console.Write("Enter Number of faults:");
            int faults = Convert.ToInt32(Console.ReadLine());

            StreamReader reader = new StreamReader(AppDomain.CurrentDomain.BaseDirectory + orgFilename);
            string line = reader.ReadLine();
            string[] sizeArr = line.Split(' ');
            string[,] org = new string[Convert.ToInt32(sizeArr[0], 16), Convert.ToInt32(sizeArr[1], 16)];
            int yIndex = 0;
            while((line = reader.ReadLine()) != null)
            {
                line = line.Trim();
                string[] lineArr = line.Split(' ');
                int xIndex = 0;
                lineArr.ToList().Select(x => Convert.ToString(Convert.ToInt32(x, 16), 2).PadLeft(8, '0')).ToList().ForEach(x =>
                {
                    x.ToCharArray().Select(y => y.ToString()).ToList().ForEach(y =>
                    {
                        org[xIndex, yIndex] = y;
                        xIndex += 1;
                    });
                });

                yIndex += 1;
            }

            reader.Close();
            reader = new StreamReader(AppDomain.CurrentDomain.BaseDirectory + patternFilename);
            line = reader.ReadLine();
            sizeArr = line.Split(' ');
            string[,] pattern = new string[Convert.ToInt32(sizeArr[0], 16), Convert.ToInt32(sizeArr[1], 16)];
            yIndex = 0;
            while ((line = reader.ReadLine()) != null)
            {
                string[] lineArr = line.Split(' ');
                int xIndex = 0;
                lineArr.ToList().Select(x => Convert.ToString(Convert.ToInt32(x, 16), 2).PadLeft(8, '0')).ToList().ForEach(x =>
                {
                    x.ToCharArray().Select(y => y.ToString()).ToList().ForEach(y =>
                    {
                        pattern[xIndex, yIndex] = y;
                        xIndex += 1;
                    });
                });

                yIndex += 1;
            }

            for (int i = 0; i <　org.GetLength(0) - pattern.GetLength(0); i++)
            {
                for (int j = 0; j < org.GetLength(1) - pattern.GetLength(1); j++)
                {
                    if (Find(org, pattern, i, j, faults))
                    {
                        Console.WriteLine();
                        Console.WriteLine($"x1:{i}, y1:{j},  x2:{i + pattern.GetLength(0)}, y2:{j + pattern.GetLength(1)}");
                        Console.ReadLine();
                        return;
                    }
                }
            }
            Console.WriteLine("No match");
            Console.ReadLine();
            return;
        }

        static bool Find(string[,] o, string[,] p, int x, int y, int f)
        {
            for (int dx = 0; dx < p.GetLength(0); dx++)
            {
                for (int dy = 0; dy < p.GetLength(1); dy++)
                {
                    if (p[dx, dy] != o[x + dx, y + dy])
                    {
                        f -= 1;
                    }
                    if (f < 0)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        static string Change(int input)
        {
            List<int> result = new List<int>();
            while(input != 0)
            {
                result.Add(input % 2);
                input /= 2;
            }
            result.Reverse();
            return result.Select(x => x.ToString()).Aggregate((curr, next) =>
            {
                return curr + next;
            });
        }
    }
}
