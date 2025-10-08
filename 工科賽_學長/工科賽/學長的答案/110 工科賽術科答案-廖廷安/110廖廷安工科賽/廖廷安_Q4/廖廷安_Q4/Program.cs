using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace 廖廷安_Q4
{
    class Program
    {
        static int[] dx = { 0, 1 };
        static int[] dy = { 1, 0 };

        static void Main(string[] args)
        {
            Console.Write("請輸入一個二維陣列: ");
            string input = Console.ReadLine();
            List<List<int>> map = new List<List<int>>();
            int index = 0;
            input = input.Substring(1, input.Length - 2);
            List<int> line = new List<int>();
            string curr = "";
            for (int i = 0; i < input.Length; i++)
            {
                string s = input.Substring(i, 1);
                if (s == "[")
                {
                    index += 1;
                    line = new List<int>();
                }
                else if (s == "]")
                {
                    if (i == input.Length - 1)
                    {
                        line.Add(Convert.ToInt32(curr));
                    }
                    map.Add(line);
                }
                else if (s == ",")
                {
                    line.Add(Convert.ToInt32(curr));
                    curr = "";
                }
                else
                {
                    curr += s;
                }
            }

            Console.WriteLine("數字地圖:");
            map.ForEach(x =>
            {
                Console.WriteLine("        " + "[" + string.Join(", ", x) + "]");
            });
            var roads = GetRoad(new Point(0, 0), new Point(map.First().Count - 1, map.Count - 1), new List<Point>(), map);
            int rowCount = map.Count;
            int colCount = map.First().Count;
            var list = roads.Select(x => x.Select(y => map[y.Y][y.X]).ToList()).ToList();
            if (rowCount + colCount < 8)
            {
                Console.WriteLine("所有路徑:");
                roads.ForEach(x =>
                {
                    Console.WriteLine("        " + "[" + string.Join(", ", x.Select(y => map[y.Y][y.X])) + "]");
                });
            }
            int min = list.Min(x => x.Sum());
            var result = list.Find(x => x.Sum() == min);
            Console.WriteLine($"最小路徑: " + "[" + string.Join(", ", result) + "]");
            Console.WriteLine($"最小路徑和: {min}");
            Console.ReadLine();
        }

        static List<List<Point>> GetRoad(Point from, Point to, List<Point> history, List<List<int>> map)
        {
            history.Add(from);
            if (from.X == to.X && from.Y == to.Y)
            {
                return new List<List<Point>>() { history };
            }
            List<List<Point>> result = new List<List<Point>>();
            for (int i = 0; i < 2; i++)
            {
                int x = from.X + dx[i];
                int y = from.Y + dy[i];
                if (Pass(x, y, map) && history.FindIndex(z => z.X == x && z.Y == y) == -1)
                {
                    result.AddRange(GetRoad(new Point() { X = x, Y = y }, to, history.ToList(), map));
                }
            }
            return result;
        }

        static bool Pass(int x, int y, List<List<int>> map)
        {
            return x >= 0 && y >= 0 && y < map.Count && x < map.First().Count;
        }
    }
}
