using DFS_TEST.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DFS_TEST
{
    internal class Program
    {
        class Graph
        {
            string val = null;
            public Graph right = null;
            public Graph left = null;
            public Graph(string i)
            {
                val = i;
            }
            public void addItem(string v)
            {
                if (left == null)
                {
                    left = new Graph(v);
                }
                else if (left != null && right == null)
                {
                    right = new Graph(v);
                }
                else if (left.val != "null")
                {
                    left.addItem(v);
                }
                else
                {
                    right.addItem(v);
                }
            }
            public string search()
            {
                string re = "";
                if (left != null && left.val != "null")
                {
                    re += left.search();
                }
                re += this.val;
                if (right != null && right.val != "null")
                {
                    re += right.search();
                }
                return re;
            }
        }
        static void Main(string[] args)
        {
            string[] input = Console.ReadLine().Replace("[","").Replace("]", "").Split(',');
            Graph g = new Graph(input[0]);
            for(int i = 1; i < input.Length; i++)
            {
                g.addItem(input[i]);
            }
            Console.WriteLine(g.search());
            Console.ReadKey();
        }
    }
}
