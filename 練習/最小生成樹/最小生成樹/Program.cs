using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 最小生成樹
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] data = Console.ReadLine().Split(' ');
            Graph graph = new Graph();
            for(int i = 0; i < data.Length; i+=3)
            {
                if (graph.V.IndexOf(data[i]) == -1)
                    graph.Add(data[i]);
                if (graph.V.IndexOf(data[i + 1]) == -1)
                    graph.Add(data[i + 1]);
                graph.Add_Line(data[i], data[i + 1], data[i + 2]);
            }
            int num = graph.Search();
            Console.WriteLine(num);
            Console.ReadKey();
        }
    }
}
