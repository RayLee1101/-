using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace _05
{
    internal class Program
    {
        public class Graph
        {
            public List<List<double>> items = new List<List<double>>();
            public void ShortPathBFS(int start, int end)
            {
                List<int> route = new List<int>(items.Count);
                List<double> ints = new List<double>(items.Count);
                for (int i = 0; i < items.Count; i++)
                {
                    route.Add(0);
                    ints.Add(0);
                }
                route[start] = start;
                Queue<int> queue = new Queue<int>();
                queue.Enqueue(start);
                bool state = true;
                while (state)
                {
                    state = false;
                    Queue<int> q = new Queue<int>();
                    while (queue.Any())
                    {
                        int search = queue.Dequeue();
                        for (int i = 0; i < items[search].Count; i++)
                        {
                            if (items[search][i] != 0)
                            {
                                if (ints[search] + items[search][i] < ints[i] || ints[i] == 0)
                                {
                                    state = true;
                                    ints[i] = ints[search] + items[search][i];
                                    route[i] = search;
                                }
                                q.Enqueue(i);
                            }
                        }
                    }
                    queue.Clear();
                    queue = q;
                }
                int K = end;
                string res = "" + (int)(K + 1);
                while (K != start)
                {
                    res = route[K] + 1 + "->" + res;
                    K = route[K];
                }
                Console.WriteLine($"最快的闖關路線 [{start + 1} -> {end + 1}]:" + res + $" (路途險峻程度 {ints[end]})");
            }
        }
        static void Main(string[] args)
        {
            Console.Write("請輸入大地遊戲關卡文字檔檔名:");
            string name = Console.ReadLine();
            Console.WriteLine($"你輸入的檔名為 '{name}'");
            Console.WriteLine("大地遊戲關卡文字檔內容為:");
            try
            {
                using (StreamReader sr = new StreamReader("Data/" + name))
                {
                    string input_sr = sr.ReadLine();
                    Console.WriteLine(input_sr);
                    int num = Convert.ToInt32(input_sr);
                    Graph graph = new Graph();
                    for (int i = 0; i < num; i++)
                    {
                        input_sr = sr.ReadLine();
                        Console.WriteLine(input_sr);
                        string[] edges = input_sr.Split(' ');
                        List<double> lists = new List<double>();
                        foreach (string edge in edges)
                        {
                            lists.Add(double.Parse(edge));
                        }
                        graph.items.Add(lists);
                    }
                    input_sr = sr.ReadLine();
                    Console.WriteLine(input_sr);
                    string[] input = input_sr.Split(' ');
                    graph.ShortPathBFS(Convert.ToInt32(input[0]) - 1, Convert.ToInt32(input[1]) - 1);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadKey();
        }
    }
}
