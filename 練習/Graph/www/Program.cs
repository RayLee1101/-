using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace www
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<List<string>> list = new List<List<string>>()
            {
                new List<string>() { "0", "1" },
                new List<string>() { "0", "2" },
                new List<string>() { "0", "7" },
                new List<string>() { "1", "4" },
                new List<string>() { "2", "3" },
                new List<string>() { "2", "4" },
                new List<string>() { "3", "5" },
                new List<string>() { "3", "6" },
                new List<string>() { "6", "7" },
            };
            Graph graph = new Graph();
            foreach (var item in list)
            {
                if (!graph.Point.Contains(item[0]))
                    graph.Add_Point(item[0]);
                if (!graph.Point.Contains(item[1]))
                    graph.Add_Point(item[1]);
                graph.Add_Line(item[0], item[1]);
            }
            var BFS = graph.BFS("0");
            Console.WriteLine("BFS：" + string.Join(", ", BFS));
            var DFS = graph.DFS("0");
            Console.WriteLine("DFS：" + string.Join(", ", DFS));
            Console.ReadKey();
        }
    }
}
