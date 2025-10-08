using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace www
{
    internal class Graph
    {
        public List<string> Point = new List<string>();
        public List<List<string>> Line = new List<List<string>>();

        public void Add_Point(string val)
        {
            Point.Add(val);
        }
        public void Add_Line(string val1, string val2)
        {
            Line.Add(new List<string>() { val1, val2 });
        }
        public List<string> BFS(string first)
        {
            int start = 0;
            List<string> result = new List<string>();
            List<bool> state = new List<bool>();
            for(int i = 0; i < Point.Count; i++)
            {
                state.Add(false);
                if (Point[i] == first)
                    start = i;
            }
            Queue<int> await = new Queue<int>();
            await.Enqueue(start);
            state[start] = true;

            while (await.Count > 0)
            {
                string v1 = Point[await.Dequeue()];
                result.Add(v1);
                foreach (List<string> list in Line)
                {
                    if (list[0] == v1)
                    {
                        int n = 0;
                        for (int i = 0; i < Point.Count; i++)
                            if (Point[i] == list[1])
                            {
                                n = i;
                                break;
                            }
                        if (!state[n])
                        {
                            await.Enqueue(n);
                            state[n] = true;
                        }
                    }
                    if (list[1] == v1) // 少了這就是有像圖
                    {
                        int n = 0;
                        for (int i = 0; i < Point.Count; i++)
                            if (Point[i] == list[0])
                            {
                                n = i;
                                break;
                            }
                        if (!state[n])
                        {
                            await.Enqueue(n);
                            state[n] = true;
                        }
                    }
                }
            }
            return result;
        }
        public List<string> DFS(string first)
        {
            List<string> result = new List<string>();
            List<bool> state = new List<bool>();
            int start = 0;
            for (int i = 0; i < Point.Count; i++)
            {
                state.Add(false);
                if (Point[i] == first)
                    start = i;
            }
            state[start] = true; 
            foreach(string s in DFS_fun(first, state))
                result.Add(s);
            return result;
        }
        public List<string> DFS_fun(string val, List<bool> state)
        {
            List<string> result = new List<string>();
            result.Add(val);
            foreach(var item in Line)
            {
                if (item[0] == val)
                {
                    int n = 0;
                    for(int i = 0; i < Point.Count;i++)
                        if (Point[i] == item[1])
                            n = i;
                    if (!state[n])
                    {
                        state[n] = true;
                        foreach(string s in DFS_fun(item[1], state).ToArray())
                            result.Add(s);
                    }
                }
                if (item[1] == val) // 少了這就是有向圖
                {
                    int n = 0;
                    for (int i = 0; i < Point.Count; i++)
                        if (Point[i] == item[0])
                            n = i;
                    if (!state[n])
                    {
                        state[n] = true;
                        foreach (string s in DFS_fun(item[0], state).ToArray())
                            result.Add(s);
                    }
                }
            }
            return result;
        }
    }
}
