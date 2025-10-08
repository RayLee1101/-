using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace 蠕蟲世界
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                WormWorld();
            }
            Console.WriteLine();
            ans.ForEach(x =>
            {
                Console.WriteLine(x);
            });
            Console.ReadKey();
        }
        static List<int> ans = new List<int>();
        static Point[] move = new Point[]
        {
            new Point(1, 0),
            new Point(-1, 0),
            new Point(0, 1),
            new Point(0, -1),
        };
        static void WormWorld()
        {
            int line = int.Parse(Console.ReadLine());
            int[][] map = new int[line][];
            for (int i = 0; i < line; i++)
            {
                map[i] = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
            }
            ans_num = 0;
            for (int i = 0; i < line; i++)
            {
                for (int j = 0; j < line; j++)
                {
                    Point now = new Point(i, j);
                    Walk(new List<int>(), now, map);
                }
            }
            ans.Add(ans_num);
        }
        static int ans_num = 0;
        static void Walk(List<int> walked, Point now, int[][] map)
        {
            walked.Add(map[now.Y][now.X]);
            int count = 0;
            foreach (var item in move)
            {
                Point next = new Point(now.X + item.X, now.Y + item.Y);
                if (next.X >= 0 && next.X < map.Length && next.Y >= 0 && next.Y < map.Length && !walked.Contains(map[next.Y][next.X]))
                {
                    Walk(new List<int>(walked), next, map);
                    count++;
                }
            }
            if (count == 0)
                ans_num = Math.Max(ans_num, walked.Count);
        }
    }
}
