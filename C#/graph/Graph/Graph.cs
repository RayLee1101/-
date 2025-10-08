using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graph
{
    internal class Graph
    {
        List<string> V = new List<string>();
        List<List<string>> Line = new List<List<string>>();

        public void Add_V(string v)
        {
            V.Add(v);
        }

        public void Add_Line(string v1, string v2)
        {
            List<string> list = new List<string>() { v1, v2 };
            Line.Add(list);
        }

        public void BFS()
        {

        }
        public void DFS()
        {

        }
    }
}
