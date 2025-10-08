using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Q3
{
    class Program
    {
        static void Main(string[] args)
        {
            FileStream fileStream = new FileStream(AppDomain.CurrentDomain.BaseDirectory + "\\input.txt", FileMode.Open);
            StreamReader reader = new StreamReader(fileStream, Encoding.Default);
            List<string> lines = new List<string>();
            string line = reader.ReadLine();
            while (line != null)
            {
                lines.Add(line);
                line = reader.ReadLine();
            }

            int[,] map = new int[lines.Count, lines.Count];
            for (int i = 0; i < lines.Count; i++)
            {
                for (int j = 0; j < lines.Count; j++)
                {
                    map[i, j] = int.MaxValue / 3;
                }
            }
            int max = 0;

            lines.ForEach(x =>
            {
                var split = x.Split(' ').Select(y => Convert.ToInt32(y)).ToList();
                map[split[0] - 1, split[1] - 1] = (int)Math.Min(map[split[0] - 1, split[1] - 1], split[2]);
                map[split[1] - 1, split[0] - 1] = (int)Math.Min(map[split[1] - 1, split[0] - 1], split[2]);
                max = new List<int>() { max, split[0] - 1, split[1] - 1 }.Max();
            });
            List<int>[] test = new List<int>[max + 1];
            for (int i = 0; i < test.Length; i++)
            {
                test[i] = new List<int>() { i};
            }
            for (int i = 0; i <= max; i++)
            {
                for (int j = 0; j <= max; j++)
                {
                    for (int k = 0; k <= max; k++)
                    {
                        if (map[j, k] > map[j, i] + map[i, k])
                        {
                            test[j].Add(k);
                            map[j, k] = map[j, i] + map[i, k];
                        }
                    }
                }
            }
            for (int i = 0; i <= max; i++)
            {
                for (int j = 0; j <= max; j++)
                {
                    Console.Write(map[i, j].ToString().PadLeft(3, ' ') + " ");
                }
                Console.WriteLine();
            }
            List<List<int>> roads = GetRoads(max, map);
            List<int> dis = roads.Select(x => x.Take(x.Count - 1).Select((y, index) => map[y, x[index + 1]]).Sum()).ToList();
            int min = dis.Min();
            int a = dis.FindLastIndex(x => x == min);
            List<int> road = roads[a];
            dis = new List<int>() { 0 };
            dis.AddRange(road.Take(road.Count - 1).Select((y, index) => map[y, road[index + 1]]).ToList());
            Console.WriteLine("最低成本值總和:" + min.ToString());
            Console.WriteLine("路徑次序: " + string.Join(" ", road.Select(x => (x + 1).ToString().PadLeft(2, ' '))));
            Console.WriteLine("連線數值: " + string.Join(" ", dis.Select(x => x.ToString().PadLeft(2, ' '))));
            Console.ReadLine();
        }

        static private List<List<int>> GetRoads(int max, int[,] map)
        {
            Queue<List<int>> quene = new Queue<List<int>>();
            List<List<int>> roads = new List<List<int>>();
            quene.Enqueue(new List<int>() { 0 });
            while(quene.Count != 0)
            {
                var list = quene.Dequeue();
                var last = list.Last();
                if (last == max)
                {
                    roads.Add(list);
                    continue;
                } else
                {
                    for (int i = 0; i <= max; i++)
                    {
                        if (!list.Any(x => x == i))
                        {
                            var newList = list.ToList();
                            newList.Add(i);
                            quene.Enqueue(newList);
                        }
                    }
                }
            }
            return roads;
        }
    }
}
