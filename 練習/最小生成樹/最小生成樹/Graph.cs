using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 最小生成樹
{
    internal class Graph
    {
        public List<string> V = new List<string>();
        List<List<string>> Line = new List<List<string>>();
        public void Add(string v)
        {
            this.V.Add(v);
        }
        public void Add_Line(string v1, string v2, string num)
        {
            Line.Add(new List<string> { v1, v2, num });
        }
        public int Search()
        {
            int num = 0;
            List<List<string>> result = Line.OrderBy(innerList => innerList[2]).ToList();
            bool[] _v = new bool[V.Count];
            for(int i = 0; i < result.Count; i++)
            {
                int index1 = V.IndexOf(result[i][0]);
                int index2 = V.IndexOf(result[i][1]);
                if()
            }



            return num;
        }
    }
}
