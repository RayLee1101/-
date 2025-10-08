using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            List<int> result = new List<int>();
            for(int i = 0; i < number; i++)
            {
                Graph graph = new Graph();
                string[] input = Console.ReadLine().Split(' ');
                for(int j = 0;  j < input.Length; j++)
                {
                    string[] val = input[j].Split(',');
                    if (graph.points.IndexOf(val[0]) == -1)
                        graph.AddPoints(val[0]);
                    if (graph.points.IndexOf(val[1]) == -1)
                        graph.AddPoints(val[1]);
                    graph.AddLines(val[0], val[1], val[2]);
                }
                result.Add(graph.search());
            }
            foreach(int i in result) Console.WriteLine(i);
            Console.ReadKey();
        }
    }
}
