using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace _108_5
{
    class Program
    {
        static void Main(string[] args)
        {
            string input = File.ReadAllText("test3.txt");
            Console.WriteLine(input);
            string[] a = input.Split('\n');
            int n = Convert.ToInt32(a[0]);
            float[,] map = new float[n,n];
            for(int i = 1; i <= n; i++)
            {
                string l = a[i];
                string[] b = l.Split(' ');
                for(int j = 1; j <= n; j++)
                {
                    map[i - 1, j - 1] = (float) Convert.ToDouble(b[j - 1]);
                }

            }
            string[] d = a[n + 1].Split(' ');
            int from = Convert.ToInt32(d[0])-1;
            int to = Convert.ToInt32(d[1])-1;
            float[] dis = new float[n];
            List<int>[] dis_path = new List<int>[n];
            for (int i=0;i<=n-1;i++)
            {
                dis_path[i] = new List<int>();
            }
            dis_path[from].Add(from);
            for (int i=0;i<=n-1;i++)
            {
                dis[i] = map[from, i];
            }
            List<int> path = new List<int>();
            path.Add(from);
            for(int i = 1; i <= n-1; i++)
            {
                int last = path.Last();
                for (int j=0;j<=n-1;j++)
                {
                    if (map[last,j] != 0 && !path.Contains(j) && last != j)
                    {
                        float v = map[last, j] + dis[last];
                        if (v <=  dis[j] || dis[j] == 0)
                        {
                            dis_path[j] = new List<int>(dis_path[last]);
                            dis_path[j].Add(j);
                            dis[j] = v;
                        }
                    }
                }
                int min_index = 0;
                float min = int.MaxValue;
                for (int j=0;j<=n-1;j++)
                {
                    if (dis[j] < min && dis[j] != 0 && !path.Contains(j))
                    {
                        min_index = j;
                        min = dis[j];
                    }
                }
                path.Add(min_index);
            }
            List<int> c = dis_path[to];
            int[] o = new int[c.Count()];
            for (int i = 0; i <= c.Count() - 1; i++)
            {
                o[i] = c[i] + 1;
            }
            Console.WriteLine(string.Join("->",o)+" "+dis[to]);
            Console.ReadKey();
        }

    }
}
