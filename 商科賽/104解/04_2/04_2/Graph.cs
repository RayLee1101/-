using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace _04_2
{
    internal class Graph
    {
        public List<string> points = new List<string>();
        public List<List<string>> lines = new List<List<string>>();

        public void AddPoints(string str)
        {
            points.Add(str);
        }
        public void AddLines(string v1,string v2,string v3)
        {
            lines.Add(new List<string>() { v1, v2, v3 });
        }
        public int search()
        {
            var l = lines.OrderBy(x => int.Parse(x[2])).ToList();
            bool[] state = new bool[points.Count];
            int sum = 0;
            for(int i = 0; i < l.Count(); i++)
            {
                int num1 = points.IndexOf(l[i][0]);
                int num2 = points.IndexOf(l[i][1]);
                if (!(state[num1] && state[num2]))
                {
                    sum += Convert.ToInt32(l[i][2]);
                    state[num1] = true;
                    state[num2] = true;
                }
            }
            return sum;
        }
    }
}
