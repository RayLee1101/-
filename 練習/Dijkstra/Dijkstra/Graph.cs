using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Dijkstra
{
    internal class Graph
    {
        public List<string> Points = new List<string>();
        public List<List<string>> Line = new List<List<string>>();
        
        public void AddPoint(string v)
        {
            Points.Add(v);
        }

        public void AddLine(string v1, string v2, string v3)
        {
            Line.Add(new List<string>() { v1, v2, v3 });
        }

        public List<string> Route(string start, string end)
        {
            List<string> result = new List<string>();
            List<List<int>> table = new List<List<int>>();
            int _start = 0, _end = 0;
            for (int i = 0; i < Points.Count; i++)
            {
                table.Add(new List<int>{ int.MaxValue, -1, 0});
                if (Points[i] == start)
                    _start = i;
                if (Points[i] == end)
                    _end = i;
            }
            table[_start][0] = 0;
            table[_start][1] = 0;

            Queue<int> queue = new Queue<int>();
            queue.Enqueue(_start);
            while (queue.Count > 0)
            {
                int num = queue.Dequeue();
                table[num][2] = 1;
                foreach (var item in Line)
                {
                    if (item[0] == Points[num])
                    {
                        int n = 0;
                        for (int i = 0; i < Points.Count; i++)
                            if (Points[i] == item[1])
                                n = i;
                        if (table[n][2] == 0 && table[n][0] > Convert.ToInt32(item[2]) + table[num][0])
                        {
                            table[n][1] = num;
                            table[n][0] = Convert.ToInt32(item[2]) + table[num][0];
                            queue.Enqueue(n);
                        }
                    }
                }
            }
            int last = _end;
            while (last != _start)
            {
                result.Add(Points[last]);
                last = table[last][1];
            }
            result.Add(Points[_start]);
            result.Reverse();
            return result;
        }
        public int Route_num(List<string> list)
        {
            int sum = 0;

            return sum;
        }
    }
}
