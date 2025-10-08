using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dijkstra
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Graph graph = new Graph();
            List<List<string>> list = new List<List<string>>()
            {
                new List<string>{ "0", "1", "4" },
                new List<string>{ "0", "7", "8" },
                new List<string>{ "1", "7", "11" },
                new List<string>{ "1", "2", "8" },
                new List<string>{ "7", "8", "7" },
                new List<string>{ "7", "6", "1" },
                new List<string>{ "2", "8", "2" },
                new List<string>{ "8", "6", "6" },
                new List<string>{ "2", "3", "7" },
                new List<string>{ "2", "5", "4" },
                new List<string>{ "6", "5", "2" },
                new List<string>{ "3", "5", "14" },
                new List<string>{ "3", "4", "9" },
                new List<string>{ "5", "4", "10" },
            };
            foreach (var item in list)
            {
                if (!graph.Points.Contains(item[0]))
                    graph.AddPoint(item[0]);
                if (!graph.Points.Contains(item[1]))
                    graph.AddPoint(item[1]);
                graph.AddLine(item[0], item[1], item[2]);
            }
            List<string> route = graph.Route("0", "4");
            Console.WriteLine(string.Join(", ", route));
            int number = graph.Route_num(route);
            Console.WriteLine(number);
            Console.ReadKey();
        }
    }
}
